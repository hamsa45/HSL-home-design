// On-screen controls for phones and tablets. Appears by itself on a phone; on a computer start the app with  -touch  to try it with the mouse.
// Left thumb: walk · right thumb: look · tap a door or the TV: use it · buttons: All houses, language, Menu, Run, Jump. On the home screen and on the floor plan the fingers go to HouseHome and HousePlan.
using System.Collections.Generic;
using UnityEngine;

namespace IndirammaHouse
{
    [DefaultExecutionOrder(-50)]
    public class TouchControls : MonoBehaviour
    {
        public struct Finger { public int id; public Vector2 pos; public TouchPhase phase; }   // pos: pixels from the TOP left, like the drawing code
        public static bool Active { get; private set; }
        public static System.Action<List<Finger>> fakeFingers;     // used by the automatic test

        // known before the player wakes up, so a phone is never asked for its mouse
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Find() { Active = Application.isMobilePlatform || System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-touch") >= 0; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        internal static void Create()
        {
            if (Active) new GameObject("Touch controls").AddComponent<TouchControls>();
        }

        enum Id { None, Menu, Jump, Run, Use, Walk, Roof, Houses, Language }
        struct Button { public Rect r; public string text; public Id id; public bool on; }
        static TouchControls me;

        CameraDirector director; FirstPersonController fpc;
        readonly List<Finger> fingers = new List<Finger>(); readonly List<Button> buttons = new List<Button>();
        bool run; int walkView; Id pressed;
        int moveId = -1, lookId = -1; Vector2 moveStart, stick, lookLast, lookStart; float lookTime, pinch, u, backTime = -9; Rect safe;
        string toast; float toastTime = -9;

        void Start()
        {
            director = FindAnyObjectByType<CameraDirector>(FindObjectsInactive.Include); fpc = FindAnyObjectByType<FirstPersonController>(FindObjectsInactive.Include);
            me = this; Dragged = 0;
            if (HouseSwitch.Busy) Say(HouseSwitch.Here);      // arrived from the other house
            if (director == null) return;
            for (int i = 0; i < director.views.Count; i++) if (director.views[i].name.StartsWith("Walk")) walkView = i;
        }

        bool Walking => director == null || director.Current == walkView;
        public static void Say(string s) { if (!me) return; me.toast = s; me.toastTime = Time.time; }
        // what HouseGuide needs to know
        public const float WalkPart = 0.42f;      // this part of the screen, from the left, walks; the rest looks around
        public static Vector2 Stick => me ? me.stick : Vector2.zero; public static int Fingers => me ? me.fingers.Count : 0; public static Rect Safe { get { var sa = Screen.safeArea; return new Rect(sa.x, Screen.height - sa.yMax, sa.width, sa.height); } }
        public static float Turned { get; private set; } public static float Dragged { get; private set; }      // degrees turned by the finger in this frame; how far it dragged the house since the view was opened
        public static Vector2 StickCentre => me ? me.Centre : Vector2.zero; public static Rect MenuButton => HouseMenu.MenuButton(Screen.height / 400f, Safe);
        Vector2 Centre => moveId >= 0 ? moveStart : new Vector2(safe.x + 92 * u, safe.yMax - 92 * u);

        // ----------------------------------------------------------------- every frame: layout, fingers, actions
        void Update()
        {
            if (fpc == null || HouseSwitch.Busy) return;
            u = Screen.height / 400f; safe = Safe; BackButton(); Layout(); ReadFingers();
            if (HouseHome.Open || HousePlan.Open)
            {
                moveId = lookId = -1; stick = Vector2.zero; pressed = Id.None; if (HouseHome.Open) HouseHome.Touch(fingers); else HousePlan.Touch(fingers); return;
            }
            Turned = 0; fpc.touchMove = fpc.touchLook = Vector2.zero; fpc.touchRun = run; float spread = -1; Vector2 orbitDrag = Vector2.zero;
            var orbit = Walking ? null : director.views[director.Current].go.GetComponent<OrbitCamera>();

            foreach (var f in fingers)
            {
                if (f.phase == TouchPhase.Began)
                {
                    if (HouseMenu.Open) { HouseMenu.Tap(f.pos); continue; }
                    if (HouseGuide.Tap(f.pos)) continue;
                    int b = Hit(f.pos);
                    if (b >= 0) { pressed = buttons[b].id; Press(pressed); continue; }
                    else if (Walking && moveId < 0 && f.pos.x < safe.x + safe.width * WalkPart) { moveId = f.id; moveStart = f.pos; stick = Vector2.zero; }
                    else if (lookId < 0) { lookId = f.id; lookLast = lookStart = f.pos; lookTime = Time.time; }
                }
                bool end = f.phase == TouchPhase.Ended || f.phase == TouchPhase.Canceled;
                if (f.id == moveId)
                {
                    stick = Vector2.ClampMagnitude((f.pos - moveStart) / (52 * u), 1);
                    if (end) { moveId = -1; stick = Vector2.zero; }
                }
                else if (f.id == lookId)
                {
                    var d = (f.pos - lookLast) / u; lookLast = f.pos;
                    if (Walking) { fpc.touchLook += new Vector2(d.x, d.y) * 0.32f; Turned += Mathf.Abs(d.x) * 0.32f; } else { orbitDrag += d; Dragged += d.magnitude; }
                    if (end)
                    {
                        lookId = -1;
                        if (Walking && f.phase == TouchPhase.Ended && Time.time - lookTime < 0.35f && (f.pos - lookStart).magnitude < 14 * u) fpc.UseAt(new Vector2(f.pos.x, Screen.height - f.pos.y));
                    }
                }
            }
            if (fingers.Count == 0) { moveId = lookId = -1; stick = Vector2.zero; pressed = Id.None; }
            if (fingers.Count >= 2 && orbit) spread = (fingers[0].pos - fingers[1].pos).magnitude;
            if (orbit && !HouseMenu.Open)
            {
                if (spread > 0) { if (pinch > 0) orbit.distance *= Mathf.Clamp(pinch / spread, 0.8f, 1.25f); }
                else { orbit.yaw += orbitDrag.x * 0.35f; orbit.pitch += orbitDrag.y * 0.3f; }
                orbit.Apply();
            }
            pinch = spread; if (Walking) fpc.touchLook.x += HouseGuide.DemoTurn;
            float m = stick.magnitude; if (m > 0.12f) fpc.touchMove = new Vector2(stick.x, -stick.y) * ((m - 0.12f) / 0.88f / m);
        }

        void BackButton()      // of an Android phone: menu, view, house, home screen, out
        {
            if (!Application.isMobilePlatform || !Input.GetKeyDown(KeyCode.Escape)) return;
            if (HouseMenu.Open) HouseMenu.Close(); else if (HouseHome.Open) { if (Time.time - backTime < 2.5f) Application.Quit(); else { backTime = Time.time; Say("Press back again to close"); } } else if (!Walking) director.Select(walkView); else HouseHome.Show();
        }

        void ReadFingers()
        {
            fingers.Clear();
            if (fakeFingers != null) { fakeFingers(fingers); return; }
            for (int i = 0; i < Input.touchCount; i++) { var t = Input.GetTouch(i); fingers.Add(new Finger { id = t.fingerId, pos = new Vector2(t.position.x, Screen.height - t.position.y), phase = t.phase }); }
            if (fingers.Count == 0 && !Application.isMobilePlatform) AddMouse(fingers);
        }
        internal static void AddMouse(List<Finger> fingers)
        {
            if (Input.GetMouseButton(0) || Input.GetMouseButtonUp(0))
                fingers.Add(new Finger { id = 99, pos = new Vector2(Input.mousePosition.x, Screen.height - Input.mousePosition.y), phase = Input.GetMouseButtonDown(0) ? TouchPhase.Began : Input.GetMouseButtonUp(0) ? TouchPhase.Ended : TouchPhase.Moved });
        }

        int Hit(Vector2 p) { for (int i = buttons.Count - 1; i >= 0; i--) if (buttons[i].r.Contains(p)) return i; return -1; }

        void Press(Id id)
        {
            switch (id)
            {
                case Id.Menu: if (HouseGuide.Step >= 0) HouseGuide.Finish(); HouseMenu.Toggle(); break;
                case Id.Jump: fpc.touchJump = true; break;
                case Id.Run: run = !run; break;
                case Id.Use: fpc.Use(); break;
                case Id.Walk: director.Select(walkView); break;
                case Id.Roof: director.ToggleRoof(); break;
                case Id.Houses: HouseHome.Show(); break;
                case Id.Language: Te.SetEnglish(!Te.English); break;
            }
        }

        // ----------------------------------------------------------------- layout (units: 1/400 of the screen height)
        void Add(float x, float y, float w, float h, string text, Id id, bool on = false) => buttons.Add(new Button { r = new Rect(x, y, w, h), text = text, id = id, on = on });

        void Layout()
        {
            buttons.Clear(); if (HouseMenu.Open || HouseHome.Open || HousePlan.Open) return;
            float R = safe.xMax - 16 * u, B = safe.yMax - 16 * u;
            bool guide = HouseGuide.Showing; if (guide && HouseGuide.Step < 2) return;       // one thing at a time
            void Put(Rect r, string text, Id id) => Add(r.x, r.y, r.width, r.height, text, id);
            Put(MenuButton, "Menu", Id.Menu); if (guide) return; Put(HouseMenu.LanguageButton(u, safe), "Other language", Id.Language); Put(HouseMenu.HousesButton(u, safe), "All houses", Id.Houses);
            if (!Walking)
            {
                Add(safe.center.x - 85 * u, B - 50 * u, 170 * u, 50 * u, "Walk inside", Id.Walk);
                Add(R - 130 * u, B - 50 * u, 130 * u, 50 * u, director.RoofVisible ? "Lift roof" : "Put roof back", Id.Roof);
                return;
            }
            // one block of tiles under the right thumb: what is in front of you, below it Run and Jump
            Add(R - 91 * u, B - 66 * u, 91 * u, 66 * u, "Jump", Id.Jump); Add(R - 190 * u, B - 66 * u, 91 * u, 66 * u, "Run", Id.Run, run);
            if (fpc.useText != null) Add(R - 190 * u, B - 128 * u, 190 * u, 54 * u, fpc.useText, Id.Use);
        }

        // ----------------------------------------------------------------- drawing
        static readonly Color line = new Color(1, 1, 1, 0.55f); static readonly string[] sides = { "up", "right", "down", "left" };

        void OnGUI()
        {
            if (Event.current.type != EventType.Repaint || fpc == null || u <= 0 || HouseMenu.Open) return; bool own = HouseHome.Open || HousePlan.Open; if (HouseHome.Open) GUI.depth = -13;
            if (Walking && !own && !(HouseGuide.Showing && HouseGuide.Step > 0))
            {
                var c = Centre; float R = 60 * u, k = 26 * u; var p = c + (moveId >= 0 ? stick : HouseGuide.DemoStick) * 52 * u; var ring = new Rect(c.x - R, c.y - R, 2 * R, 2 * R);
                HouseMenu.Box(ring, new Color(0.08f, 0.09f, 0.11f, 0.45f), R); HouseMenu.Ring(ring, line, 1.4f * u, R); for (int i = 0; i < 4; i++) { var a = c + new Vector2(i == 1 ? 1 : i == 3 ? -1 : 0, i == 2 ? 1 : i == 0 ? -1 : 0) * 44 * u; HouseMenu.Icon(new Rect(a.x - 9 * u, a.y - 9 * u, 18 * u, 18 * u), sides[i], HouseMenu.White); } HouseMenu.Box(new Rect(p.x - k, p.y - k, 2 * k, 2 * k), new Color(1, 1, 1, 0.75f), k);
                float s = 2.5f * u; HouseMenu.Box(new Rect(Screen.width / 2f - s, Screen.height / 2f - s, 2 * s, 2 * s), new Color(1, 1, 1, fpc.useText != null ? 0.95f : 0.5f), s);
            }
            foreach (var b in buttons)
            {
                if (b.id == Id.Language) { HouseMenu.Letters(b.r, u); continue; }
                bool strong = b.on || b.id == Id.Use || b.id == Id.Walk; bool down = pressed == b.id;
                HouseMenu.Box(b.r, down ? HouseMenu.White : strong ? HouseMenu.Turmeric : HouseMenu.Glass, 14 * u);
                Color ink = down || strong ? HouseMenu.Granite : HouseMenu.White; float at = 8 * u; if (b.id == Id.Houses) { HouseMenu.Icon(new Rect(b.r.x + 9 * u, b.r.center.y - 11 * u, 22 * u, 22 * u), "home", ink); at = 32 * u; }
                Te.Draw(new Rect(b.r.x + at, b.r.y, b.r.width - at - 8 * u, b.r.height), b.text, 16 * u, ink);
            }
            float left = own ? safe.x + 16 * u : HouseMenu.HousesButton(u, safe).xMax + 8 * u, top = safe.y + (own ? 70 : 14) * u, room = HouseMenu.LanguageButton(u, safe).x - 8 * u - left;
            if (Time.time - toastTime < 2.2f && !HouseGuide.Showing) { float w = Mathf.Min(Te.Width(toast, 16 * u) + 28 * u, room); Hint(new Rect(left, top, w, 42 * u), toast); }
        }
        void Hint(Rect r, string text) { HouseMenu.Box(r, HouseMenu.Glass, 14 * u); Te.Draw(new Rect(r.x + 10 * u, r.y, r.width - 20 * u, r.height), text, 16 * u, HouseMenu.White); }
    }
}
