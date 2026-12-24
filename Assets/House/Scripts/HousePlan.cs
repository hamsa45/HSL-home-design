// The floor plan of the house you are in: a 2D drawing, the real house from above without its roof, or a small model you can turn.
// Finger: push the plan, two fingers make it bigger, tap a room for its size. Computer: drag, wheel, click. The + and - buttons work everywhere.
// Names and sizes are written on the screen and not on the floor, so they are always large enough to read, however far away the house is.
// The drawing comes from Resources/Plan (written by menu Indiramma > Write the 2D plans).
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

namespace IndirammaHouse
{
    [DefaultExecutionOrder(-58)]
    public class HousePlan : MonoBehaviour
    {
        public const int Drawing = 0, Top = 1, Model = 2;
        const float FT = 0.3048f, FLOOR = 2, MOST = 6;      // metres in a foot, height of the floor above the ground in feet, largest zoom
        struct Shape { public string kind, a, b; public float x1, y1, x2, y2; public float W => x2 - x1; public float H => y2 - y1; public Vector2 Mid => new Vector2((x1 + x2) / 2, (y1 + y2) / 2); }

        static HousePlan me; static int mode; static bool sizes = true, furniture = true;
        CameraDirector director; Camera cam; PostProcessLayer look; int view, mask; readonly List<Renderer> fans = new List<Renderer>();
        readonly List<Shape> plan = new List<Shape>(), rooms = new List<Shape>(); Shape house; Rect whole, stair;
        readonly HouseButtons buttons = new HouseButtons(); readonly Dictionary<int, Vector2> held = new Dictionary<int, Vector2>();
        Vector2 centre, centreTo, start, last; float zoom = 1, zoomTo = 1, yaw = 25, pitch = 58, pinch, startTime, opened, u; bool moved, shown, used; int picked = -1; Rect safe, free; GUIStyle digits; readonly List<Rect> taken = new List<Rect>();      // where labels already are

        public static bool Open => me && me.director.Current == me.view && !HouseMenu.Open && !HouseHome.Open && !HouseSwitch.Busy;
        public static int Mode => mode; public static float Zoom => me.zoomTo; public static string Picked => me.picked < 0 ? null : me.rooms[me.picked].a; public static Vector2 Where(string button) { me.Layout(); return me.buttons.Where(button); } public static Vector2 WhereRoom(string name) { foreach (var r in me.rooms) if (r.a == name) return me.At(r.Mid); return -Vector2.one; }      // for the automatic tests

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        internal static void Create() { if (FindAnyObjectByType<CameraDirector>()) new GameObject("House plan").AddComponent<HousePlan>(); }

        void Awake()
        {
            me = this; director = FindAnyObjectByType<CameraDirector>(); view = director.Find("Plan"); cam = director.views[view].go.GetComponent<Camera>(); look = cam.GetComponent<PostProcessLayer>(); mask = cam.cullingMask; if (HouseSwitch.ToPlan) mode = Drawing;
            foreach (var s in FindObjectsByType<Spin>(FindObjectsInactive.Include)) fans.AddRange(s.GetComponentsInChildren<Renderer>(true));
            Read(HouseHome.Here.letter);
        }

        void Read(string letter)
        {
            var file = Resources.Load<TextAsset>("Plan/plan_" + letter); if (!file) return; float N(string s) => float.Parse(s, CultureInfo.InvariantCulture); float top = 99, right = -99; bool first = true;
            foreach (var line in file.text.Split('\n'))
            {
                var c = line.TrimEnd('\r').Split('\t'); if (c.Length < 7) continue; var s = new Shape { kind = c[0], a = c[1], b = c[2], x1 = N(c[3]), y1 = N(c[4]), x2 = N(c[5]), y2 = N(c[6]) };
                if (s.kind == "room") rooms.Add(s); else plan.Add(s); if (s.kind == "house") house = s; if (s.kind == "house" || s.kind == "out") top = Mathf.Min(top, s.y1);      // with the stairs
                if (s.kind != "out" || s.a != "stair") continue; right = Mathf.Max(right, s.x2); stair = first ? Rect.MinMaxRect(s.x1, s.y1, s.x2, s.y2) : Rect.MinMaxRect(Mathf.Min(stair.xMin, s.x1), Mathf.Min(stair.yMin, s.y1), Mathf.Max(stair.xMax, s.x2), Mathf.Max(stair.yMax, s.y2)); first = false;
            }
            whole = Rect.MinMaxRect(house.x1, top, Mathf.Max(house.x2, right), house.y2); centre = centreTo = whole.center;
        }

        // ----------------------------------------------------------------- from feet on the plan to pixels from the top left, and back
        float Scale => Mathf.Min((free.height - 72 * u) / whole.height, (free.width - 150 * u) / whole.width) * zoom;      // pixels per foot; the edge is kept for the dimension lines
        Vector2 Middle => new Vector2(free.center.x, free.y + 10 * u + (free.height - 72 * u) / 2);
        Vector2 At(Vector2 p)
        {
            if (mode != Model) return Middle + (p - centre) * Scale;
            var s = cam.WorldToScreenPoint(new Vector3(p.x * FT, (FLOOR + 3) * FT, -p.y * FT)); return new Vector2(s.x, Screen.height - s.y);
        }
        Vector2 Back(Vector2 p)
        {
            if (mode != Model) return centre + (p - Middle) / Scale;
            var ray = cam.ScreenPointToRay(new Vector3(p.x, Screen.height - p.y)); float t = (FLOOR * FT - ray.origin.y) / ray.direction.y; var w = ray.origin + ray.direction * t; return new Vector2(w.x, -w.z) / FT;
        }

        void Aim()
        {
            bool drawing = mode == Drawing; cam.cullingMask = drawing ? 0 : mask; cam.clearFlags = drawing ? CameraClearFlags.SolidColor : CameraClearFlags.Skybox; if (look) look.enabled = !drawing; cam.orthographic = mode != Model;
            if (mode == Model)
            {
                cam.fieldOfView = 32; var turn = Quaternion.Euler(pitch, yaw, 0); cam.transform.SetPositionAndRotation(new Vector3(centre.x * FT, (FLOOR + 2) * FT, -centre.y * FT) - turn * Vector3.forward * 20 / zoom, turn); return;
            }
            var c = Back(new Vector2(Screen.width, Screen.height) / 2); cam.orthographicSize = Screen.height / 2f / Scale * FT; cam.transform.SetPositionAndRotation(new Vector3(c.x, 60, -c.y) * FT, Quaternion.Euler(90, 0, 0));
        }

        // ----------------------------------------------------------------- opening, closing, fingers
        public static void Show(int kind) { if (!me) return; mode = kind; me.Fit(); me.zoom = 1; me.centre = me.centreTo; me.director.Select(me.view); }
        void Fit() { zoomTo = 1; centreTo = whole.center; yaw = 25; pitch = 58; }
        void Set(int kind) { mode = kind; opened = Time.time; }

        void Update()
        {
            bool here = director.Current == view && !HouseHome.Open;
            if (here != shown) { shown = here; foreach (var f in fans) if (f) f.enabled = !here; if (here) { opened = Time.time; used = false; picked = -1; held.Clear(); }  }
            if (!here) return;
            Layout(); if (Open && !TouchControls.Active)
            {
                Fingers(HouseButtons.Mouse()); if (!Open) return; float wheel = Input.mouseScrollDelta.y; if (wheel != 0) { ZoomAt(HouseMenu.Mouse, Mathf.Pow(1.12f, Mathf.Clamp(wheel, -3, 3)), true); used = true; }
                if (Input.GetKeyDown(KeyCode.Equals) || Input.GetKeyDown(KeyCode.KeypadPlus)) ZoomAt(Middle, 1.6f, false); if (Input.GetKeyDown(KeyCode.Minus) || Input.GetKeyDown(KeyCode.KeypadMinus)) ZoomAt(Middle, 1 / 1.6f, false);
            }
            float k = 1 - Mathf.Exp(-14 * Time.unscaledDeltaTime); zoom = Mathf.Lerp(zoom, zoomTo, k); centre = Vector2.Lerp(centre, centreTo, k); Aim();
        }

        public static void Touch(List<TouchControls.Finger> fingers) { me.Layout(); me.Fingers(fingers); }

        void Fingers(List<TouchControls.Finger> now)
        {
            foreach (var f in now)
            {
                if (f.phase == TouchPhase.Began) { if (buttons.Tap(f.pos)) { held.Clear(); return; } if (held.Count == 0) { start = last = f.pos; startTime = Time.time; moved = false; pinch = 0; } }
                else if (!held.ContainsKey(f.id)) continue;
                held[f.id] = f.pos;
            }
            if (held.Count >= 2)
            {
                Vector2 a = default, b = default; int i = 0; foreach (var p in held.Values) { if (i == 0) a = p; else if (i == 1) b = p; i++; }
                float spread = Mathf.Max(1, (a - b).magnitude); var mid = (a + b) / 2; if (pinch > 0) { ZoomAt(mid, spread / pinch, true); Push(mid - last); } pinch = spread; last = mid; moved = used = true;
            }
            else if (held.Count == 1) foreach (var p in held.Values)
                {
                    if (pinch > 0) { pinch = 0; last = p; }      // one of the two fingers was lifted
                    if ((p - start).magnitude > 10 * u) moved = true; if (moved && mode == Model) { yaw += (p.x - last.x) / u * 0.35f; pitch = Mathf.Clamp(pitch + (p.y - last.y) / u * 0.3f, 25, 88); } else if (moved) Push(p - last); if (moved || held.Count == 0) last = p;
                }
            foreach (var f in now)
            {
                if (f.phase != TouchPhase.Ended && f.phase != TouchPhase.Canceled || !held.Remove(f.id)) continue;
                if (held.Count > 0 || moved || f.phase == TouchPhase.Canceled || Time.time - startTime > 0.6f) continue;
                var p = Back(f.pos); int hit = rooms.FindIndex(r => p.x > r.x1 && p.x < r.x2 && p.y > r.y1 && p.y < r.y2); picked = hit == picked ? -1 : hit; used = true;
            }
            if (now.Count == 0) held.Clear();
        }

        void Push(Vector2 d)
        {
            if (mode == Model) { float per = 2 * 20 / zoom * Mathf.Tan(16 * Mathf.Deg2Rad) / Screen.height / FT, s = Mathf.Sin(yaw * Mathf.Deg2Rad), c = Mathf.Cos(yaw * Mathf.Deg2Rad); d = new Vector2(d.x * c - d.y * s, d.x * s + d.y * c) * per; } else d /= Scale;
            centre = centreTo = Inside(centre - d);
        }
        Vector2 Inside(Vector2 c) { float part = 1 - 1 / zoomTo; var m = whole.center; return new Vector2(Mathf.Clamp(c.x, m.x - whole.width / 2 * part, m.x + whole.width / 2 * part), Mathf.Clamp(c.y, m.y - whole.height / 2 * part, m.y + whole.height / 2 * part)); }
        void ZoomAt(Vector2 p, float f, bool now)      // the place under the finger stays there
        {
            float z = Mathf.Clamp(zoomTo * f, 1, MOST); f = z / zoomTo; var c = mode == Model ? centreTo : centreTo + (p - Middle) / (Scale / zoom * zoomTo) * (1 - 1 / f); zoomTo = z; centreTo = Inside(c); if (now) { zoom = zoomTo; centre = centreTo; }
        }

        // ----------------------------------------------------------------- buttons: kinds of plan on the left, zoom on the right
        void Layout()
        {
            u = HouseButtons.Unit; safe = TouchControls.Safe; buttons.Clear(); float L = safe.x + 16 * u, R = safe.xMax - 16 * u, B = safe.yMax - 14 * u, T = safe.y + 14 * u, w = 132 * u; Color on = HouseMenu.Turmeric, off = HouseMenu.White, ink = HouseMenu.Granite;
            free = Rect.MinMaxRect(L + w + 6 * u, safe.y, R - 60 * u, safe.yMax);
            buttons.Add(HouseMenu.HousesButton(u, safe), "All houses", "home", HouseMenu.White, ink, HouseHome.Show); buttons.Add(HouseMenu.LanguageButton(u, safe), "Other language", null, off, ink, () => Te.SetEnglish(!Te.English)); buttons.Add(HouseMenu.MenuButton(u, safe), "Menu", null, ink, HouseMenu.White, HouseMenu.Toggle);
            string[] kinds = { "2D plan", "Top view", "3D view" }; for (int i = 0; i < 3; i++) { int k = i; buttons.Add(new Rect(L, T + (58 + i * 50) * u, w, 45 * u), kinds[i], null, mode == i ? on : off, ink, () => Set(k)); }
            buttons.Add(new Rect(L, B - (mode == Drawing ? 95 : 45) * u, w, 45 * u), "Sizes", sizes ? "tick" : "empty", sizes ? HouseMenu.Leaf : off, sizes ? HouseMenu.White : ink, () => sizes = !sizes);
            if (mode == Drawing) buttons.Add(new Rect(L, B - 45 * u, w, 45 * u), "Furniture", furniture ? "tick" : "empty", furniture ? HouseMenu.Leaf : off, furniture ? HouseMenu.White : ink, () => furniture = !furniture);      // not in the real house: its shadows are painted on the floor
            float q = 48 * u, y = T + 58 * u; buttons.Add(new Rect(R - q, y, q, q), null, "plus", off, ink, () => ZoomAt(Middle, 1.6f, false)); buttons.Add(new Rect(R - q, y + q + 5 * u, q, q), null, "minus", off, ink, () => ZoomAt(Middle, 1 / 1.6f, false)); buttons.Add(new Rect(R - q, y + 2 * (q + 5 * u), q, q), null, "whole", off, ink, Fit);
            if (picked >= 0) { string to = rooms[picked].b; if (to != "") buttons.Add(new Rect(R - 152 * u, B - 46 * u, 152 * u, 46 * u), "Walk in here", null, on, ink, () => HouseMenu.GoTo(to)); }
            else buttons.Add(new Rect(R - 152 * u, B - 46 * u, 152 * u, 46 * u), "Walk inside", null, on, ink, () => director.Select(director.Find("Walk")));
        }

        // ----------------------------------------------------------------- drawing
        static string Feet(float ft) { int inches = Mathf.RoundToInt(ft * 12); return inches / 12 + "'" + inches % 12 + "\""; }
        static string Size(Shape r) => Feet(r.W) + " x " + Feet(r.H);
        static Color Clear(Color c, float a) => new Color(c.r, c.g, c.b, a);
        static readonly Color Out = new Color32(0xB9, 0xC9, 0xD3, 255), Edge = new Color32(0x8F, 0xA3, 0xAF, 255), Wet = new Color32(0xD6, 0xE8, 0xF2, 255), Holy = new Color32(0xFC, 0xEB, 0xC2, 255), Thing = new Color32(0xDF, 0xE7, 0xEC, 255), Soft = new Color32(0xCD, 0xD8, 0xDF, 255), Flat = new Color32(0xEE, 0xF2, 0xF4, 255), Dark = new Color32(0x6E, 0x7B, 0x84, 255);

        // the drawing itself: zero = where the corner of the plan (0, 0) lies on the screen, k = pixels per foot. Also used for the small picture in the menu
        void Sheet(Vector2 zero, float k, bool things)
        {
            float thin = Mathf.Max(1, 0.07f * k); Rect On(Shape s) { float a = Mathf.Round(zero.x + s.x1 * k), b = Mathf.Round(zero.y + s.y1 * k); return new Rect(a, b, Mathf.Max(1, Mathf.Round(zero.x + s.x2 * k) - a), Mathf.Max(1, Mathf.Round(zero.y + s.y2 * k) - b)); }
            foreach (var s in plan)
            {
                var r = On(s);
                switch (s.kind)
                {
                    case "out": HouseMenu.Box(r, Out, 0); HouseMenu.Ring(r, Edge, thin, 0); break;
                    case "house": HouseMenu.Box(r, Color.white, 0); break;
                    case "wet": HouseMenu.Box(r, Wet, 0); break;
                    case "puja": HouseMenu.Box(r, Holy, 0); break;
                    case "wall": HouseMenu.Box(r, HouseMenu.Granite, 0); break;
                    case "window": HouseMenu.Box(r, Color.white, 0); HouseMenu.Ring(r, HouseMenu.Granite, Mathf.Max(1, 0.12f * k), 0); break;
                    case "item":
                        if (!things) break; float round = s.a == "round" || s.a == "ring" ? Mathf.Min(r.width, r.height) / 2 : 0.12f * k;
                        if (s.a != "ring") HouseMenu.Box(r, s.a == "pale" || s.a == "round" ? Color.white : s.a == "flat" ? Flat : s.a == "dark" ? Dark : s.a == "gold" ? HouseMenu.Turmeric : s.a == "soft" ? Soft : Thing, round);
                        if (s.a != "flat") HouseMenu.Ring(r, s.a == "ring" ? Color.white : Clear(HouseMenu.Granite, 0.45f), thin, round); break;
                    case "door":      // the open leaf and the way it swings
                        var h = zero + new Vector2(s.x1, s.y1) * k; var d = new Vector2(s.x2 - s.x1, s.y2 - s.y1) * k; bool right = s.a[0] != '-'; var o = right ? new Vector2(-d.y, d.x) : new Vector2(d.y, -d.x); float len = d.magnitude, line = Mathf.Max(1.2f, 0.12f * k); var e = h + d + o;
                        var part = Rect.MinMaxRect(Mathf.Min(h.x, e.x), Mathf.Min(h.y, e.y), Mathf.Max(h.x, e.x), Mathf.Max(h.y, e.y)); GUI.BeginClip(part); HouseMenu.Ring(new Rect(h.x - len - part.x, h.y - len - part.y, 2 * len, 2 * len), HouseMenu.Kumkum, line * 0.8f, len); GUI.EndClip();
                        var tip = h + o; HouseMenu.Box(Rect.MinMaxRect(Mathf.Min(h.x, tip.x) - line / 2, Mathf.Min(h.y, tip.y) - line / 2, Mathf.Max(h.x, tip.x) + line / 2, Mathf.Max(h.y, tip.y) + line / 2), HouseMenu.Kumkum, 0); break;
                }
            }
        }
        // the 2D plan in a tile of the menu
        public static void Small(Rect r) { if (!me || me.plan.Count == 0) return; float k = Mathf.Min(r.width / me.whole.width, r.height / me.whole.height); me.Sheet(r.center - me.whole.center * k, k, true); }

        float Wide(string s, float size) { digits.fontSize = Mathf.RoundToInt(size); return digits.CalcSize(new GUIContent(s)).x; }
        void Number(Vector2 mid, string s, float size, Color ink) { digits.fontSize = Mathf.RoundToInt(size); digits.normal.textColor = HouseMenu.True(ink); GUI.Label(new Rect(mid.x - 200 * u, mid.y - 40 * u, 400 * u, 80 * u), s, digits); }
        void Chip(Vector2 mid, float w, float h, Color fill) => HouseMenu.Box(new Rect(mid.x - w / 2, mid.y - h / 2, w, h), fill, Mathf.Min(6 * u, h / 2));
        void Tag(Vector2 mid, string s, float size, Color ink) { Chip(mid, Wide(s, size) + 8 * u, size * 1.3f, Clear(HouseMenu.White, mode == Drawing ? 0.85f : 0.92f)); Number(mid, s, size, ink); }
        void Word(Vector2 mid, string key, float size, Color fill, Color ink) { float w = Te.Width(key, size) + 12 * u, h = size * 1.55f; Chip(mid, w, h, fill); Te.Draw(new Rect(mid.x - w / 2 + 5 * u, mid.y - h / 2, w - 10 * u, h), key, size, ink); }

        void OnGUI()
        {
            GUI.depth = -8; if (!Open || Event.current.type != EventType.Repaint || u <= 0) return; Layout();
            if (digits == null) digits = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, wordWrap = false };
            float k = mode == Model ? 1e4f : Scale;
            taken.Clear(); bool hint = !used && Time.time - opened < 7; if (mode == Drawing) { HouseMenu.Box(new Rect(0, 0, Screen.width, Screen.height), HouseMenu.Lime, 0); Sheet(Middle - centre * k, k, furniture); }
            if (mode != Model && picked >= 0) { var r = rooms[picked]; var a = At(new Vector2(r.x1, r.y1)); HouseMenu.Ring(new Rect(a.x, a.y, r.W * k, r.H * k), HouseMenu.Turmeric, 4 * u, 3 * u); }
            if (mode != Model && sizes) Lines();
            if (mode != Model) { var door = plan.FindIndex(s => s.a == "Main door"); if (door >= 0) { var p = At(new Vector2(house.x2, plan[door].Mid.y)) + new Vector2(54 * u, 0); float w = Te.Width("Main door", 14 * u); Word(p + new Vector2(20 * u + w / 2, 0), "Main door", 14 * u, HouseMenu.Turmeric, HouseMenu.Granite); HouseMenu.Icon(new Rect(p.x - 8 * u, p.y - 9 * u, 18 * u, 18 * u), "left", mode == Drawing ? HouseMenu.Granite : HouseMenu.White); }
                if (!hint) {      // a stair beside the dimension lines (Design-3): labels go to the right of them
                bool east = stair.xMin > house.x2 - 0.1f; var n = At(new Vector2(whole.xMax - 0.6f, whole.y + 1)) + new Vector2(east ? 14 * u : 0, 0); HouseMenu.Icon(new Rect(n.x - 9 * u, n.y - 16 * u, 18 * u, 18 * u), "up", mode == Drawing ? HouseMenu.Granite : HouseMenu.White); Word(n + new Vector2(0, 12 * u), "North", 13 * u, Clear(HouseMenu.White, 0.85f), HouseMenu.Granite); Word(east ? At(new Vector2(house.x2, stair.yMin + 1.6f)) + new Vector2(32 * u + Te.Width("Stairs", 14 * u) / 2, 0) : At(stair.center), "Stairs", 14 * u, Clear(HouseMenu.White, 0.85f), HouseMenu.Granite); } }
            for (int i = 0; i < rooms.Count; i++) Name(rooms[i], k, i == picked);
            if (mode != Model && sizes && zoom > 1.7f) Openings(k); if (mode == Drawing && furniture) Things(k);
            if (picked >= 0) Card(rooms[picked]);
            if (hint) { float w = 268 * u, x = Mathf.Clamp(free.center.x - w / 2, free.x, free.xMax - w); var r = new Rect(x, safe.y + 14 * u, w, 56 * u); HouseMenu.Box(r, HouseMenu.Granite, 14 * u); Te.Draw(new Rect(r.x + 12 * u, r.y + 3 * u, w - 24 * u, r.height - 6 * u), TouchControls.Active ? "Plan hint" : "Plan hint mouse", 15 * u, HouseMenu.White); }
            buttons.Draw(u);
        }

        // name, size and area in the middle of a room, as much of it as fits; in a narrow room the text is turned
        void Name(Shape r, float k, bool chosen)
        {
            string size = Size(r); float big = (mode == Model ? 14 : 16) * u, wide = Mathf.Max(Te.Width(r.a, big), sizes ? Wide(size, big) : 0) + 6 * u, across = r.W * k + 4 * u, down = r.H * k + 4 * u, fit = Mathf.Min(1, across / wide); var mid = At(r.Mid);
            bool turn = fit < 0.72f && r.H > 1.5f * r.W; if (turn) { (across, down) = (down, across); fit = Mathf.Min(1, across / wide); }
            if (r.b == "" && (mode == Model || fit < 0.72f)) return;      // the passage: only when it is large enough
            fit = Mathf.Max(fit, 0.7f); big *= fit; float line = big * 1.32f; bool number = sizes && down > 2 * line, area = sizes && down > 6 * line && mode != Model && fit > 0.9f; float all = line * (area ? 3 : number ? 2 : 1), y = mid.y - all / 2 + line / 2; wide = wide * fit + 4 * u;
            if (mode == Model) { var best = Place(mid, wide, all + 4 * u); if (best.x < 0 && number) { number = false; all = line; best = Place(mid, Te.Width(r.a, big) + 10 * u, all + 4 * u); wide = Te.Width(r.a, big) + 10 * u; } if (best.x >= 0) mid = best; y = mid.y - all / 2 + line / 2; }
            float w1 = turn ? all + 4 * u : wide, h1 = turn ? wide : all + 4 * u; var lies = new Rect(mid.x - w1 / 2, mid.y - h1 / 2, w1, h1);
            taken.Add(lies); var old = GUI.matrix; if (turn) GUIUtility.RotateAroundPivot(-90, mid);
            Chip(mid, wide, all + 4 * u, chosen ? HouseMenu.Turmeric : Clear(HouseMenu.White, mode == Drawing ? 0.88f : 0.92f));
            Te.Draw(new Rect(mid.x - wide / 2, y - line / 2, wide, line), r.a, big, HouseMenu.Granite); if (number) Number(new Vector2(mid.x, y + line), size, big, chosen ? HouseMenu.Granite : HouseMenu.Kumkum); if (area) Area(new Vector2(mid.x, y + 2 * line), r, big * 0.86f, HouseMenu.Granite);
            GUI.matrix = old;
        }
        Vector2 Place(Vector2 mid, float w, float h)      // the nearest free spot close to the middle of the room, or none
        {
            foreach (var d in new[] { Vector2.zero, new Vector2(0, -12), new Vector2(0, 12), new Vector2(-16, 0), new Vector2(16, 0), new Vector2(0, -22), new Vector2(0, 22), new Vector2(-16, -14), new Vector2(16, 14), new Vector2(16, -14), new Vector2(-16, 14) }) { var c = mid + d * u; var q = new Rect(c.x - w / 2, c.y - h / 2, w, h); if (!taken.Exists(o => o.Overlaps(q))) return c; }
            return -Vector2.one;
        }
        void Area(Vector2 mid, Shape r, float size, Color ink)
        {
            string n = Mathf.RoundToInt(r.W * r.H).ToString(); float a = Wide(n, size), b = Te.Width("sq ft", size), x = mid.x - (a + b + 2 * u) / 2; Number(new Vector2(x + a / 2, mid.y), n, size, ink); Te.Draw(new Rect(x + a + 2 * u, mid.y - size, b + 2 * u, 2 * size), "sq ft", size, ink, TextAnchor.MiddleLeft);
        }

        // the chosen room, large, above the button that takes you there
        void Card(Shape r)
        {
            float w = 152 * u, h = 96 * u; var c = new Rect(safe.xMax - 16 * u - w, safe.yMax - (r.b == "" ? 14 : 64) * u - h, w, h); HouseMenu.Box(c, HouseMenu.White, 14 * u);
            Te.Draw(new Rect(c.x + 10 * u, c.y + 4 * u, w - 20 * u, 32 * u), r.a, 18 * u, HouseMenu.Granite); Number(new Vector2(c.center.x, c.y + 48 * u), Size(r), 20 * u, HouseMenu.Kumkum); Area(new Vector2(c.center.x, c.y + 76 * u), r, 16 * u, HouseMenu.Granite);
        }

        // dimension lines beside the house: the rooms next to the wall, then the whole house
        void Lines()
        {
            bool Close(float a, float b) => Mathf.Abs(a - b) < 0.1f; float x1 = 99, x2 = -99, y2 = -99; foreach (var r in rooms) { x1 = Mathf.Min(x1, r.x1); x2 = Mathf.Max(x2, r.x2); y2 = Mathf.Max(y2, r.y2); }
            foreach (var r in rooms)
            {
                if (Close(r.x1, x1)) Upright(At(new Vector2(house.x1, r.y1)), At(new Vector2(house.x1, r.y2)), -24 * u, Feet(r.H)); if (Close(r.x2, x2)) Upright(At(new Vector2(house.x2, r.y1)), At(new Vector2(house.x2, r.y2)), 24 * u, Feet(r.H));
                if (Close(r.y2, y2)) Level(At(new Vector2(r.x1, house.y2)), At(new Vector2(r.x2, house.y2)), 26 * u, Feet(r.W));
            }
            Upright(At(new Vector2(house.x1, house.y1)), At(new Vector2(house.x1, house.y2)), -68 * u, Feet(house.H)); Level(At(new Vector2(house.x1, house.y2)), At(new Vector2(house.x2, house.y2)), 48 * u, Feet(house.W));
        }
        Color LineInk => mode == Drawing ? HouseMenu.Kumkum : HouseMenu.White;
        void Upright(Vector2 a, Vector2 b, float off, string s) { float x = a.x + off, t = 1.6f * u, e = 6 * u; HouseMenu.Box(new Rect(x - t / 2, a.y, t, b.y - a.y), LineInk, 0); foreach (float y in new[] { a.y, b.y }) HouseMenu.Box(new Rect(x - e, y - t / 2, 2 * e, t), LineInk, 0); Side(new Vector2(x, (a.y + b.y) / 2), s); }
        void Level(Vector2 a, Vector2 b, float off, string s) { float y = a.y + off, t = 1.6f * u, e = 6 * u; HouseMenu.Box(new Rect(a.x, y - t / 2, b.x - a.x, t), LineInk, 0); foreach (float x in new[] { a.x, b.x }) HouseMenu.Box(new Rect(x - t / 2, y - e, t, 2 * e), LineInk, 0); Side(new Vector2((a.x + b.x) / 2, y), s); }
        void Side(Vector2 mid, string s) { float size = 15 * u; Chip(mid, Wide(s, size) + 6 * u, size * 1.25f, mode == Drawing ? HouseMenu.Lime : Clear(HouseMenu.White, 0.92f)); Number(mid, s, size, HouseMenu.Kumkum); }

        bool Room(Vector2 mid, float w, float h) { var r = new Rect(mid.x - w / 2, mid.y - h / 2, w, h); if (taken.Exists(q => q.Overlaps(r))) return false; taken.Add(r); return true; }

        // closer: how wide doors and windows are, and what the furniture is
        void Openings(float k)
        {
            foreach (var s in plan)
            {
                if (s.kind != "doorway" && s.kind != "window" && s.kind != "way") continue; bool level = s.W > s.H; var mid = s.Mid; float d = 11 * u / k + (level ? s.H : s.W) / 2 + (level ? 0 : 10 * u / k);
                var at = level ? new Vector2(mid.x, mid.y + (mid.y > house.y2 - 1 ? -d : d)) : new Vector2(mid.x + (mid.x > house.x2 - 1 ? -d : d), mid.y); string f = Feet(level ? s.W : s.H); var p = At(at); if (Room(p, Wide(f, 12.5f * u) + 8 * u, 17 * u)) Tag(p, f, 12.5f * u, HouseMenu.Kumkum);
            }
        }
        void Things(float k)
        {
            foreach (var s in plan)
            {
                string name = s.kind == "item" ? s.b : s.kind == "wet" || s.kind == "puja" ? s.a : ""; if (name == "" || zoom < 1.5f) continue; float size = 12.5f * u, w = Te.Width(name, size); if (w > s.W * k + 14 * u || size * 1.4f > s.H * k + 6 * u) continue;
                var mid = At(name == "Shower" ? new Vector2(s.Mid.x, s.y1 + 0.9f) : s.Mid); if (Room(mid, w + 12 * u, size * 1.55f)) Word(mid, name, size, Clear(HouseMenu.White, 0.75f), HouseMenu.Granite);
            }
        }
    }
}
