// The first screen: the house from outside, and along the bottom a row of house designs to choose from. The row can be pushed sideways when there are more than fit.
// In the web app the page itself shows this screen (Assets/WebGLTemplates/Indiramma/index.html); there the house only waits behind it.
// A new design: add its scene to the build, a line to  houses  below and one to the list  houses  in index.html, then menu Indiramma > Write the 2D plans.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace IndirammaHouse
{
    [DefaultExecutionOrder(-59)]
    public class HouseHome : MonoBehaviour
    {
        public struct House { public string scene, letter, name, line, a, b, photo, size; }      // letter: which photos and which 2D plan
        public static readonly House[] houses =
        {
            new House { scene = "IndirammaHouse_E", letter = "E", name = "House 1", line = "House 1 line", a = "House 1 a", b = "House 1 b", photo = "E_Bathroom", size = "Two bedrooms" },      // Design-1
            new House { scene = "IndirammaHouse_F", letter = "F", name = "House 2", line = "House 2 line", a = "House 2 a", b = "House 2 b", photo = "F_Puja", size = "Two bedrooms" },          // Design-2
            new House { scene = "IndirammaHouse_G", letter = "G", name = "House 3", line = "House 3 line", a = "House 3 a", b = "House 3 b", photo = "G_Dining", size = "Two bedrooms 600" },      // Design-3
        };
        public static House Here { get { string s = SceneManager.GetActiveScene().name; foreach (var h in houses) if (h.scene == s) return h; return houses[0]; } }

        public static bool Open { get; private set; }
        static HouseHome me; static int chosen; static float scroll; static bool reveal;      // reveal: push the row until the chosen design is on the screen
        readonly HouseButtons buttons = new HouseButtons(); readonly List<(Rect r, int house)> cards = new List<(Rect, int)>(); readonly List<int> shown = new List<int>();
        CameraDirector director; int finger = -1; Vector2 start, last; bool pushed; float u, widest; Rect row;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void First() { Open = true; chosen = -1; scroll = 0; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        internal static void Create() { if (FindAnyObjectByType<CameraDirector>()) new GameObject("House home").AddComponent<HouseHome>(); else Open = false; }

        void Awake()
        {
            me = this; director = FindAnyObjectByType<CameraDirector>(); if (chosen < 0) chosen = System.Array.FindIndex(houses, h => h.scene == Here.scene);
            for (int i = 0; i < houses.Length; i++) if (houses[i].scene == Here.scene || Application.CanStreamedLevelBeLoaded(houses[i].scene)) shown.Add(i);
            reveal = true; HousePage.Rest(Open);
        }

        // ----------------------------------------------------------------- in and out
        public static void Show()
        {
            if (!me || Open || HouseSwitch.Busy) return;
            HouseMenu.Close(); Open = true; chosen = System.Array.FindIndex(houses, h => h.scene == Here.scene); reveal = true; me.finger = -1; me.director.Select(me.director.Find("Front")); HousePage.Home(); HousePage.Rest(true);
        }

        public static void Enter(string scene, string place)
        {
            if (!me || !Open || HouseSwitch.Busy) return;
            Open = false; HousePage.Rest(false); if (scene == Here.scene) HouseMenu.GoTo(place); else HouseSwitch.Go(scene, place);
        }

        // ----------------------------------------------------------------- fingers, mouse, keys
        void Update()
        {
            if (!Open || TouchControls.Active || HousePage.Covers) return;      // on a phone TouchControls passes the fingers on
            Touch(HouseButtons.Mouse()); if (!Open) return;
            if (Input.mouseScrollDelta.y != 0) Push(Input.mouseScrollDelta.y * 60);
            int at = shown.IndexOf(chosen); if (Input.GetKeyDown(KeyCode.RightArrow)) { chosen = shown[Mathf.Min(at + 1, shown.Count - 1)]; reveal = true; } if (Input.GetKeyDown(KeyCode.LeftArrow)) { chosen = shown[Mathf.Max(at - 1, 0)]; reveal = true; }
            if (Input.GetKeyDown(KeyCode.L)) Te.SetEnglish(!Te.English); if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) Enter(houses[chosen].scene, "Gate");
        }

        public static void Touch(List<TouchControls.Finger> fingers)
        {
            if (!me || HousePage.Covers) return; me.Layout();
            foreach (var f in fingers)
            {
                if (f.phase == TouchPhase.Began && me.finger < 0) { if (me.buttons.Tap(f.pos)) return; me.finger = f.id; me.start = me.last = f.pos; me.pushed = false; }
                if (f.id != me.finger) continue;
                if ((f.pos - me.start).magnitude > 10 * me.u) me.pushed = true; if (me.pushed && me.row.Contains(me.start)) me.Push(f.pos.x - me.last.x); me.last = f.pos;
                if (f.phase != TouchPhase.Ended && f.phase != TouchPhase.Canceled) continue;
                me.finger = -1; if (!me.pushed && me.row.Contains(f.pos)) foreach (var (r, house) in me.cards) if (r.Contains(f.pos)) { if (chosen == house) Enter(houses[house].scene, "Gate"); else { chosen = house; reveal = true; } return; }
            }
            if (fingers.Count == 0) me.finger = -1;
        }
        void Push(float d) => scroll = Mathf.Clamp(scroll + d, Mathf.Min(0, row.width - widest), 0);

        public static Vector2 Where(string text) { me.Layout(); foreach (var (r, house) in me.cards) if (houses[house].name == text) return r.center; return me.buttons.Where(text); }      // for the automatic tests

        // ----------------------------------------------------------------- layout and drawing
        void Layout()
        {
            u = HouseButtons.Unit; var safe = TouchControls.Safe; float H = Screen.height, high = 112 * u, m = 16 * u; buttons.Clear(); cards.Clear();
            row = new Rect(safe.x + 142 * u, H - high, safe.xMax - safe.x - 142 * u, high); float w = Mathf.Clamp((row.width - 6 * u) / shown.Count - 10 * u, 205 * u, 262 * u); widest = shown.Count * (w + 10 * u) + 6 * u;
            if (reveal) { float a = shown.IndexOf(chosen) * (w + 10 * u), b = a + w + 6 * u; reveal = false; if (a + scroll < 0) scroll = -a; else if (b + scroll > row.width) scroll = row.width - b; }
            scroll = Mathf.Clamp(scroll, Mathf.Min(0, row.width - widest), 0); float x = row.x + scroll;
            foreach (int i in shown) { cards.Add((new Rect(x, row.y + 11 * u, w, high - 22 * u), i)); x += w + 10 * u; }
            buttons.Add(new Rect(safe.xMax - m - 96 * u, safe.y + 14 * u, 96 * u, 48 * u), "Other language", null, HouseMenu.White, HouseMenu.Granite, () => Te.SetEnglish(!Te.English));
            float y = row.y - 70 * u; string scene = houses[chosen].scene;
            buttons.Add(new Rect(safe.x + m, y, 190 * u, 56 * u), "Come in", null, HouseMenu.Turmeric, HouseMenu.Granite, () => Enter(scene, "Gate")); buttons.Add(new Rect(safe.x + m + 198 * u, y, 140 * u, 56 * u), "Floor plan", null, HouseMenu.White, HouseMenu.Granite, () => Enter(scene, "Floor plan"));
        }

        void OnGUI()
        {
            GUI.depth = -12; if (!Open || HousePage.Covers || HouseSwitch.Busy || Event.current.type != EventType.Repaint) return;
            Layout(); var safe = TouchControls.Safe; float left = safe.x + 16 * u, H = Screen.height; var h = houses[chosen]; Color ink = HouseMenu.Granite;
            var name = new Rect(left, safe.y + 14 * u, Te.Width("Title", 19 * u) + 30 * u, 48 * u); HouseMenu.Box(name, HouseMenu.White, 14 * u); Te.Draw(name, "Title", 19 * u, ink);
            // what is special about the chosen house
            float top = row.y - 70 * u - 92 * u; var tile = new Rect(left, top, 338 * u, 84 * u); HouseMenu.Box(tile, HouseMenu.White, 14 * u);
            Te.Draw(new Rect(tile.x + 14 * u, tile.y + 5 * u, tile.width - 28 * u, 32 * u), h.name, 22 * u, ink, TextAnchor.MiddleLeft); Te.Draw(new Rect(tile.x + 14 * u, tile.y + 34 * u, tile.width - 28 * u, 24 * u), h.line, 14 * u, ink, TextAnchor.MiddleLeft); Te.Draw(new Rect(tile.x + 14 * u, tile.y + 56 * u, tile.width - 28 * u, 24 * u), h.size, 14 * u, ink, TextAnchor.MiddleLeft);
            // the row of houses
            HouseMenu.Box(new Rect(0, row.y, Screen.width, H - row.y), HouseMenu.Lime, 0); GUI.BeginClip(new Rect(row.x - 6 * u, row.y, Screen.width - row.x + 6 * u, row.height)); var move = new Vector2(row.x - 6 * u, row.y);
            foreach (var (r0, house) in cards)
            {
                var r = new Rect(r0.position - move, r0.size); var c = houses[house]; HouseMenu.Box(r, HouseMenu.White, 16 * u); HouseMenu.Photo(new Rect(r.x + 6 * u, r.y + 6 * u, r.height - 12 * u, r.height - 12 * u), c.photo, 11 * u);
                float x = r.x + r.height + 4 * u, w = r.xMax - x - 10 * u; Te.Draw(new Rect(x, r.y + 12 * u, w, 28 * u), c.name, 18 * u, ink, TextAnchor.MiddleLeft); Te.Draw(new Rect(x, r.y + 38 * u, w, 20 * u), c.a, 13 * u, ink, TextAnchor.MiddleLeft); if (c.b != null) Te.Draw(new Rect(x, r.y + 56 * u, w, 20 * u), c.b, 13 * u, ink, TextAnchor.MiddleLeft);
                if (house == chosen) HouseMenu.Ring(r, HouseMenu.Kumkum, 3.5f * u, 16 * u);
            }
            GUI.EndClip(); HouseMenu.Box(new Rect(0, row.y, row.x - 6 * u, row.height), HouseMenu.Lime, 0); Te.Draw(new Rect(left, row.center.y - 24 * u, row.x - left - 10 * u, 24 * u), "Choose", 17 * u, ink, TextAnchor.MiddleLeft); Te.Draw(new Rect(left, row.center.y, row.x - left - 10 * u, 24 * u), "a house", 17 * u, ink, TextAnchor.MiddleLeft);
            buttons.Draw(u);
        }
    }
}
