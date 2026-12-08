/**
 * Zero-dependency WebGL 3D Scene Twin & Discrepancy Heatmap renderer.
 * Renders Unity scene objects as 3D bounding volumes with orbit/pan/zoom and ray picking.
 */
(function () {
  const VS_SRC = `
    attribute vec3 aPos;
    uniform mat4 uMvp;
    void main() {
      gl_Position = uMvp * vec4(aPos, 1.0);
    }
  `;

  const FS_SRC = `
    precision mediump float;
    uniform vec4 uColor;
    void main() {
      gl_FragColor = uColor;
    }
  `;

  // Unit cube triangles (36 verts) and line edges (24 verts)
  const CUBE_EDGES = new Float32Array([
    -0.5,-0.5,-0.5,  0.5,-0.5,-0.5,   0.5,-0.5,-0.5,  0.5,-0.5, 0.5,
     0.5,-0.5, 0.5, -0.5,-0.5, 0.5,  -0.5,-0.5, 0.5, -0.5,-0.5,-0.5,
    -0.5, 0.5,-0.5,  0.5, 0.5,-0.5,   0.5, 0.5,-0.5,  0.5, 0.5, 0.5,
     0.5, 0.5, 0.5, -0.5, 0.5, 0.5,  -0.5, 0.5, 0.5, -0.5, 0.5,-0.5,
    -0.5,-0.5,-0.5, -0.5, 0.5,-0.5,   0.5,-0.5,-0.5,  0.5, 0.5,-0.5,
     0.5,-0.5, 0.5,  0.5, 0.5, 0.5,  -0.5,-0.5, 0.5, -0.5, 0.5, 0.5
  ]);

  const CUBE_FACES = new Float32Array([
    -0.5,-0.5, 0.5,  0.5,-0.5, 0.5,  0.5, 0.5, 0.5,  -0.5,-0.5, 0.5,  0.5, 0.5, 0.5, -0.5, 0.5, 0.5,
    -0.5,-0.5,-0.5, -0.5, 0.5,-0.5,  0.5, 0.5,-0.5,  -0.5,-0.5,-0.5,  0.5, 0.5,-0.5,  0.5,-0.5,-0.5,
    -0.5, 0.5,-0.5, -0.5, 0.5, 0.5,  0.5, 0.5, 0.5,  -0.5, 0.5,-0.5,  0.5, 0.5, 0.5,  0.5, 0.5,-0.5,
    -0.5,-0.5,-0.5,  0.5,-0.5,-0.5,  0.5,-0.5, 0.5,  -0.5,-0.5,-0.5,  0.5,-0.5, 0.5, -0.5,-0.5, 0.5,
     0.5,-0.5,-0.5,  0.5, 0.5,-0.5,  0.5, 0.5, 0.5,   0.5,-0.5,-0.5,  0.5, 0.5, 0.5,  0.5,-0.5, 0.5,
    -0.5,-0.5,-0.5, -0.5,-0.5, 0.5, -0.5, 0.5, 0.5,  -0.5,-0.5,-0.5, -0.5, 0.5, 0.5, -0.5, 0.5,-0.5
  ]);

  class SpectraWebGLViewport {
    constructor(canvas, onSelectObject) {
      this.canvas = canvas;
      this.onSelectObject = onSelectObject;
      this.gl = canvas.getContext('webgl2') || canvas.getContext('webgl');
      this.objects = [];
      this.selectedId = null;
      this.showGrid = true;
      this.showWire = true;

      this.yaw = 0.65;
      this.pitch = 0.45;
      this.distance = 13.5;
      this.target = [0, 0.8, 0];

      this.dragging = false;
      this.panning = false;
      this.dragMoved = false;
      this.lastX = 0;
      this.lastY = 0;

      if (this.gl) {
        this.initGL();
        this.bindEvents();
        this.loop();
      }
    }

    initGL() {
      const gl = this.gl;
      const vs = this.compileShader(gl.VERTEX_SHADER, VS_SRC);
      const fs = this.compileShader(gl.FRAGMENT_SHADER, FS_SRC);
      this.program = gl.createProgram();
      gl.attachShader(this.program, vs);
      gl.attachShader(this.program, fs);
      gl.linkProgram(this.program);

      this.aPos = gl.getAttribLocation(this.program, 'aPos');
      this.uMvp = gl.getUniformLocation(this.program, 'uMvp');
      this.uColor = gl.getUniformLocation(this.program, 'uColor');

      this.edgeBuf = gl.createBuffer();
      gl.bindBuffer(gl.ARRAY_BUFFER, this.edgeBuf);
      gl.bufferData(gl.ARRAY_BUFFER, CUBE_EDGES, gl.STATIC_DRAW);

      this.faceBuf = gl.createBuffer();
      gl.bindBuffer(gl.ARRAY_BUFFER, this.faceBuf);
      gl.bufferData(gl.ARRAY_BUFFER, CUBE_FACES, gl.STATIC_DRAW);

      const gridVerts = [];
      for (let i = -12; i <= 12; i++) {
        gridVerts.push(i, 0, -12, i, 0, 12);
        gridVerts.push(-12, 0, i, 12, 0, i);
      }
      this.gridCount = gridVerts.length / 3;
      this.gridBuf = gl.createBuffer();
      gl.bindBuffer(gl.ARRAY_BUFFER, this.gridBuf);
      gl.bufferData(gl.ARRAY_BUFFER, new Float32Array(gridVerts), gl.STATIC_DRAW);

      gl.enable(gl.DEPTH_TEST);
      gl.enable(gl.BLEND);
      gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
    }

    compileShader(type, src) {
      const gl = this.gl;
      const sh = gl.createShader(type);
      gl.shaderSource(sh, src);
      gl.compileShader(sh);
      return sh;
    }

    setObjects(list) {
      this.objects = Array.isArray(list) ? list : [];
    }

    setSelectedId(id) {
      this.selectedId = id;
    }

    resetCamera() {
      this.yaw = 0.65;
      this.pitch = 0.45;
      this.distance = 13.5;
      this.target = [0, 0.8, 0];
    }

    bindEvents() {
      this.canvas.addEventListener('contextmenu', (e) => e.preventDefault());
      this.canvas.addEventListener('mousedown', (e) => {
        this.dragging = true;
        this.panning = e.button === 2 || e.shiftKey;
        this.dragMoved = false;
        this.lastX = e.clientX;
        this.lastY = e.clientY;
      });

      window.addEventListener('mousemove', (e) => {
        if (!this.dragging) return;
        const dx = e.clientX - this.lastX;
        const dy = e.clientY - this.lastY;
        if (Math.abs(dx) > 2 || Math.abs(dy) > 2) this.dragMoved = true;
        this.lastX = e.clientX;
        this.lastY = e.clientY;

        if (this.panning) {
          const right = [Math.cos(this.yaw), 0, -Math.sin(this.yaw)];
          this.target[0] -= right[0] * dx * 0.015;
          this.target[2] -= right[2] * dx * 0.015;
          this.target[1] += dy * 0.015;
        } else {
          this.yaw -= dx * 0.008;
          this.pitch = Math.max(-1.2, Math.min(1.4, this.pitch + dy * 0.008));
        }
      });

      window.addEventListener('mouseup', (e) => {
        if (this.dragging && !this.dragMoved && e.target === this.canvas) {
          this.pickAt(e.clientX, e.clientY);
        }
        this.dragging = false;
      });

      this.canvas.addEventListener('wheel', (e) => {
        e.preventDefault();
        this.distance = Math.max(2.5, Math.min(45, this.distance + e.deltaY * 0.01));
      }, { passive: false });
    }

    getCameraState() {
      const cx = this.target[0] + this.distance * Math.cos(this.pitch) * Math.sin(this.yaw);
      const cy = this.target[1] + this.distance * Math.sin(this.pitch);
      const cz = this.target[2] + this.distance * Math.cos(this.pitch) * Math.cos(this.yaw);
      return { eye: [cx, cy, cz], target: this.target };
    }

    pickAt(clientX, clientY) {
      const rect = this.canvas.getBoundingClientRect();
      const nx = ((clientX - rect.left) / rect.width) * 2 - 1;
      const ny = -(((clientY - rect.top) / rect.height) * 2 - 1);

      const { eye, target } = this.getCameraState();
      const fwd = norm([target[0] - eye[0], target[1] - eye[1], target[2] - eye[2]]);
      const right = norm(cross(fwd, [0, 1, 0]));
      const up = cross(right, fwd);
      const aspect = rect.width / Math.max(1, rect.height);
      const tanHalfFov = Math.tan((48 * Math.PI) / 360);

      const dir = norm([
        fwd[0] + right[0] * nx * aspect * tanHalfFov + up[0] * ny * tanHalfFov,
        fwd[1] + right[1] * nx * aspect * tanHalfFov + up[1] * ny * tanHalfFov,
        fwd[2] + right[2] * nx * aspect * tanHalfFov + up[2] * ny * tanHalfFov
      ]);

      let best = null;
      let bestT = Infinity;
      for (const obj of this.objects) {
        const c = obj.center || { x: 0, y: 0, z: 0 };
        const s = obj.size || { x: 0.5, y: 0.5, z: 0.5 };
        const min = [c.x - s.x * 0.5, c.y - s.y * 0.5, c.z - s.z * 0.5];
        const max = [c.x + s.x * 0.5, c.y + s.y * 0.5, c.z + s.z * 0.5];
        const t = rayAabb(eye, dir, min, max);
        if (t !== null && t < bestT) {
          bestT = t;
          best = obj;
        }
      }

      if (best && this.onSelectObject) {
        this.selectedId = best.instanceId;
        this.onSelectObject(best);
      }
    }

    severityColor(sev, isSelected) {
      if (isSelected) return [1.0, 1.0, 1.0, 0.95];
      if (sev === 'Critical') return [0.94, 0.27, 0.27, 0.85];
      if (sev === 'Warning') return [0.96, 0.62, 0.04, 0.85];
      if (sev === 'Info') return [0.0, 0.9, 1.0, 0.78];
      return [0.06, 0.73, 0.51, 0.62];
    }

    loop() {
      this.render();
      requestAnimationFrame(() => this.loop());
    }

    render() {
      const gl = this.gl;
      const dpr = window.devicePixelRatio || 1;
      const w = Math.floor(this.canvas.clientWidth * dpr);
      const h = Math.floor(this.canvas.clientHeight * dpr);
      if (this.canvas.width !== w || this.canvas.height !== h) {
        this.canvas.width = w;
        this.canvas.height = h;
      }

      gl.viewport(0, 0, w, h);
      gl.clearColor(0.03, 0.05, 0.09, 1.0);
      gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
      gl.useProgram(this.program);
      gl.enableVertexAttribArray(this.aPos);

      const aspect = w / Math.max(1, h);
      const proj = perspective((48 * Math.PI) / 180, aspect, 0.1, 200);
      const { eye, target } = this.getCameraState();
      const view = lookAt(eye, target, [0, 1, 0]);
      const vp = mulMat4(proj, view);

      if (this.showGrid) {
        gl.bindBuffer(gl.ARRAY_BUFFER, this.gridBuf);
        gl.vertexAttribPointer(this.aPos, 3, gl.FLOAT, false, 0, 0);
        gl.uniformMatrix4fv(this.uMvp, false, vp);
        gl.uniform4f(this.uColor, 0.16, 0.24, 0.38, 0.45);
        gl.drawArrays(gl.LINES, 0, this.gridCount);
      }

      for (const obj of this.objects) {
        const c = obj.center || { x: 0, y: 0, z: 0 };
        const s = obj.size || { x: 0.5, y: 0.5, z: 0.5 };
        const model = trsMatrix(c.x, c.y, c.z, Math.max(0.18, s.x), Math.max(0.18, s.y), Math.max(0.18, s.z));
        const mvp = mulMat4(vp, model);
        const isSel = this.selectedId !== null && obj.instanceId === this.selectedId;
        const col = this.severityColor(obj.maxSeverity, isSel);

        gl.uniformMatrix4fv(this.uMvp, false, mvp);

        // Translucent solid volume
        gl.bindBuffer(gl.ARRAY_BUFFER, this.faceBuf);
        gl.vertexAttribPointer(this.aPos, 3, gl.FLOAT, false, 0, 0);
        gl.uniform4f(this.uColor, col[0], col[1], col[2], isSel ? 0.42 : 0.22);
        gl.drawArrays(gl.TRIANGLES, 0, 36);

        // Wireframe outline
        if (this.showWire || isSel) {
          gl.bindBuffer(gl.ARRAY_BUFFER, this.edgeBuf);
          gl.vertexAttribPointer(this.aPos, 3, gl.FLOAT, false, 0, 0);
          gl.uniform4f(this.uColor, col[0], col[1], col[2], col[3]);
          gl.drawArrays(gl.LINES, 0, 24);
        }
      }
    }
  }

  function norm(v) {
    const l = Math.hypot(v[0], v[1], v[2]) || 1;
    return [v[0] / l, v[1] / l, v[2] / l];
  }
  function cross(a, b) {
    return [a[1]*b[2]-a[2]*b[1], a[2]*b[0]-a[0]*b[2], a[0]*b[1]-a[1]*b[0]];
  }
  function dot(a, b) { return a[0]*b[0] + a[1]*b[1] + a[2]*b[2]; }

  function perspective(fov, aspect, near, far) {
    const f = 1 / Math.tan(fov / 2);
    const nf = 1 / (near - far);
    return new Float32Array([
      f / aspect, 0, 0, 0,
      0, f, 0, 0,
      0, 0, (far + near) * nf, -1,
      0, 0, 2 * far * near * nf, 0
    ]);
  }

  function lookAt(eye, target, up) {
    const z = norm([eye[0] - target[0], eye[1] - target[1], eye[2] - target[2]]);
    const x = norm(cross(up, z));
    const y = cross(z, x);
    return new Float32Array([
      x[0], y[0], z[0], 0,
      x[1], y[1], z[1], 0,
      x[2], y[2], z[2], 0,
      -dot(x, eye), -dot(y, eye), -dot(z, eye), 1
    ]);
  }

  function trsMatrix(tx, ty, tz, sx, sy, sz) {
    return new Float32Array([
      sx, 0, 0, 0,
      0, sy, 0, 0,
      0, 0, sz, 0,
      tx, ty, tz, 1
    ]);
  }

  function mulMat4(a, b) {
    const out = new Float32Array(16);
    for (let c = 0; c < 4; c++) {
      for (let r = 0; r < 4; r++) {
        out[c * 4 + r] =
          a[0 * 4 + r] * b[c * 4 + 0] +
          a[1 * 4 + r] * b[c * 4 + 1] +
          a[2 * 4 + r] * b[c * 4 + 2] +
          a[3 * 4 + r] * b[c * 4 + 3];
      }
    }
    return out;
  }

  function rayAabb(orig, dir, min, max) {
    let tmin = -Infinity;
    let tmax = Infinity;
    for (let i = 0; i < 3; i++) {
      const inv = 1 / (Math.abs(dir[i]) < 1e-6 ? 1e-6 : dir[i]);
      let t1 = (min[i] - orig[i]) * inv;
      let t2 = (max[i] - orig[i]) * inv;
      if (t1 > t2) [t1, t2] = [t2, t1];
      tmin = Math.max(tmin, t1);
      tmax = Math.min(tmax, t2);
      if (tmin > tmax) return null;
    }
    return tmin >= 0 ? tmin : tmax;
  }

  window.SpectraWebGLViewport = SpectraWebGLViewport;
})();
