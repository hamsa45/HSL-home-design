// The bento menu of the house you are in, the same on a phone and a computer. Photo tiles take you to a room or an outside view, plain tiles do something in the house.
// Other houses are not in here: they are chosen on the home screen (HouseHome).
// Phone: the Menu button. Computer: M opens and closes it, L changes the language; there it also lists all fixed cameras (keys 1-9).
using System.Collections.Generic;
using UnityEngine;

namespace IndirammaHouse
{
    [DefaultExecutionOrder(-60)]
    public class HouseMenu : MonoBehaviour
    {
        // colours of a village home: blue limewash, turmeric doorstep with kumkum dots, granite (same as the web start page)
        public static readonly Color Lime = new Color32(0xCF, 0xE0, 0xEA, 255), White = new Color32(0xFB, 0xFC, 0xFB, 255), Granite = new Color32(0x22, 0x28, 0x2D, 255), Turmeric = new Color32(0xF2, 0xB2, 0x1B, 255),
            Kumkum = new Color32(0xA6, 0x1F, 0x2B, 255), Leaf = new Color32(0x2F, 0x6B, 0x3C, 255), Glass = new Color(0.10f, 0.125f, 0.145f, 0.84f);

        static HouseMenu me; bool open;
        public static bool Open => me && me.open;

        struct Tile { public Rect r; public string text, icon; public Texture2D photo; public Color fill, ink; public int number; public bool dots, plan, letters; public System.Action act; }
        readonly List<Tile> tiles = new List<Tile>(); Rect panel, area; float g, s;      // g = gap between tiles, s = one text unit
        CameraDirector director; FirstPersonController fpc; Transform places; Door[] doors; Spin[] fans; GUIStyle digit;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        internal static void Create() { if (FindAnyObjectByType<CameraDirector>()) new GameObject("House menu").AddComponent<HouseMenu>(); }

        void Awake()
        {
            me = this; director = FindAnyObjectByType<CameraDirector>(); fpc = FindAnyObjectByType<FirstPersonController>(FindObjectsInactive.Include);
            doors = FindObjectsByType<Door>(FindObjectsInactive.Include); fans = FindObjectsByType<Spin>(FindObjectsInactive.Include); var p = GameObject.Find("Places"); places = p ? p.transform : null;
        }

        // ----------------------------------------------------------------- what the tiles do
        bool Walking => director.views[director.Current].go.GetComponent<FirstPersonController>();
        bool DoorsOpen() { foreach (var d in doors) if (!d.isOpen) return false; return true; }
        bool FansOn() { foreach (var f in fans) if (f.on) return true; return false; }

        public static void Toggle() { if (!me) return; if (me.open) me.Shut(); else { me.open = true; if (!TouchControls.Active) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; } } }
        public static void Close() { if (Open) me.Shut(); }
        void Shut() { open = false; if (!TouchControls.Active && Walking) { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; } }

        int View(string start) => director.Find(start);

        // a room by its name, or "Floor plan"; also asked for by the web start page
        public static void GoTo(string place)
        {
            if (!me) return;
            if (place == "Floor plan") { HousePlan.Show(HousePlan.Drawing); me.Shut(); return; }
            var p = me.places ? me.places.Find(place) : null; if (!p || !me.fpc) return;
            if (!me.Walking) me.director.Select(me.View("Walk"));
            me.fpc.Teleport(p.position, p.eulerAngles.y); me.Shut(); TouchControls.Say(place);
        }

        public static void Tap(Vector2 p)      // pixels from the top left
        {
            if (!Open) return;
            me.Layout(); foreach (var t in me.tiles) if (t.r.Contains(p)) { t.act?.Invoke(); return; }
            if (!me.panel.Contains(p)) me.Shut();
        }

        public static Vector2 Where(string text) { me.Layout(); foreach (var t in me.tiles) if (t.text == text) return t.r.center; return -Vector2.one; }      // for the automatic tests

        void Update()
        {
            if (TouchControls.Active || HouseSwitch.Busy || HouseHome.Open) return;       // on a phone TouchControls passes the taps on
            if (Input.GetKeyDown(KeyCode.L)) Te.SetEnglish(!Te.English);
            if (Input.GetKeyDown(KeyCode.M)) Toggle();
            else if (open && Input.GetKeyDown(KeyCode.Escape)) open = false;
            else if (open && Input.GetMouseButtonDown(0)) Tap(Mouse);
        }
        internal static Vector2 Mouse => new Vector2(Input.mousePosition.x, Screen.height - Input.mousePosition.y);

        // ----------------------------------------------------------------- layout: 7 x 4 squares, rooms on the left, switches on the right
        Rect Cell(int c, int r, int w, int h, float cw, float ch) => new Rect(area.x + c * (cw + g), area.y + r * (ch + g), w * cw + (w - 1) * g, h * ch + (h - 1) * g);

        void Layout()
        {
            tiles.Clear(); float W = Screen.width, H = Screen.height; bool phone = TouchControls.Active; int extra = phone ? 0 : 2;       // extra rows: fixed cameras
            if (phone)
            {
                var sa = Screen.safeArea; float u = H / 400f, m = 12 * u; panel = new Rect(0, 0, W, H); g = 8 * u; s = Mathf.Min(u, sa.width / 760f);
                area = new Rect(sa.x + m, H - sa.yMax + m, sa.width - 2 * m, sa.height - 2 * m);
            }
            else
            {
                float k = Mathf.Max(0.55f, Mathf.Min((W - 24) / 1180f, (H - 24) / 700f, 1.6f)); panel = new Rect((W - 1180 * k) / 2, (H - 700 * k) / 2, 1180 * k, 700 * k); g = 10 * k; s = 1.12f * k;
                area = new Rect(panel.x + 16 * k, panel.y + 16 * k, panel.width - 32 * k, panel.height - 32 * k);
            }
            float cw = (area.width - 6 * g) / 7, low = 38 * s, ch = (area.height - 3 * g - extra * (low + g)) / 4;
            string house = HouseHome.Here.letter + "_";
            void Photo(int c, int r, int w, int h, string text, string file, System.Action act) => tiles.Add(new Tile { r = Cell(c, r, w, h, cw, ch), text = text, photo = Picture(house + file) ?? Picture(file), fill = White, ink = Granite, act = act });
            void Room(int c, int r, int w, int h, string file, params string[] names) { foreach (var n in names) if (places && places.Find(n)) { Photo(c, r, w, h, n, file, () => GoTo(n)); return; } }
            void Outside(int c, int r, int w, int h, string file, string text, string view) => Photo(c, r, w, h, text, file, () => { director.Select(View(view)); Shut(); });
            void Plain(int c, int r, int w, string text, string icon, Color fill, Color ink, System.Action act, bool dots = false) => tiles.Add(new Tile { r = Cell(c, r, w, 1, cw, ch), text = text, icon = icon, fill = fill, ink = ink, act = act, dots = dots });

            Room(0, 0, 2, 2, "Hall", "Hall"); Room(2, 0, 2, 1, "Kitchen", "Kitchen"); Room(2, 1, 1, 1, "Puja", "Puja", "Puja room"); Room(3, 1, 1, 1, "Bathroom", "Bathroom", "Toilet");
            Room(4, 0, 1, 2, "Master", "Master bedroom"); Room(4, 2, 1, 2, "Mother", "Mother's room"); Room(0, 2, 1, 1, "Gate", "Gate"); Room(0, 3, 1, 1, "Roof", "Roof");
            tiles.Add(new Tile { r = Cell(1, 2, 1, 2, cw, ch), text = "2D plan", plan = true, ink = Granite, act = () => { HousePlan.Show(HousePlan.Drawing); Shut(); } }); Photo(2, 2, 1, 2, "Top view", "Plan", () => { HousePlan.Show(HousePlan.Top); Shut(); }); Outside(3, 2, 1, 1, "Around", "Around the house", "Orbit"); Outside(3, 3, 1, 1, "Front", "Front view", "Front");

            bool allOpen = DoorsOpen(), turning = FansOn(), roof = director.RoofVisible;
            tiles.Add(new Tile { r = Cell(5, 0, 1, 1, cw, ch), text = "Other language", letters = true, act = () => Te.SetEnglish(!Te.English) }); Plain(6, 0, 1, "Close", "close", Kumkum, White, Shut);
            Plain(5, 1, 2, HouseSwitch.Here, null, Turmeric, Granite, null, true);      // which house this is
            Plain(5, 2, 1, allOpen ? "Close all doors" : "Open all doors", allOpen ? "door_open" : "door", allOpen ? Leaf : White, allOpen ? White : Granite, () => { foreach (var d in doors) d.isOpen = !allOpen; });
            Plain(6, 2, 1, turning ? "Fans off" : "Fans on", "fan", turning ? Leaf : White, turning ? White : Granite, () => { foreach (var f in fans) f.on = !turning; });
            Plain(6, 3, 1, "How to move", "walk", White, Granite, () => { if (!Walking) director.Select(View("Walk")); Shut(); HouseGuide.Begin(); });
            Plain(5, 3, 1, roof ? "Lift roof" : "Put roof back", roof ? "roof_off" : "roof_on", roof ? White : Leaf, roof ? Granite : White, director.ToggleRoof);

            for (int i = 0; i < director.views.Count && !phone; i++)
            {
                int view = i; bool here = i == director.Current; var r = new Rect(area.x + i % 7 * (cw + g), area.y + 4 * (ch + g) + i / 7 * (low + g), cw, low);
                tiles.Add(new Tile { r = r, text = director.views[i].name, number = i < 9 ? i + 1 : -1, fill = here ? Granite : White, ink = here ? White : Granite, act = () => { director.Select(view); Shut(); } });
            }
        }

        // ----------------------------------------------------------------- the three buttons at the top of the screen, the same everywhere in a house
        public static Rect MenuButton(float u, Rect safe) => new Rect(safe.xMax - 100 * u, safe.y + 14 * u, 84 * u, 42 * u);
        public static Rect LanguageButton(float u, Rect safe) => new Rect(safe.xMax - 192 * u, safe.y + 14 * u, 84 * u, 42 * u);
        public static Rect HousesButton(float u, Rect safe) => new Rect(safe.x + 16 * u, safe.y + 14 * u, 132 * u, 42 * u);

        // language switch: the first letter of each alphabet, the one in use is filled
        public static void Letters(Rect r, float u)
        {
            Box(r, White, 14 * u); float h = Mathf.Min(r.height - 8 * u, 46 * u), w = r.width / 2 - 5 * u; var a = new Rect(r.x + 4 * u, r.center.y - h / 2, w, h); var b = new Rect(r.center.x + u, a.y, w, h); Box(Te.English ? a : b, Granite, 11 * u);
            Te.Draw(a, "A letter", 20 * u, Te.English ? White : Granite); Te.Draw(b, "Te letter", 22 * u, Te.English ? Granite : White);
        }

        // ----------------------------------------------------------------- drawing
        static readonly Dictionary<string, Texture2D> pictures = new Dictionary<string, Texture2D>();
        static Texture2D Picture(string file) { if (!pictures.TryGetValue(file, out var t)) pictures[file] = t = Resources.Load<Texture2D>("Menu/" + file); return t ? t : null; }

        // Unity draws menus without converting colours when the project uses linear light: without this, red turns pink and granite turns grey
        public static Color True(Color c) => QualitySettings.activeColorSpace == ColorSpace.Linear ? c.linear : c;
        public static void Box(Rect r, Color fill, float radius) => GUI.DrawTexture(r, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, True(fill), 0, radius);
        public static void Ring(Rect r, Color line, float width, float radius) => GUI.DrawTexture(r, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, True(line), width, radius);

        static Material photoLook;
        public static void Icon(Rect r, string name, Color c) { var t = Picture("icon_" + name); if (t) GUI.DrawTexture(r, t, ScaleMode.ScaleToFit, true, 0, True(c), 0, 0); }
        public static void Art(Rect r, string name, float alpha) { var t = Picture("icon_" + name); if (t) Photo(r, t, 0.5f, alpha); }      // a picture with its own colours
        public static void Photo(Rect r, string file, float radius) { var t = Picture(file); if (t) Photo(r, t, radius); }
        static void Photo(Rect r, Texture2D t, float radius, float alpha = 1)      // fills the tile, cut to its shape, round corners
        {
            if (!photoLook) photoLook = new Material(Resources.Load<Shader>("Menu/Photo"));
            float tile = r.width / r.height, own = (float)t.width / t.height, w = Mathf.Min(1, tile / own), h = Mathf.Min(1, own / tile); var part = new Rect((1 - w) / 2, (1 - h) / 2, w, h);
            photoLook.SetVector("_Part", new Vector4(part.x, part.y, part.width, part.height)); photoLook.SetVector("_Size", new Vector4(r.width, r.height, radius, 0)); photoLook.SetVector("_Tint", new Vector4(1, 1, 1, alpha));
            Graphics.DrawTexture(r, t, part, 0, 0, 0, 0, photoLook);
        }

        // a small tile with a key and what it does
        public static float KeyWidth(string key, string text, float size, float height, GUIStyle style) => Mathf.Max(height - 12, style.CalcSize(new GUIContent(key)).x + 14) + 24 + Te.Width(text, size);
        public static void Key(Rect r, string key, string text, float size, Color fill, Color ink, GUIStyle style)
        {
            Box(r, fill, 12); float h = r.height - 12, w = Mathf.Max(h, style.CalcSize(new GUIContent(key)).x + 14); var cap = new Rect(r.x + 6, r.y + 6, w, h); Box(cap, ink, 8);
            var old = style.normal.textColor; style.normal.textColor = True(new Color(fill.r, fill.g, fill.b, 1)); GUI.Label(cap, key, style); style.normal.textColor = old;
            Te.Draw(new Rect(cap.xMax + 6, r.y, r.xMax - cap.xMax - 12, r.height), text, size, ink, TextAnchor.MiddleLeft);
        }

        void OnGUI()
        {
            GUI.depth = -10; if (!open || Event.current.type != EventType.Repaint) return;
            Layout(); bool phone = TouchControls.Active; float radius = 14 * s; Box(panel, Lime, phone ? 0 : 26 * s); var mouse = Mouse;
            if (digit == null) digit = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter }; digit.fontSize = Mathf.RoundToInt(14 * s);
            foreach (var t in tiles)
            {
                var r = t.r; float pad = 10 * s;
                if (t.letters) Letters(r, s * 1.15f);
                else if (t.photo || t.plan)
                {
                    float round = r.width > 2 * r.height || r.height > area.height * 0.4f ? 20 * s : radius; if (t.plan) { Box(r, White, round); HousePlan.Small(new Rect(r.x + pad, r.y + pad, r.width - 2 * pad, r.height - 2 * pad - 30 * s)); } else Photo(r, t.photo, round);
                    float size = 14 * s, h = 25 * s, w = Mathf.Min(Te.Width(t.text, size) + 14 * s, r.width - 12 * s); var chip = new Rect(r.x + 6 * s, r.yMax - h - 6 * s, w, h);
                    Box(chip, White, 9 * s); Te.Draw(new Rect(chip.x + 5 * s, chip.y, chip.width - 10 * s, h), t.text, size, Granite);
                }
                else if (t.number != 0)
                {
                    Box(r, t.fill, 10 * s); float w = 0; if (t.number > 0) { w = 22 * s; digit.normal.textColor = True(t.ink); GUI.Label(new Rect(r.x + 4 * s, r.y, w, r.height), t.number.ToString(), digit); }
                    Te.Draw(new Rect(r.x + w + 6 * s, r.y, r.width - w - 12 * s, r.height), t.text, 13 * s, t.ink, TextAnchor.MiddleLeft);
                }
                else
                {
                    Box(r, t.fill, t.dots ? 6 * s : radius); var icon = t.icon != null ? Picture("icon_" + t.icon) : null; float q = 24 * s;
                    if (icon) Icon(new Rect(r.x + pad, r.y + pad, q, q), t.icon, t.ink);
                    if (t.dots) { const int n = 10; float d = 8 * s; for (int i = 0; i < n; i++) Box(new Rect(r.x + (i + 0.5f) * r.width / n - d / 2, r.yMax - 14 * s - d / 2, d, d), Kumkum, d / 2); }
                    var text = icon ? new Rect(r.x + pad, r.y + pad + q, r.width - 2 * pad, r.height - q - 1.4f * pad) : t.dots ? new Rect(r.x + pad, r.y, r.width - 2 * pad, r.height - 18 * s) : new Rect(r.x + pad, r.y, r.width - 2 * pad, r.height);
                    if (t.dots) { Te.Draw(new Rect(text.x, r.y + 5 * s, text.width, 30 * s), t.text, 19 * s, t.ink, TextAnchor.MiddleLeft); Te.Draw(new Rect(text.x, r.y + 34 * s, text.width, 24 * s), "Two bedrooms", 13 * s, t.ink, TextAnchor.MiddleLeft); }
                    else Te.Draw(text, t.text, 15 * s, t.ink, icon ? TextAnchor.MiddleLeft : TextAnchor.MiddleCenter);
                }
                if (!phone && t.act != null && r.Contains(mouse)) Ring(r, Granite, 3, t.photo || t.plan || t.letters ? 14 * s : t.dots ? 6 * s : 10 * s);
            }
        }
    }
}
