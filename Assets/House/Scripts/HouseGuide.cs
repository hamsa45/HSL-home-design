// Shows people who never played a game how to move: where to put the finger, what to do with it and what happens. A step ends when they have done it themselves.
// Phone: the left part of the screen walks, the right part looks around (the real touch areas), then doors and the menu. Computer: arrow keys, mouse, then the keys E and M.
// It comes until it was finished once on this device, and any time from the menu ("How to move").
using UnityEngine;

namespace IndirammaHouse
{
    [DefaultExecutionOrder(-55)]
    public class HouseGuide : MonoBehaviour
    {
        const int Off = -1, Walk = 0, Look = 1, Rest = 2;
        public static int Step { get; private set; } = Off;
        public static bool Showing => me && Step != Off && me.Walking && !HouseMenu.Open && !HouseSwitch.Busy;
        public static Vector2 DemoStick { get; private set; } public static float DemoTurn { get; private set; }      // the hand really moves the stick, and really turns the view a little

        static HouseGuide me; static float walked, looked; static bool turnedHouse;
        CameraDirector director; FirstPersonController fpc; float since, praise = -1, idle, demo, hand, orbitTime; Rect skip, ok; GUIStyle key;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void First() { Step = PlayerPrefs.GetInt("Guide seen", 0) == 1 ? Off : Walk; walked = looked = 0; turnedHouse = false; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        internal static void Create() { if (FindAnyObjectByType<CameraDirector>()) new GameObject("House guide").AddComponent<HouseGuide>(); }

        void Awake() { me = this; director = FindAnyObjectByType<CameraDirector>(); fpc = FindAnyObjectByType<FirstPersonController>(FindObjectsInactive.Include); since = Time.time; }

        public static void Begin() { Step = Walk; walked = looked = 0; if (me) { me.praise = -1; me.since = Time.time; } }
        public static void Finish() { Step = Off; DemoStick = Vector2.zero; DemoTurn = 0; PlayerPrefs.SetInt("Guide seen", 1); PlayerPrefs.Save(); }

        bool Walking => fpc && fpc.isActiveAndEnabled;

        // ----------------------------------------------------------------- what the person has done so far
        void Update()
        {
            DemoStick = Vector2.zero; DemoTurn = 0; hand = 0; float dt = Time.deltaTime; bool phone = TouchControls.Active;
            if (phone && !turnedHouse && Orbiting) { orbitTime += dt; if (TouchControls.Dragged > 20 || orbitTime > 9) turnedHouse = true; }
            if (!Showing) return;
            if (phone) { if (TouchControls.Stick.magnitude > 0.3f) walked += dt; looked += TouchControls.Turned / 40f; }
            else { if (fpc.walkedNow > 0.3f) walked += dt; looked += fpc.turnedNow / 60f; }

            int now = walked < 1 ? Walk : looked < 1 ? Look : Rest;
            if (now != Step && praise < 0) praise = Time.time + 0.9f;                      // a moment of "done", then the next step
            else if (now != Step && Time.time > praise) { Step = now; praise = -1; since = Time.time; demo = idle = 0; }

            if (!phone)
            {
                bool enter = Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter);
                if (enter || Step == Rest && (Time.time - since > 14 || Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(0) && Time.time - since > 1)) Finish();
                return;
            }
            idle = TouchControls.Fingers > 0 ? 0 : idle + dt; if (idle < 0.6f || praise > 0) { demo = 0; return; }
            float before = Swipe(demo); demo += dt;
            if (Step == Walk) { float t = Mathf.Repeat(demo, 2.8f); hand = Mathf.Clamp01(t / 0.3f) * Mathf.Clamp01((2.6f - t) / 0.3f); DemoStick = new Vector2(0, -0.95f * Mathf.SmoothStep(0, 1, (t - 0.5f) / 0.6f) * (t < 2.4f ? 1 : 0)); }
            else if (Step == Look) { hand = Mathf.Clamp01(demo / 0.3f); DemoTurn = (Swipe(demo) - before) * 0.32f; }
            else hand = 1;
        }
        static float Swipe(float t) => 70 * Mathf.Sin(t * 2 * Mathf.PI / 3.4f);      // how far the hand is to the right, in 1/400 of the screen height
        bool Orbiting => !HouseMenu.Open && !HouseSwitch.Busy && director && !HouseHome.Open && director.views[director.Current].go.GetComponent<OrbitCamera>();

        // a finger went down; true = the guide used it
        public static bool Tap(Vector2 p)
        {
            if (!Showing) return false;
            if (Step != Rest) { if (!me.skip.Contains(p)) return false; Finish(); return true; }
            if (me.ok.Contains(p) || Time.time - me.since > 2.5f && !TouchControls.MenuButton.Contains(p)) { Finish(); return true; }
            return !TouchControls.MenuButton.Contains(p);
        }
        public static Vector2 Button => Step == Rest ? me.ok.center : me.skip.center;      // for the automatic tests

        // ----------------------------------------------------------------- drawing
        static Color Clear(Color c, float a) => new Color(c.r, c.g, c.b, a);

        void OnGUI()
        {
            GUI.depth = -5; if (Event.current.type != EventType.Repaint) return;
            if (TouchControls.Active) { if (Showing) Phone(); else if (Orbiting && !turnedHouse) Orbit(); } else if (Showing) Computer();
        }

        // white tile: small picture, two lines of text, a green line that grows while they do it, all green when done
        void Card(Rect r, float s, string text, string icon, float done)
        {
            bool good = done >= 1; HouseMenu.Box(r, good ? HouseMenu.Leaf : HouseMenu.White, 14 * s); Color ink = good ? HouseMenu.White : HouseMenu.Granite; float q = r.height - 26 * s;
            HouseMenu.Icon(new Rect(r.x + 12 * s, r.y + 13 * s, q, q), good ? "tick" : icon, ink); Te.Draw(new Rect(r.x + q + 22 * s, r.y + 6 * s, r.width - q - 34 * s, r.height - 12 * s), text, 18 * s, ink);
            if (!good && done > 0) HouseMenu.Box(new Rect(r.x + 14 * s, r.yMax - 8 * s, (r.width - 28 * s) * done, 4 * s), HouseMenu.Leaf, 2 * s);
        }

        void Hand(Vector2 tip, float size, float alpha) => HouseMenu.Art(new Rect(tip.x - 0.484f * size, tip.y - 0.10f * size, size, size), "hand", alpha);
        void Track(Vector2 c, float u, string a, string b)      // the way the finger goes
        {
            HouseMenu.Box(new Rect(c.x - 134 * u, c.y - 20 * u, 268 * u, 40 * u), Clear(HouseMenu.White, 0.9f), 20 * u);
            HouseMenu.Icon(new Rect(c.x - 130 * u, c.y - 15 * u, 30 * u, 30 * u), a, HouseMenu.Kumkum); HouseMenu.Icon(new Rect(c.x + 100 * u, c.y - 15 * u, 30 * u, 30 * u), b, HouseMenu.Kumkum);
        }

        void Phone()
        {
            float W = Screen.width, H = Screen.height, u = H / 400f; var safe = TouchControls.Safe; float split = safe.x + safe.width * TouchControls.WalkPart; var shade = Clear(HouseMenu.Granite, 0.8f);
            if (Step == Walk)
            {
                HouseMenu.Box(new Rect(split, 0, W - split, H), shade, 0); var zone = new Rect(safe.x + 6 * u, 6 * u, split - safe.x - 12 * u, H - 12 * u); HouseMenu.Ring(zone, HouseMenu.Turmeric, 4 * u, 22 * u);
                Card(new Rect(zone.x + 12 * u, zone.y + 12 * u, zone.width - 24 * u, 78 * u), u, "Guide walk", "walk", walked);
                var c = TouchControls.StickCentre; HouseMenu.Box(new Rect(c.x - 20 * u, c.y - 156 * u, 40 * u, 90 * u), Clear(HouseMenu.White, 0.9f), 20 * u);
                for (int i = 0; i < 3; i++) HouseMenu.Icon(new Rect(c.x - 15 * u, c.y - (100 + i * 25) * u, 30 * u, 30 * u), "up", Clear(HouseMenu.Kumkum, 0.25f + 0.75f * Mathf.Clamp01(1 - Mathf.Abs(Mathf.Repeat(Time.time * 2.2f, 4) - i))));
                if (hand > 0) Hand(c + DemoStick * 52 * u, 104 * u, hand);
                skip = new Rect(safe.xMax - 146 * u, H - 62 * u, 130 * u, 46 * u); Small(skip, u, "Skip");
            }
            else if (Step == Look)
            {
                HouseMenu.Box(new Rect(0, 0, split, H), shade, 0); var zone = new Rect(split + 6 * u, 6 * u, safe.xMax - split - 12 * u, H - 12 * u); HouseMenu.Ring(zone, HouseMenu.Turmeric, 4 * u, 22 * u);
                Card(new Rect(zone.x + 12 * u, zone.y + 12 * u, zone.width - 24 * u, 78 * u), u, "Guide look", "look", looked);
                var c = new Vector2(zone.center.x, H * 0.6f); if (TouchControls.Fingers == 0) { Track(c, u, "left", "right"); if (hand > 0) Hand(c + new Vector2(Swipe(demo) * u, 0), 112 * u, hand); }
                skip = new Rect(safe.x + 16 * u, H - 62 * u, 130 * u, 46 * u); Small(skip, u, "Skip");
            }
            else
            {
                HouseMenu.Box(new Rect(0, 0, W, H), shade, 0); float w = Mathf.Min(256 * u, (safe.width - 40 * u) / 2), x = safe.center.x - w - 4 * u, y = 118 * u; bool open = Mathf.Repeat(Time.time, 2.4f) > 1.2f;
                var a = new Rect(x, y, w, 150 * u); HouseMenu.Box(a, HouseMenu.White, 14 * u); HouseMenu.Icon(new Rect(a.center.x - 34 * u, a.y + 12 * u, 68 * u, 68 * u), open ? "door_open" : "door", HouseMenu.Granite); Hand(new Vector2(a.center.x + 16 * u, a.y + (open ? 46 : 54) * u), 56 * u, 1); Te.Draw(new Rect(a.x + 10 * u, a.yMax - 60 * u, a.width - 20 * u, 54 * u), "Guide door", 17 * u, HouseMenu.Granite);
                var b = new Rect(x + w + 8 * u, y, w, 150 * u); HouseMenu.Box(b, HouseMenu.White, 14 * u); var m = new Rect(b.center.x - 42 * u, b.y + 20 * u, 84 * u, 42 * u); HouseMenu.Box(m, HouseMenu.Granite, 12 * u); Te.Draw(m, "Menu", 16 * u, HouseMenu.White); Te.Draw(new Rect(b.x + 10 * u, b.yMax - 74 * u, b.width - 20 * u, 68 * u), "Guide menu", 17 * u, HouseMenu.Granite);
                ok = new Rect(x, y + 158 * u, 2 * w + 8 * u, 58 * u); HouseMenu.Box(ok, HouseMenu.Turmeric, 6 * u); Te.Draw(ok, "Got it", 21 * u, HouseMenu.Granite);
                var real = TouchControls.MenuButton; float beat = 3 + 3 * Mathf.PingPong(Time.time * 1.6f, 1); HouseMenu.Box(real, HouseMenu.Turmeric, 14 * u); Te.Draw(real, "Menu", 16 * u, HouseMenu.Granite); HouseMenu.Ring(new Rect(real.x - beat * u, real.y - beat * u, real.width + 2 * beat * u, real.height + 2 * beat * u), HouseMenu.White, 2.5f * u, 17 * u);
                Hand(new Vector2(real.center.x + 6 * u, real.center.y + (10 + beat) * u), 74 * u, 1);
            }
        }
        void Small(Rect r, float u, string text) { HouseMenu.Box(r, HouseMenu.White, 14 * u); Te.Draw(new Rect(r.x + 8 * u, r.y, r.width - 16 * u, r.height), text, 16 * u, HouseMenu.Granite); }

        // the house seen from outside: one finger turns it, two make it bigger
        void Orbit()
        {
            float u = Screen.height / 400f; var safe = TouchControls.Safe; Card(new Rect(safe.x + 16 * u, safe.y + 64 * u, 330 * u, 78 * u), u, "Guide turn", "look", 0);
            if (TouchControls.Fingers == 0) { var c = new Vector2(safe.center.x, Screen.height * 0.6f); Track(c, u, "left", "right"); Hand(c + new Vector2(Swipe(orbitTime) * u, 0), 112 * u, 1); }
        }

        void Computer()
        {
            float k = Mathf.Clamp(Mathf.Min(Screen.height / 800f, Screen.width / 1100f), 0.6f, 1.7f), w = 400 * k, h = 150 * k, g = 12 * k, y = Screen.height - h - 24 * k, x = Screen.width / 2f - w - g / 2, wave = Mathf.Sin(Time.time * 2 * Mathf.PI / 2.6f);
            if (key == null) key = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold }; key.fontSize = Mathf.RoundToInt(16 * k);
            if (Step == Rest)
            {
                float hh = 62 * k; y = Screen.height - hh - 24 * k; var a = new Rect(x - 60 * k, y, 330 * k, hh); var b = new Rect(a.xMax + g, y, 400 * k, hh); var c = new Rect(b.xMax + g, y, 190 * k, hh);
                HouseMenu.Key(a, "E", "Guide door key", 17 * k, HouseMenu.White, HouseMenu.Granite, key); HouseMenu.Key(b, "M", "Guide menu key", 17 * k, HouseMenu.White, HouseMenu.Granite, key); HouseMenu.Key(c, "Enter", "Got it", 17 * k, HouseMenu.Turmeric, HouseMenu.Granite, key); return;
            }
            // left tile: the four arrow keys, the upper one is being pressed
            var l = new Rect(x, y, w, h); bool good = walked >= 1; HouseMenu.Box(l, good ? HouseMenu.Leaf : HouseMenu.White, 16 * k); Color ink = good ? HouseMenu.White : HouseMenu.Granite; float q = 42 * k, down = !good && wave > 0 ? 3 * k : 0;
            var mid = new Vector2(l.x + 88 * k, l.center.y); if (good) HouseMenu.Icon(new Rect(mid.x - 34 * k, mid.y - 34 * k, 68 * k, 68 * k), "tick", ink);
            else foreach (var (name, dx, dy) in new[] { ("up", 0f, -1f), ("left", -1f, 0f), ("down", 0f, 0f), ("right", 1f, 0f) })
            {
                bool up = name == "up"; var r = new Rect(mid.x - q / 2 + dx * (q + 5 * k), mid.y + 3 * k + dy * (q + 5 * k) + (up ? down : 0), q, q); HouseMenu.Box(r, up ? HouseMenu.Turmeric : HouseMenu.Lime, 9 * k); HouseMenu.Icon(new Rect(r.x + 9 * k, r.y + 9 * k, q - 18 * k, q - 18 * k), name, HouseMenu.Granite);
            }
            Te.Draw(new Rect(l.x + 172 * k, l.y + 8 * k, l.width - 186 * k, l.height - 16 * k), "Guide keys", 19 * k, ink); if (!good && walked > 0) HouseMenu.Box(new Rect(l.x + 16 * k, l.yMax - 10 * k, (l.width - 32 * k) * walked, 5 * k), HouseMenu.Leaf, 2.5f * k);
            // right tile: a mouse that moves from side to side; when the browser does not hold the mouse, its button must be pressed
            var o = new Rect(l.xMax + g, y, w, h); good = looked >= 1; bool held = FirstPersonController.MouseHeld; HouseMenu.Box(o, good ? HouseMenu.Leaf : HouseMenu.White, 16 * k); ink = good ? HouseMenu.White : HouseMenu.Granite; mid = new Vector2(o.x + 88 * k, o.center.y);
            if (good) HouseMenu.Icon(new Rect(mid.x - 34 * k, mid.y - 34 * k, 68 * k, 68 * k), "tick", ink);
            else
            {
                HouseMenu.Icon(new Rect(mid.x - 80 * k, mid.y - 14 * k, 28 * k, 28 * k), "left", HouseMenu.Kumkum); HouseMenu.Icon(new Rect(mid.x + 52 * k, mid.y - 14 * k, 28 * k, 28 * k), "right", HouseMenu.Kumkum);
                var b = new Rect(mid.x - 26 * k + wave * 22 * k, mid.y - 41 * k, 52 * k, 82 * k); HouseMenu.Box(b, HouseMenu.Lime, 26 * k); if (!held) HouseMenu.Box(new Rect(b.x + 6 * k, b.y + 8 * k, 18 * k, 28 * k), HouseMenu.Turmeric, 9 * k);
                HouseMenu.Ring(b, HouseMenu.Granite, 3.5f * k, 26 * k); HouseMenu.Box(new Rect(b.center.x - 2 * k, b.y + 4 * k, 4 * k, 32 * k), HouseMenu.Granite, 2 * k);
            }
            Te.Draw(new Rect(o.x + 172 * k, o.y + 8 * k, o.width - 186 * k, o.height - 16 * k), held ? "Guide mouse" : "Guide drag", 19 * k, ink); if (!good && looked > 0) HouseMenu.Box(new Rect(o.x + 16 * k, o.yMax - 10 * k, (o.width - 32 * k) * looked, 5 * k), HouseMenu.Leaf, 2.5f * k);
            skip = new Rect(o.xMax - 150 * k, y - 50 * k, 150 * k, 42 * k); HouseMenu.Key(skip, "Enter", "Skip", 15 * k, HouseMenu.Glass, HouseMenu.White, key);
        }
    }
}
