// First-person walk: WASD / arrows move · mouse look · Shift run · Space jump · E open/close door · Esc frees mouse (click to re-lock)
// Real human scale: capsule 1.75 m tall, eyes at 1.6 m, walk 1.4 m/s (normal walking pace), run 3.5 m/s.
using UnityEngine;

namespace IndirammaHouse
{
    [RequireComponent(typeof(CharacterController))]
    public class FirstPersonController : MonoBehaviour
    {
        public Transform cam;
        public float walkSpeed = 1.4f, runSpeed = 3.5f, lookSpeed = 2f, jumpHeight = 0.45f, gravity = -9.81f;
        public Vector3 spawnPosition; public float spawnYaw;
        public bool showHud;   // on when no CameraDirector draws the HUD
        [HideInInspector] public string prompt;
        // filled in by TouchControls on a phone
        [HideInInspector] public Vector2 touchMove, touchLook; [HideInInspector] public bool touchRun, touchJump;
        [HideInInspector] public string useText;      // what the action button would do now ("Open main door"), null = nothing in reach
        [HideInInspector] public float walkedNow, turnedNow;      // for the guide: keys pressed (0-1) and degrees turned in this frame
        Door door; TvSwitch tv; HouseSign sign;
        CharacterController cc; float pitch, vy;
        [Tooltip("Horizontal field of view kept on any Game-view shape (human eyes ~ 80-90 deg comfortable).")]
        public float horizontalFov = 80f;
        Camera eye;

        void Awake() { cc = GetComponent<CharacterController>(); }

        void OnEnable() { if (TouchControls.Active) return; Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; }
        void OnDisable() { useText = null; if (TouchControls.Active) return; Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }

        void Update()
        {
            // Keep a natural horizontal view: a fixed vertical FOV looks like a tube in a tall/square Game view.
            if (eye == null && cam != null) eye = cam.GetComponent<Camera>();
            if (eye != null && eye.aspect > 0)
                eye.fieldOfView = Mathf.Clamp(Camera.HorizontalToVerticalFieldOfView(horizontalFov, eye.aspect), 50f, 75f);
            walkedNow = turnedNow = 0; if (HouseMenu.Open) return;      // the menu has the mouse
            if (TouchControls.Active) Look(touchLook.x, -touchLook.y);
            else if (Input.GetKeyDown(KeyCode.Escape)) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
            else if (Cursor.lockState != CursorLockMode.Locked && Input.GetMouseButtonDown(0)) { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; }

            if (!TouchControls.Active && Cursor.lockState == CursorLockMode.Locked && (MouseHeld || Input.GetMouseButton(0))) Look(Input.GetAxis("Mouse X") * lookSpeed, Input.GetAxis("Mouse Y") * lookSpeed);

            var input = Vector3.ClampMagnitude(new Vector3(Input.GetAxis("Horizontal") + touchMove.x, 0, Input.GetAxis("Vertical") + touchMove.y), 1);
            walkedNow = input.magnitude; float speed = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift) || touchRun ? runSpeed : walkSpeed;
            var move = transform.TransformDirection(input) * speed;
            if (cc.isGrounded)
            {
                if (vy < 0) vy = -1f;
                if (Input.GetKeyDown(KeyCode.Space) || touchJump) vy = Mathf.Sqrt(-2f * gravity * jumpHeight);
            }
            touchJump = false;
            vy += gravity * Time.deltaTime;
            move.y = vy;
            cc.Move(move * Time.deltaTime);

            Find(new Ray(cam.position, cam.forward), TouchControls.Active ? 2.8f : 2.2f);
            useText = door ? (door.isOpen ? "Close " : "Open ") + door.label.Replace(" (left)", "").Replace(" (right)", "").ToLowerInvariant() : tv ? (tv.isOn ? "Switch TV off" : "Switch TV on") : sign ? HouseSwitch.GoText : null;
            prompt = useText == null ? null : "E  " + char.ToLowerInvariant(useText[0]) + useText.Substring(1);
            if (Input.GetKeyDown(KeyCode.E)) Use();

            if (transform.position.y < -10 || Input.GetKeyDown(KeyCode.Backspace)) Respawn();
        }

        // in the web page the browser decides whether the mouse is held; while it is not, drag to look around
#if UNITY_WEBGL && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern int HouseMouse();
        internal static bool MouseHeld => HouseMouse() == 1;
#else
        internal const bool MouseHeld = true;
#endif

        void Look(float right, float up)
        {
            turnedNow += Mathf.Abs(right); transform.Rotate(0, right, 0); pitch = Mathf.Clamp(pitch - up, -85, 85); cam.localEulerAngles = new Vector3(pitch, 0, 0);
        }

        // what is in front: a door within reach, or the TV from across the hall
        void Find(Ray ray, float reach)
        {
            door = null; tv = null; sign = null;
            bool any = Physics.Raycast(ray, out var hit, 5f);
            // looking exactly through the thin gap between two door leaves: a slightly thicker line still finds the door
            if (Physics.SphereCast(ray, 0.02f, out var wide, 5f) && wide.distance < (any ? hit.distance : 5f) - 0.1f && wide.collider.GetComponentInParent<Door>()) hit = wide; else if (!any) return;
            if (hit.distance <= reach) door = hit.collider.GetComponentInParent<Door>();
            tv = hit.collider.GetComponent<TvSwitch>(); sign = hit.collider.GetComponentInParent<HouseSign>();
        }

        public void Use() { if (door) door.Toggle(); else if (tv) tv.Toggle(); else if (sign) HouseSwitch.Go(HouseSwitch.Other, "Gate"); }
        public void UseAt(Vector2 screenPoint) { Find(eye.ScreenPointToRay(screenPoint), 3.5f); Use(); }

        void OnGUI()
        {
            if (!showHud || TouchControls.Active) return;
            var big = new GUIStyle(GUI.skin.label) { fontSize = 22, alignment = TextAnchor.MiddleCenter, richText = true };
            var box = new GUIStyle(GUI.skin.box) { fontSize = 13, alignment = TextAnchor.UpperLeft, padding = new RectOffset(10, 10, 8, 8) };
            float cx = Screen.width / 2f, cy = Screen.height / 2f;
            GUI.Label(new Rect(cx - 10, cy - 14, 20, 28), "+", big);
            if (!string.IsNullOrEmpty(prompt)) GUI.Label(new Rect(cx - 200, cy + 30, 400, 30), "<b>" + prompt + "</b>", big);
            if (Cursor.lockState != CursorLockMode.Locked) GUI.Label(new Rect(cx - 200, cy - 60, 400, 30), "Click in the Game view to look around", big);
            GUI.Box(new Rect(10, 10, 330, 66), "W A S D move · Shift run · Space jump · Mouse look\nE open/close door · Esc free mouse · Backspace respawn", box);
        }

        public void Respawn() => Teleport(spawnPosition, spawnYaw);

        public void Teleport(Vector3 position, float yaw)
        {
            if (cc == null) cc = GetComponent<CharacterController>();
            cc.enabled = false;
            transform.SetPositionAndRotation(position, Quaternion.Euler(0, yaw, 0));
            cc.enabled = true; vy = 0; pitch = 0; cam.localEulerAngles = Vector3.zero;
        }
    }
}
