(function () {
  let activeReport = null;
  let selectedObjectId = null;

  const canvas = document.getElementById('webgl-canvas');
  const viewport = new window.SpectraWebGLViewport(canvas, (obj) => {
    selectedObjectId = obj ? obj.instanceId : null;
    updateSelectedOverlay(obj);
    renderIssues();
  });

  function loadInitialReport() {
    if (window.__SPECTRA_LATEST_REPORT__) {
      setReport(window.__SPECTRA_LATEST_REPORT__);
      return;
    }

    fetch('latest-report.json', { cache: 'no-store' })
      .then((res) => (res.ok ? res.json() : Promise.reject()))
      .then((data) => setReport(data))
      .catch(() => setReport(window.__SPECTRA_SAMPLE_REPORT__));
  }

  function setReport(report) {
    activeReport = report;
    selectedObjectId = null;
    updateSelectedOverlay(null);

    document.getElementById('scene-meta').textContent =
      `${report.engine || 'Unity'} ${report.unityVersion || ''} · Scene: ${report.sceneName} · Generated ${formatTime(report.generatedAtUtc)}`;
    document.getElementById('target-badge').textContent =
      `Target: ${report.targetProfile} (${report.budget.targetFps} FPS / ${report.budget.targetFrameTimeMs}ms)`;

    renderKpis(report);
    renderBudget(report.budget);
    renderVision(report);
    viewport.setObjects(report.sceneObjects || []);
    viewport.setSelectedId(null);
    renderIssues();
  }

  function renderKpis(report) {
    const b = report.budget;
    const hEl = document.getElementById('kpi-health');
    hEl.textContent = `${report.healthScore}/100`;
    hEl.style.color = report.healthScore >= 80 ? 'var(--green)' : report.healthScore >= 50 ? 'var(--amber)' : 'var(--red)';
    document.getElementById('kpi-health-sub').textContent =
      report.healthScore >= 80 ? 'Ship-ready telemetry' : 'Discrepancies require triage';

    const fpsEl = document.getElementById('kpi-fps');
    fpsEl.textContent = `${b.estimatedFps} FPS`;
    fpsEl.style.color = b.meetsTargetFps ? 'var(--cyan)' : 'var(--red)';
    document.getElementById('kpi-fps-sub').textContent =
      `${b.estimatedTotalMs} ms est. vs ${b.targetFrameTimeMs} ms budget`;

    document.getElementById('kpi-drawcalls').textContent = `${b.totalDrawCalls} calls`;
    document.getElementById('kpi-drawcalls-sub').textContent =
      `${Number(b.totalTriangles).toLocaleString()} tris · ${b.nonSrpBatcherMaterials} non-SRP mats`;

    document.getElementById('kpi-physics').textContent = `${b.brokenColliders} broken`;
    document.getElementById('kpi-physics-sub').textContent =
      `${b.totalColliders} colliders · ${b.realtimeShadowLights} shadow lights`;

    const issEl = document.getElementById('kpi-issues');
    issEl.textContent = `${report.issues.length}`;
    issEl.style.color = b.criticalCount > 0 ? 'var(--red)' : 'var(--text)';
    document.getElementById('kpi-issues-sub').textContent =
      `${b.criticalCount} critical · ${b.warningCount} warn · ${b.infoCount} info`;
  }

  function renderIssues() {
    if (!activeReport) return;
    const listEl = document.getElementById('issue-list');
    const q = document.getElementById('search-input').value.trim().toLowerCase();
    const cat = document.getElementById('category-filter').value;
    const sev = document.getElementById('severity-filter').value;

    const filtered = (activeReport.issues || []).filter((iss) => {
      if (cat !== 'All' && iss.category !== cat) return false;
      if (sev !== 'All' && iss.severity !== sev) return false;
      if (selectedObjectId !== null && iss.objectInstanceId !== selectedObjectId) return false;
      if (q) {
        const hay = `${iss.title} ${iss.description} ${iss.objectName} ${iss.hierarchyPath} ${iss.category}`.toLowerCase();
        if (!hay.includes(q)) return false;
      }
      return true;
    });

    listEl.innerHTML = '';
    if (selectedObjectId !== null) {
      const resetNote = document.createElement('button');
      resetNote.className = 'btn btn-secondary';
      resetNote.textContent = 'Clear 3D Object Selection Filter';
      resetNote.onclick = () => {
        selectedObjectId = null;
        viewport.setSelectedId(null);
        updateSelectedOverlay(null);
        renderIssues();
      };
      listEl.appendChild(resetNote);
    }

    if (filtered.length === 0) {
      const empty = document.createElement('div');
      empty.className = 'vision-summary';
      empty.textContent = 'No discrepancies match the current filters.';
      listEl.appendChild(empty);
      return;
    }

    for (const iss of filtered) {
      const card = document.createElement('div');
      card.className = `issue-item ${iss.severity}`;
      card.innerHTML = `
        <div class="issue-top">
          <span class="issue-title">[${iss.severity.toUpperCase()}] ${escapeHtml(iss.title)}</span>
          <span class="issue-meta">${escapeHtml(iss.category)} · +${Number(iss.estimatedImpactMs).toFixed(2)}ms</span>
        </div>
        <div class="issue-desc">${escapeHtml(iss.description)}</div>
        <div class="issue-rec">Fix: ${escapeHtml(iss.recommendation)}</div>
        <div class="issue-meta" style="margin-top:4px;">Object: ${escapeHtml(iss.hierarchyPath || iss.objectName)}</div>
      `;
      card.onclick = () => {
        if (iss.objectInstanceId) {
          viewport.setSelectedId(iss.objectInstanceId);
          const match = (activeReport.sceneObjects || []).find((o) => o.instanceId === iss.objectInstanceId);
          updateSelectedOverlay(match || null);
        }
      };
      listEl.appendChild(card);
    }
  }

  function renderBudget(b) {
    const scaleMax = Math.max(b.targetFrameTimeMs * 1.4, b.estimatedTotalMs * 1.15, 20);
    const cpuPct = Math.min(100, (b.estimatedCpuMs / scaleMax) * 100);
    const gpuPct = Math.min(100 - cpuPct, (b.estimatedGpuMs / scaleMax) * 100);
    const limitPct = Math.min(98, (b.targetFrameTimeMs / scaleMax) * 100);

    document.getElementById('bar-cpu').style.width = `${cpuPct.toFixed(1)}%`;
    document.getElementById('bar-gpu').style.width = `${gpuPct.toFixed(1)}%`;
    document.getElementById('budget-limit-line').style.left = `${limitPct.toFixed(1)}%`;
    document.getElementById('budget-limit-label').textContent = `${b.targetFrameTimeMs} ms (${b.targetFps} Hz)`;

    document.getElementById('val-cpu').textContent = b.estimatedCpuMs;
    document.getElementById('val-gpu').textContent = b.estimatedGpuMs;
    document.getElementById('val-total').textContent = b.estimatedTotalMs;

    const rows = [
      ['Target Platform Frame Budget', `${b.targetFrameTimeMs} ms (${b.targetFps} FPS)`],
      ['Estimated Total Frame Time', `${b.estimatedTotalMs} ms (${b.estimatedFps} FPS)`],
      ['Total Draw Calls', `${b.totalDrawCalls}`],
      ['Non-SRP Batcher Materials', `${b.nonSrpBatcherMaterials} / ${b.totalMaterials}`],
      ['Total Triangles / Vertices', `${Number(b.totalTriangles).toLocaleString()} / ${Number(b.totalVertices).toLocaleString()}`],
      ['Realtime Shadow Lights', `${b.realtimeShadowLights} / ${b.totalLights}`],
      ['Broken / Unoptimized Colliders', `${b.brokenColliders} / ${b.totalColliders}`]
    ];

    const bdEl = document.getElementById('budget-breakdown');
    bdEl.innerHTML = rows
      .map(([k, v]) => `<div class="breakdown-row"><span>${k}</span><strong>${v}</strong></div>`)
      .join('');
  }

  function renderVision(report) {
    const va = report.visionAudit || {};
    document.getElementById('vision-summary').innerHTML =
      `<strong>Provider:</strong> ${escapeHtml(va.provider || 'LocalHeuristicCV')} · <strong>Comfort Score:</strong> ${va.visualComfortScore ?? '--'}/100<br>${escapeHtml(va.summary || '')}`;

    const capEl = document.getElementById('vision-captures');
    const caps = report.visionCaptures || [];
    if (caps.length === 0) {
      capEl.innerHTML = `<div class="vision-summary" style="grid-column:span 2">No camera screenshots embedded in this report. Click <strong>Run Full QA Audit</strong> in Unity to capture multi-angle diagnostic frames.</div>`;
    } else {
      capEl.innerHTML = caps
        .map(
          (c) => `
          <div class="capture-card">
            <img src="data:image/png;base64,${c.imageBase64}" alt="${escapeHtml(c.label)}" />
            <div class="cap-meta">
              <strong>${escapeHtml(c.label)}</strong><br>
              Lum: ${c.meanLuminance} · Over: ${c.blownHighlightPct}% · Dark: ${c.crushedShadowPct}% · Edge: ${c.edgeDensity}%
            </div>
          </div>`
        )
        .join('');
    }

    const findEl = document.getElementById('vision-findings');
    const findings = va.findings || [];
    findEl.innerHTML = findings.map((f) => `<div class="finding-pill">${escapeHtml(f)}</div>`).join('');
  }

  function updateSelectedOverlay(obj) {
    const el = document.getElementById('selected-overlay');
    if (!obj) {
      el.hidden = true;
      return;
    }
    el.hidden = false;
    document.getElementById('sel-name').textContent = `${obj.name} (${obj.kind})`;
    document.getElementById('sel-stats').textContent =
      `Severity: ${obj.maxSeverity} · DrawCalls: ${obj.estimatedDrawCalls} · Tris: ${Number(obj.triangles).toLocaleString()}`;
  }

  // UI Event Bindings
  document.querySelectorAll('.tab').forEach((btn) => {
    btn.onclick = () => {
      document.querySelectorAll('.tab').forEach((t) => t.classList.remove('active'));
      document.querySelectorAll('.tab-content').forEach((c) => c.classList.remove('active'));
      btn.classList.add('active');
      document.getElementById(`tab-${btn.dataset.tab}`).classList.add('active');
    };
  });

  ['search-input', 'category-filter', 'severity-filter'].forEach((id) => {
    document.getElementById(id).addEventListener('input', renderIssues);
    document.getElementById(id).addEventListener('change', renderIssues);
  });

  document.getElementById('toggle-grid').onclick = function () {
    viewport.showGrid = !viewport.showGrid;
    this.classList.toggle('active', viewport.showGrid);
  };
  document.getElementById('toggle-wire').onclick = function () {
    viewport.showWire = !viewport.showWire;
    this.classList.toggle('active', viewport.showWire);
  };
  document.getElementById('btn-reset-cam').onclick = () => viewport.resetCamera();

  document.getElementById('btn-demo').onclick = () => setReport(window.__SPECTRA_SAMPLE_REPORT__);

  document.getElementById('json-upload').onchange = (e) => {
    const file = e.target.files[0];
    if (!file) return;
    const reader = new FileReader();
    reader.onload = () => {
      try {
        setReport(JSON.parse(reader.result));
      } catch (err) {
        alert('Invalid Spectra JSON report: ' + err.message);
      }
    };
    reader.readAsText(file);
  };

  document.getElementById('btn-export-csv').onclick = () => {
    if (!activeReport) return;
    const header = 'ID,Severity,Category,Title,Object,ImpactMs,Recommendation\n';
    const rows = (activeReport.issues || [])
      .map((i) => [i.id, i.severity, i.category, i.title, i.hierarchyPath, i.estimatedImpactMs, i.recommendation]
        .map((v) => `"${String(v ?? '').replace(/"/g, '""')}"`)
        .join(','))
      .join('\n');
    const blob = new Blob([header + rows], { type: 'text/csv;charset=utf-8;' });
    const a = document.createElement('a');
    a.href = URL.createObjectURL(blob);
    a.download = `spectra-qa-${activeReport.sceneName || 'report'}.csv`;
    a.click();
  };

  function formatTime(iso) {
    if (!iso) return '';
    try { return new Date(iso).toLocaleString(); } catch { return iso; }
  }

  function escapeHtml(s) {
    return String(s ?? '').replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;');
  }

  loadInitialReport();
})();
