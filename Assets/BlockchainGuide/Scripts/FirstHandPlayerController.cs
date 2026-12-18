using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace BlockchainGuide
{
    /// <summary>
    /// First-Hand style mouse & keyboard controller:
    /// - Free cursor by default for effortless point-and-click OR drag-and-drop orb interaction.
    /// - Hold Right-Click (or press Tab) for smooth mouse-look, WASD/Arrows to walk.
    /// - Articulated 3D cybernetic hand tracks cursor & carries orbs cleanly to the console socket.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class FirstHandPlayerController : MonoBehaviour
    {
        [Header("Movement & Look")]
        [SerializeField] private float walkSpeed = 3.6f;
        [SerializeField] private float sprintSpeed = 5.4f;
        [SerializeField] private float mouseSensitivity = 0.16f;
        [SerializeField] private float gravity = -14f;

        [Header("Camera & 3D Hand Rig")]
        [SerializeField] private Transform cameraPivot;
        [SerializeField] private Transform handRoot;
        [SerializeField] private Transform heldOrbSocket;
        [SerializeField] private Transform[] fingerPivots;
        [SerializeField] private Renderer palmCoreRenderer;
        [SerializeField] private Light handScanLight;

        [Header("Hand Poses")]
        [SerializeField] private Vector3 relaxedLocalPos = new Vector3(0.24f, -0.23f, 0.34f);
        [SerializeField] private Vector3 relaxedLocalEuler = new Vector3(-16f, -18f, 18f);
        [SerializeField] private Vector3 showLocalPos = new Vector3(0.11f, -0.05f, 0.54f);
        [SerializeField] private Vector3 showLocalEuler = new Vector3(-82f, -6f, 4f);
        [SerializeField] private Vector3 carryLocalPos = new Vector3(0.10f, -0.09f, 0.52f);
        [SerializeField] private Vector3 carryLocalEuler = new Vector3(-56f, -10f, 6f);
        [SerializeField] private float poseLerpSpeed = 14f;
        [SerializeField] private float minShowDuration = 0.65f;
        [SerializeField] private float dragThresholdSeconds = 0.22f;

        [Header("Interaction & HUD")]
        [SerializeField] private float interactRange = 4.5f;
        [SerializeField] private Text promptLabel;

        public bool IsShowingHand => _showWeight > 0.45f;
        public Transform ViewCameraTransform => cameraPivot != null ? cameraPivot : transform;
        public InteractiveOrb HeldOrb => _heldOrb;

        private CharacterController _cc;
        private Camera _cam;
        private float _pitch;
        private float _verticalVel;
        private float _showHoldTimer;
        private float _showWeight;
        private float _carryWeight;
        private float _grabCurlWeight;
        private float _walkBobPhase;
        private Material _palmCoreMat;

        private InteractiveOrb _heldOrb;
        private InteractiveOrb _hoveredOrb;
        private ConsoleOrbSocket _hoveredSocket;
        private ReturnPortalOrb _hoveredReturnOrb;
        private PitShapeItem _heldShape;
        private PitShapeItem _hoveredShape;
        private PitConsoleSocket _hoveredPit;
        private PitConsoleSocket _cachedPit;
        private PointerControllerItem _hoveredController;
        private PointerControllerItem _heldController;
        private ConsoleOrbSocket _cachedSocket;
        private bool _fpsLockMode;
        private float _mouseGrabTime;
        private bool _draggingWithMouse;

        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        private void Awake()
        {
            _cc = GetComponent<CharacterController>();
            if (cameraPivot == null && Camera.main != null)
                cameraPivot = Camera.main.transform;
            _cam = cameraPivot != null ? cameraPivot.GetComponent<Camera>() : Camera.main;

            if (cameraPivot != null)
            {
                _pitch = cameraPivot.localEulerAngles.x;
                if (_pitch > 180f) _pitch -= 360f;
            }

            if (palmCoreRenderer != null)
                _palmCoreMat = palmCoreRenderer.material;

            _cachedSocket = FindFirstObjectByType<ConsoleOrbSocket>();
            _cachedPit = FindFirstObjectByType<PitConsoleSocket>();

            // Start with free visible mouse cursor so user can point/click/drag orbs immediately
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void Update()
        {
            HandleCursorAndLook();
            HandleMove();
            HandleOrbAndHandInteraction();
        }

        private void HandleCursorAndLook()
        {
            var kb = Keyboard.current;
            var mouse = Mouse.current;

            if (kb != null && kb.tabKey.wasPressedThisFrame)
            {
                _fpsLockMode = !_fpsLockMode;
                Cursor.lockState = _fpsLockMode ? CursorLockMode.Locked : CursorLockMode.None;
                Cursor.visible = !_fpsLockMode;
            }
            else if (kb != null && kb.escapeKey.wasPressedThisFrame && _fpsLockMode)
            {
                _fpsLockMode = false;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }

            bool rightDragLook = mouse != null && mouse.rightButton.isPressed && _heldOrb == null && _heldShape == null;
            if ((_fpsLockMode || rightDragLook) && mouse != null && cameraPivot != null)
            {
                Vector2 delta = mouse.delta.ReadValue() * mouseSensitivity;
                transform.Rotate(Vector3.up, delta.x, Space.World);
                _pitch = Mathf.Clamp(_pitch - delta.y, -75f, 75f);
                cameraPivot.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
            }
        }

        private void HandleMove()
        {
            var kb = Keyboard.current;
            Vector2 moveInput = Vector2.zero;
            if (kb != null)
            {
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) moveInput.y += 1f;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) moveInput.y -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) moveInput.x += 1f;
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) moveInput.x -= 1f;
            }

            if (moveInput.sqrMagnitude > 1f) moveInput.Normalize();
            bool sprinting = kb != null && (kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed);
            float speed = sprinting ? sprintSpeed : walkSpeed;

            Vector3 horiz = (transform.right * moveInput.x + transform.forward * moveInput.y) * speed;
            if (_cc.isGrounded && _verticalVel < 0f) _verticalVel = -2f;
            _verticalVel += gravity * Time.deltaTime;

            _cc.Move(new Vector3(horiz.x, _verticalVel, horiz.z) * Time.deltaTime);
            if (moveInput.sqrMagnitude > 0.01f)
                _walkBobPhase += Time.deltaTime * (sprinting ? 11f : 7.5f);
        }

        private void HandleOrbAndHandInteraction()
        {
            if (_cachedSocket != null && _cachedSocket.IsTransitioning)
            {
                UpdateHandAnimation();
                if (promptLabel != null) promptLabel.text = string.Empty;
                return;
            }

            UpdateTargeting();

            var kb = Keyboard.current;
            var mouse = Mouse.current;
            bool ePressed = kb != null && kb.eKey.wasPressedThisFrame;
            bool leftDown = mouse != null && mouse.leftButton.wasPressedThisFrame;
            bool leftUp = mouse != null && mouse.leftButton.wasReleasedThisFrame;
            bool leftHeld = mouse != null && mouse.leftButton.isPressed;
            bool rightDown = mouse != null && mouse.rightButton.wasPressedThisFrame;
            bool gPressed = kb != null && kb.gKey.wasPressedThisFrame;

            if (_heldOrb == null && _heldShape == null)
            {
                if ((leftDown || ePressed) && _hoveredController != null && _heldController == null)
                {
                    PickUpController(_hoveredController);
                }
                else if ((leftDown || ePressed) && _hoveredOrb != null)
                {
                    PickUpOrb(_hoveredOrb, leftDown);
                }
                else if ((leftDown || ePressed) && _hoveredShape != null)
                {
                    PickUpShape(_hoveredShape, leftDown);
                }
                else if ((leftDown || ePressed) && _hoveredReturnOrb != null)
                {
                    _hoveredReturnOrb.ActivateReturn();
                }
                else if (gPressed && _heldController != null)
                {
                    _heldController.ReturnToTable();
                    _heldController = null;
                }
                else if (leftDown || ePressed)
                {
                    _showHoldTimer = minShowDuration;
                }
                else if (leftHeld || (kb != null && kb.eKey.isPressed))
                {
                    _showHoldTimer = Mathf.Max(_showHoldTimer, 0.12f);
                }
                else if (_showHoldTimer > 0f)
                {
                    _showHoldTimer -= Time.deltaTime;
                }
            }
            else if (_heldShape != null)
            {
                _showHoldTimer = 0f;
                if (_draggingWithMouse && leftUp)
                {
                    float holdElapsed = Time.time - _mouseGrabTime;
                    _draggingWithMouse = false;
                    if (holdElapsed >= dragThresholdSeconds)
                    {
                        if (_hoveredPit != null) PlaceHeldShapeInPit(_hoveredPit);
                        else DropHeldShapeToCradle();
                    }
                }
                else if (leftDown || ePressed)
                {
                    if (_hoveredPit != null) PlaceHeldShapeInPit(_hoveredPit);
                }
                else if (rightDown || gPressed)
                {
                    DropHeldShapeToCradle();
                }
            }
            else
            {
                _showHoldTimer = 0f;

                // Support BOTH Drag-and-Drop release on console AND single-click/E placement
                if (_draggingWithMouse && leftUp)
                {
                    float holdElapsed = Time.time - _mouseGrabTime;
                    _draggingWithMouse = false;
                    if (holdElapsed >= dragThresholdSeconds)
                    {
                        if (_hoveredSocket != null)
                            PlaceHeldOrbInSocket(_hoveredSocket);
                        else
                            DropHeldOrbToCradle();
                    }
                }
                else if (leftDown || ePressed)
                {
                    if (_hoveredSocket != null)
                        PlaceHeldOrbInSocket(_hoveredSocket);
                }
                else if (rightDown || gPressed)
                {
                    DropHeldOrbToCradle();
                }
            }

            UpdateHandAnimation();
            UpdatePromptHUD();
        }

        private void PickUpOrb(InteractiveOrb orb, bool viaMouse)
        {
            if (_cachedSocket != null && _cachedSocket.PlacedOrb == orb)
                _cachedSocket.ClearOrb(orb);

            _heldOrb = orb;
            _heldOrb.Grab(heldOrbSocket != null ? heldOrbSocket : handRoot);
            _draggingWithMouse = viaMouse;
            _mouseGrabTime = Time.time;
            _showHoldTimer = minShowDuration;
            if (_cachedSocket != null) _cachedSocket.NotifyHoldingOrb(_heldOrb);
        }

        private void PlaceHeldOrbInSocket(ConsoleOrbSocket socket)
        {
            socket.PlaceOrb(_heldOrb);
            _heldOrb = null;
            _draggingWithMouse = false;
            _showHoldTimer = 0.35f;
        }

        private void DropHeldOrbToCradle()
        {
            if (_heldOrb == null) return;
            _heldOrb.ReturnToCradle();
            _heldOrb = null;
            _draggingWithMouse = false;
            if (_cachedSocket != null) _cachedSocket.NotifyHoldingOrb(null);
        }

        private void PickUpController(PointerControllerItem ctrl)
        {
            _heldController = ctrl;
            _heldController.Grab(heldOrbSocket != null ? heldOrbSocket : handRoot);
            _showHoldTimer = minShowDuration;
        }

        private void PickUpShape(PitShapeItem shape, bool viaMouse)
        {
            _heldShape = shape;
            Transform holdTarget = _heldController != null
                ? _heldController.BeamHoldPoint
                : (heldOrbSocket != null ? heldOrbSocket : handRoot);
            _heldShape.Grab(holdTarget);
            if (_heldController != null) _heldController.SetBeamTarget(_heldShape.transform);
            _draggingWithMouse = viaMouse;
            _mouseGrabTime = Time.time;
            _showHoldTimer = minShowDuration;
            if (_cachedPit != null)
            {
                _cachedPit.NotifyHoldingShape(_heldShape);
                if (!_cachedPit.IsComplete && shape.Kind != _cachedPit.ExpectedKind)
                    _cachedPit.PlayOrderWarningVoice(_cachedPit.ExpectedKind);
            }
        }

        private void PlaceHeldShapeInPit(PitConsoleSocket pit)
        {
            pit.TryPlaceShape(_heldShape);
            if (_heldController != null) _heldController.SetBeamTarget(null);
            _heldShape = null;
            _draggingWithMouse = false;
            _showHoldTimer = 0.35f;
        }

        private void DropHeldShapeToCradle()
        {
            if (_heldShape == null) return;
            _heldShape.ReturnToCradle();
            if (_heldController != null) _heldController.SetBeamTarget(null);
            _heldShape = null;
            _draggingWithMouse = false;
            if (_cachedPit != null) _cachedPit.NotifyHoldingShape(null);
        }

        private Ray GetActivePointerRay()
        {
            if (Cursor.lockState == CursorLockMode.Locked || Mouse.current == null)
                return new Ray(_cam.transform.position, _cam.transform.forward);

            Vector2 mousePos = Mouse.current.position.ReadValue();
            return _cam.ScreenPointToRay(mousePos);
        }

        private void UpdateTargeting()
        {
            if (_hoveredOrb != null) { _hoveredOrb.SetHovered(false); _hoveredOrb = null; }
            if (_hoveredSocket != null) { _hoveredSocket.SetHovered(false); _hoveredSocket = null; }
            if (_hoveredReturnOrb != null) { _hoveredReturnOrb.SetHovered(false); _hoveredReturnOrb = null; }
            if (_hoveredShape != null) { _hoveredShape.SetHovered(false); _hoveredShape = null; }
            if (_hoveredPit != null) { _hoveredPit.SetHovered(false); _hoveredPit = null; }
            _hoveredController = null;
            if (_cam == null) return;

            Ray ray = GetActivePointerRay();
            RaycastHit[] hits = Physics.SphereCastAll(ray, 0.14f, interactRange, ~0, QueryTriggerInteraction.Collide);
            float bestOrbDist = float.MaxValue;
            float bestSocketDist = float.MaxValue;
            float bestReturnDist = float.MaxValue;
            float bestShapeDist = float.MaxValue;
            float bestPitDist = float.MaxValue;
            float bestCtrlDist = float.MaxValue;

            for (int i = 0; i < hits.Length; i++)
            {
                var col = hits[i].collider;
                if (col == null) continue;
                var pCtrl = col.GetComponentInParent<PointerControllerItem>();
                if (pCtrl != null && !pCtrl.IsHeld && hits[i].distance < bestCtrlDist)
                {
                    bestCtrlDist = hits[i].distance;
                    _hoveredController = pCtrl;
                }
                var orb = col.GetComponentInParent<InteractiveOrb>();
                if (orb != null && orb != _heldOrb && hits[i].distance < bestOrbDist)
                {
                    bestOrbDist = hits[i].distance;
                    _hoveredOrb = orb;
                }
                var sock = col.GetComponentInParent<ConsoleOrbSocket>();
                if (sock != null && hits[i].distance < bestSocketDist)
                {
                    bestSocketDist = hits[i].distance;
                    _hoveredSocket = sock;
                }
                var retOrb = col.GetComponentInParent<ReturnPortalOrb>();
                if (retOrb != null && hits[i].distance < bestReturnDist)
                {
                    bestReturnDist = hits[i].distance;
                    _hoveredReturnOrb = retOrb;
                }
                var shape = col.GetComponentInParent<PitShapeItem>();
                if (shape != null && shape != _heldShape && shape.State != PitShapeState.LockedInPit && hits[i].distance < bestShapeDist)
                {
                    bestShapeDist = hits[i].distance;
                    _hoveredShape = shape;
                }
                var pit = col.GetComponentInParent<PitConsoleSocket>();
                if (pit != null && hits[i].distance < bestPitDist)
                {
                    bestPitDist = hits[i].distance;
                    _hoveredPit = pit;
                }
            }

            if (_heldOrb != null && _hoveredSocket == null && _cachedSocket != null)
            {
                Vector3 toSock = _cachedSocket.SocketPoint.position - ray.origin;
                float proj = Vector3.Dot(toSock, ray.direction);
                if (proj > 0f && proj <= interactRange)
                {
                    Vector3 closest = ray.origin + ray.direction * proj;
                    if (Vector3.Distance(closest, _cachedSocket.SocketPoint.position) <= 0.55f)
                        _hoveredSocket = _cachedSocket;
                }
            }

            if (_heldShape != null && _hoveredPit == null && _cachedPit != null)
            {
                Vector3 toPit = _cachedPit.ActiveDropTarget.position - ray.origin;
                float proj = Vector3.Dot(toPit, ray.direction);
                if (proj > 0f && proj <= interactRange)
                {
                    Vector3 closest = ray.origin + ray.direction * proj;
                    if (Vector3.Distance(closest, _cachedPit.ActiveDropTarget.position) <= 0.70f)
                        _hoveredPit = _cachedPit;
                }
            }

            if (_hoveredOrb != null) _hoveredOrb.SetHovered(true);
            if (_hoveredSocket != null) _hoveredSocket.SetHovered(true);
            if (_hoveredReturnOrb != null) _hoveredReturnOrb.SetHovered(true);
            if (_hoveredShape != null) _hoveredShape.SetHovered(true);
            if (_hoveredPit != null) _hoveredPit.SetHovered(true);
        }

        private void UpdateHandAnimation()
        {
            float targetShow = (_showHoldTimer > 0f) ? 1f : 0f;
            float targetCarry = (_heldOrb != null || _heldShape != null) ? 1f : 0f;
            _showWeight = Mathf.Lerp(_showWeight, targetShow, Time.deltaTime * poseLerpSpeed);
            _carryWeight = Mathf.Lerp(_carryWeight, targetCarry, Time.deltaTime * poseLerpSpeed);

            if (handRoot != null)
            {
                float bobX = Mathf.Cos(_walkBobPhase * 0.5f) * 0.007f * (1f - Mathf.Max(_showWeight, _carryWeight) * 0.7f);
                float bobY = Mathf.Sin(_walkBobPhase) * 0.009f * (1f - Mathf.Max(_showWeight, _carryWeight) * 0.7f);

                Vector3 basePos = Vector3.Lerp(relaxedLocalPos, carryLocalPos, _carryWeight);
                basePos = Vector3.Lerp(basePos, showLocalPos, _showWeight * (1f - _carryWeight * 0.65f));

                // Subtle cursor steering so moving the mouse smoothly glides the 3D hand + carried orb
                if (Cursor.lockState != CursorLockMode.Locked && Mouse.current != null && Screen.width > 0 && Screen.height > 0)
                {
                    Vector2 mp = Mouse.current.position.ReadValue();
                    float nx = Mathf.Clamp((mp.x / Screen.width) * 2f - 1f, -1f, 1f);
                    float ny = Mathf.Clamp((mp.y / Screen.height) * 2f - 1f, -1f, 1f);
                    float trackScale = Mathf.Lerp(0.35f, 1.0f, Mathf.Max(_carryWeight, (_hoveredOrb != null || _hoveredShape != null) ? 0.65f : 0f));
                    basePos += new Vector3(nx * 0.24f * trackScale, ny * 0.16f * trackScale, 0f);
                }

                Quaternion baseRot = Quaternion.Slerp(Quaternion.Euler(relaxedLocalEuler), Quaternion.Euler(carryLocalEuler), _carryWeight);
                baseRot = Quaternion.Slerp(baseRot, Quaternion.Euler(showLocalEuler), _showWeight * (1f - _carryWeight * 0.7f));

                handRoot.localPosition = basePos + new Vector3(bobX, bobY, 0f);
                handRoot.localRotation = baseRot;
            }

            bool isHolding = _heldOrb != null || _heldShape != null || _heldController != null;
            bool isReaching = !isHolding && (_hoveredOrb != null || _hoveredShape != null || _hoveredController != null);
            float targetGrabCurl = isHolding ? 1f : (isReaching ? 0.25f : 0f);
            _grabCurlWeight = Mathf.Lerp(_grabCurlWeight, targetGrabCurl, Time.deltaTime * 14f);

            if (fingerPivots != null)
            {
                float openCurl = Mathf.Lerp(26f, 4f, _showWeight);
                for (int i = 0; i < fingerPivots.Length; i++)
                {
                    var pivot = fingerPivots[i];
                    if (pivot == null) continue;

                    bool isThumb = pivot.name.IndexOf("Thumb", System.StringComparison.OrdinalIgnoreCase) >= 0;
                    float heldAngle = isThumb ? 44f : 64f;
                    float reachAngle = isThumb ? 10f : 12f;
                    float targetCurl = Mathf.Lerp(openCurl, heldAngle, _grabCurlWeight);
                    if (isReaching) targetCurl = Mathf.Lerp(openCurl, reachAngle, 0.7f);

                    pivot.localRotation = isThumb
                        ? Quaternion.Euler(targetCurl * 0.7f, 0f, -targetCurl * 0.45f)
                        : Quaternion.Euler(targetCurl, 0f, 0f);

                    // Also curl intermediate/distal segments if present for a realistic fist/clasp
                    var inter = pivot.parent != null ? pivot.Find(isThumb ? "ThumbMesh/ThumbProximal" : "IndexMesh/FingerIntermediate") : null;
                    if (inter == null)
                    {
                        foreach (Transform child in pivot.GetComponentsInChildren<Transform>(true))
                        {
                            if (child.name == "FingerIntermediate" || child.name == "FingerDistal" || child.name == "ThumbDistal")
                            {
                                child.localRotation = Quaternion.Euler(36f * _grabCurlWeight, 0f, 0f);
                            }
                        }
                    }
                }
            }

            Color glowCol = _heldOrb != null ? _heldOrb.OrbColor : (_heldShape != null ? _heldShape.ThemeColor : new Color(0.12f, 0.82f, 1.0f));
            float glowBoost = (_heldOrb != null || _heldShape != null) ? 2.8f : Mathf.Lerp(1.2f, 3.6f, _showWeight);
            if (_palmCoreMat != null)
            {
                _palmCoreMat.SetColor(BaseColorId, glowCol);
                _palmCoreMat.SetColor(EmissionColorId, glowCol * glowBoost);
            }
            if (handScanLight != null)
            {
                handScanLight.color = glowCol;
                handScanLight.intensity = _heldOrb != null ? 1.1f : Mathf.Lerp(0.15f, 1.3f, _showWeight);
            }
        }

        private void UpdatePromptHUD()
        {
            if (promptLabel == null) return;
            if (_heldShape != null && _hoveredPit != null)
            {
                promptLabel.text = $"[Release / Click / E]  Place {_heldShape.DisplayName} in Pit Console";
                promptLabel.color = new Color(0.25f, 1.0f, 0.72f);
            }
            else if (_heldShape != null)
            {
                promptLabel.text = $"Holding {_heldShape.DisplayName}  —  Move onto Grounded Pit Console & Click / Release";
                promptLabel.color = _heldShape.ThemeColor;
            }
            else if (_heldOrb != null && _hoveredSocket != null)
            {
                promptLabel.text = $"[Release / Click / E]  Put {_heldOrb.OrbTitle} on Console";
                promptLabel.color = new Color(0.25f, 1.0f, 0.72f);
            }
            else if (_heldOrb != null)
            {
                promptLabel.text = $"Holding {_heldOrb.OrbTitle}  —  Move onto Console Socket & Click / Release  |  [Right-Click] Return";
                promptLabel.color = Color.white;
            }
            else if (_hoveredShape != null)
            {
                promptLabel.text = $"[Click / Drag / E]  Pick Up {_hoveredShape.DisplayName}";
                promptLabel.color = _hoveredShape.ThemeColor;
            }
            else if (_hoveredOrb != null)
            {
                promptLabel.text = $"[Click / Drag / E]  Pick Up {_hoveredOrb.OrbTitle}";
                promptLabel.color = _hoveredOrb.OrbColor;
            }
            else if (_hoveredReturnOrb != null)
            {
                promptLabel.text = $"[Click / E]  {_hoveredReturnOrb.PromptTitle}";
                promptLabel.color = new Color(1.0f, 0.72f, 0.30f);
            }
            else
            {
                promptLabel.text = string.Empty;
            }
        }
    }
}
