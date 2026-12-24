// The 2D floor plan, taken from the finished houses, so it always has the same sizes as the rooms you walk in: menu Indiramma > Write the 2D plans.
// Writes Resources/Plan/plan_E.txt, plan_F.txt and plan_G.txt (plain numbers in feet, drawn by HousePlan.cs) and a small drawing of each for the web start page.
// Run it again after a wall, door or piece of furniture was moved.
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace IndirammaHouse
{
    public static partial class HouseBuilder
    {
        const string PLAN_DIR = DIR + "/Resources/Plan", WEB_IMG = "Assets/WebGLTemplates/Indiramma/img";

        // what is drawn: shape, the name shown when there is room for it, the objects. "+" at the end = all objects whose names start like this, as one shape
        static readonly (string shape, string label, string objects)[] planItems =
        {
            ("flat", "", "Rug"), ("flat", "", "Prayer mat"),
            ("box", "Bed", "Mother bed +"), ("box", "Bed", "Master bed +"), ("soft", "", "Mother bed throw"), ("soft", "", "Master bed throw"), ("pale", "", "Mother bed pillow"), ("pale", "", "Master bed pillow"),
            ("box", "", "Bedside table"), ("round", "", "Lamp shade"),
            ("box", "Cupboard", "Mother wardrobe"), ("box", "Cupboard", "Master wardrobe N"), ("box", "Cupboard", "Master wardrobe S"), ("box", "Cupboard", "Master wardrobe L"), ("box", "Cupboard", "Master wardrobe R"), ("box", "Cupboard", "Pantry"),
            ("box", "Mirror", "Dresser drawers"), ("box", "Mirror", "Master dresser"), ("box", "Window seat", "Window seat drawers"),
            ("box", "Sofa", "Sofa +"), ("pale", "", "Sofa seat cushion"), ("box", "Table", "modern_coffee_table_01"), ("box", "Table", "Coffee table"), ("box", "", "Dining chair"), ("box", "Table", "Dining table top"), ("box", "", "Welcome console top"), ("box", "TV", "TV unit top"),
            ("box", "Hand wash", "Hand wash top"), ("pale", "", "Hand wash bowl"), ("box", "Hand wash", "Basin"),
            ("box", "", "Kitchen granite top"), ("dark", "Stove", "Gas hob (cook faces east)"), ("ring", "", "Burner"), ("pale", "Sink", "Sink"), ("box", "Fridge", "Fridge"),
            ("gold", "", "Puja marble top"),
            ("dark", "", "Glass channel"), ("box", "", "WC cistern"), ("box", "", "WC ledge top"), ("round", "WC", "WC seat"), ("box", "", "Bath seat"), ("round", "", "Bucket"), ("box", "Clothes", "Laundry basket"), ("box", "", "Mirror shelf"),
        };

        [MenuItem("Indiramma/Write the 2D plans")]
        public static void WritePlans()
        {
            Directory.CreateDirectory(PLAN_DIR); Directory.CreateDirectory(WEB_IMG);
            foreach (var path in AppScenes())
            {
                var open = UnityEngine.SceneManagement.SceneManager.GetSceneByPath(path); bool mine = !open.isLoaded; if (mine) open = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
                var house = open.GetRootGameObjects().First(o => o.name == "IndirammaHouse").transform; string name = "plan_" + Path.GetFileNameWithoutExtension(path).Split('_').Last(); var plan = ReadPlan(house, path == SCENE_G);
                File.WriteAllLines($"{PLAN_DIR}/{name}.txt", plan.Select(l => string.Join("\t", l.kind, l.a, l.b, N(l.r.x), N(l.r.y), N(l.r.z), N(l.r.w)))); File.WriteAllText($"{WEB_IMG}/{name}.svg", PlanSvg(plan));
                foreach (var l in plan.Where(l => l.kind == "room")) Debug.Log($"[Indiramma] {name} {l.a}: {FtIn(l.r.z - l.r.x)} x {FtIn(l.r.w - l.r.y)}, {Mathf.RoundToInt((l.r.z - l.r.x) * (l.r.w - l.r.y))} sq ft");
                if (mine) EditorSceneManager.CloseScene(open, true);
            }
            AssetDatabase.Refresh(); Debug.Log("[Indiramma] 2D plans written");
        }

        static string N(float v) => v.ToString("0.###", CultureInfo.InvariantCulture);

        struct PlanLine { public string kind, a, b; public Vector4 r; }      // r = x1, y1, x2, y2 in plan feet; for a door: hinge and tip of the closed leaf

        static List<PlanLine> ReadPlan(Transform house, bool third)
        {
            var lines = new List<PlanLine>(); void Add(string kind, string a, string b, Vector4 r) => lines.Add(new PlanLine { kind = kind, a = a, b = b, r = r });
            (Vector4 r, float low, float high) Size(IEnumerable<Renderer> rs) { var b = rs.First().bounds; foreach (var r in rs) b.Encapsulate(r.bounds); return (new Vector4(b.min.x, -b.max.z, b.max.x, -b.min.z) / FT, b.min.y / FT, b.max.y / FT); }
            IEnumerable<Transform> In(string group) => house.Find(group).Cast<Transform>(); bool Near(float a, float b) => Mathf.Abs(a - b) < 0.02f;
            var plinth = Size(In("Floors").First(t => t.name.StartsWith("Plinth")).GetComponentsInChildren<Renderer>()).r; const float outer = 0.75f;
            // an opening in an outer wall goes through its whole thickness (paint outside, wall inside)
            Vector4 Through(string wall, Vector4 r) { switch (wall.Split(' ')[0]) { case "N": r.y = plinth.y; r.w = plinth.y + outer; break; case "S": r.y = plinth.w - outer; r.w = plinth.w; break; case "W": r.x = plinth.x; r.z = plinth.x + outer; break; case "E": r.x = plinth.z - outer; r.z = plinth.z; break; } return r; }

            // ---------------- outside, floors ----------------
            foreach (var t in In("Floors").Where(t => t.name.Contains("platform") || t.name.Contains("step"))) Add("out", "", "", Size(t.GetComponentsInChildren<Renderer>()).r); foreach (var t in In("Staircase").Where(t => !t.name.Contains("support"))) Add("out", "stair", "", Size(t.GetComponentsInChildren<Renderer>()).r);
            Add("house", "", "", plinth);
            foreach (var t in In("Floors")) { var r = Size(t.GetComponentsInChildren<Renderer>()).r; if (t.name.Contains("Bath")) Add("wet", t.name.Contains("wet") ? "Shower" : "", "", r); else if (t.name.Contains("Puja")) Add("puja", "", "", r); }

            // ---------------- furniture ----------------
            foreach (var (shape, label, objects) in planItems)
            {
                if (objects.EndsWith("+")) { var all = In("Furniture").Where(t => t.name.StartsWith(objects.TrimEnd('+'))).SelectMany(t => t.GetComponentsInChildren<Renderer>()).ToList(); if (all.Count > 0) Add("item", shape, label, Size(all).r); continue; }
                foreach (var r in In("Furniture").Where(t => t.name == objects).Select(t => Size(t.GetComponentsInChildren<Renderer>()).r).Distinct()) Add("item", shape, label, r);
            }

            // ---------------- walls: only parts from floor to slab; what is missing is a door, a window or a way through ----------------
            var closed = new List<Vector4>(); var gaps = new List<PlanLine>();
            foreach (var t in In("Walls"))
            {
                var ren = t.GetComponent<Renderer>(); if (!ren || !ren.sharedMaterial) continue; string mat = ren.sharedMaterial.name; var (r, low, high) = Size(new[] { ren }); bool paint = mat.StartsWith("int_paint") || mat.StartsWith("ext_paint"), inside = !t.name.Contains("skin");
                if (paint && Near(high, TOP)) closed.Add(r); if (paint && Near(high, TOP) && Near(low, BASE)) Add("wall", "", "", r);
                if (t.name.EndsWith(" glass")) gaps.Add(new PlanLine { kind = "window", r = Through(t.name, r) }); else if (inside && mat.StartsWith("granite_grey") && Near(low, BASE) && Near(high, PLINTH)) gaps.Add(new PlanLine { kind = "way", r = Through(t.name, r) });
            }
            var leaves = house.Find("Doors").GetComponentsInChildren<Door>(true);
            foreach (var g in gaps)
            {
                var at = new Vector2((g.r.x + g.r.z) / 2, (g.r.y + g.r.w) / 2); var hit = leaves.FirstOrDefault(d => Vector2.Distance(at, new Vector2(d.transform.position.x, -d.transform.position.z) / FT) < 2);
                Add(g.kind == "way" && hit ? "doorway" : g.kind, hit && hit.label.StartsWith("Main") ? "Main door" : "", "", g.r);
            }
            foreach (var d in leaves)
            {
                var r = Size(d.GetComponentsInChildren<Renderer>().Where(x => x.name.EndsWith(" leaf"))).r; var h = new Vector2(d.transform.position.x, -d.transform.position.z) / FT; bool ns = r.w - r.y > r.z - r.x;
                var tip = ns ? new Vector2(h.x, Mathf.Abs(r.y - h.y) > Mathf.Abs(r.w - h.y) ? r.y : r.w) : new Vector2(Mathf.Abs(r.x - h.x) > Mathf.Abs(r.z - h.x) ? r.x : r.z, h.y); Add("door", N(d.openAngle), "", new Vector4(h.x, h.y, tip.x, tip.y));
            }

            // ---------------- rooms: from a point inside, straight to the wall in all four directions ----------------
            void Room(string name, string place, float x, float y)
            {
                var r = new Vector4(-99, -99, 99, 99);
                foreach (var w in closed)
                {
                    if (w.y < y && w.w > y) { if (w.z <= x) r.x = Mathf.Max(r.x, w.z); if (w.x >= x) r.z = Mathf.Min(r.z, w.x); }
                    if (w.x < x && w.z > x) { if (w.w <= y) r.y = Mathf.Max(r.y, w.w); if (w.y >= y) r.w = Mathf.Min(r.w, w.y); }
                }
                Add("room", name, place, r);
            }
            if (third) { Room("Hall", "Hall", 17, 12); Room("Mother's room", "Mother's room", 8, 10); Room("Master bedroom", "Master bedroom", 8, 28); Room("Passage", "", 10, 19); Room("Kitchen", "Kitchen", 16.4f, 29); Room("Puja room", "Puja room", 17, 6.5f); Room("Bathroom", "Bathroom", 5, 19); return lines; }
            Room("Hall", "Hall", 18, 15); Room("Mother's room", "Mother's room", 8, 13); Room("Master bedroom", "Master bedroom", 8, 30); Room("Passage", "", 11.7f, 22.3f);
            Room("Kitchen", "Kitchen", 20, 29); Room("Puja room", "Puja room", 15.5f, 31); Room("Bathroom", "Bathroom", 7, 22.2f);
            return lines;
        }

        // the same drawing as one small file for the web page
        static string PlanSvg(List<PlanLine> plan)
        {
            var s = new System.Text.StringBuilder("<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"1 2.4 27.7 36\">"); string At(Vector4 r) => $"x=\"{N(r.x)}\" y=\"{N(r.y)}\" width=\"{N(r.z - r.x)}\" height=\"{N(r.w - r.y)}\""; const string line = "stroke=\"#22282D\" stroke-opacity=\".45\" stroke-width=\".09\"";
            foreach (var l in plan)
                switch (l.kind)
                {
                    case "out": s.Append($"<rect {At(l.r)} fill=\"#B9C9D3\" stroke=\"#8FA3AF\" stroke-width=\".07\"/>"); break;
                    case "house": s.Append($"<rect {At(l.r)} fill=\"#fff\"/>"); break;
                    case "wet": s.Append($"<rect {At(l.r)} fill=\"#D6E8F2\"/>"); break;
                    case "puja": s.Append($"<rect {At(l.r)} fill=\"#FCEBC2\"/>"); break;
                    case "wall": s.Append($"<rect {At(l.r)} fill=\"#22282D\"/>"); break;
                    case "window": s.Append($"<rect {At(l.r)} fill=\"#fff\" stroke=\"#22282D\" stroke-width=\".12\"/>"); break;
                    case "item": bool round = l.a == "round" || l.a == "ring"; string fill = l.a == "pale" || l.a == "round" ? "#fff" : l.a == "flat" ? "#EEF2F4" : l.a == "dark" ? "#6E7B84" : l.a == "gold" ? "#F2B21B" : l.a == "soft" ? "#CDD8DF" : l.a == "ring" ? "none" : "#DFE7EC"; s.Append($"<rect {At(l.r)} fill=\"{fill}\" {(l.a == "flat" ? "" : l.a == "ring" ? "stroke=\"#fff\" stroke-width=\".08\"" : line)}{(round ? $" rx=\"{N((l.r.z - l.r.x) / 2)}\"" : " rx=\".12\"")}/>"); break;
                    case "door": var d = new Vector2(l.r.z - l.r.x, l.r.w - l.r.y); float turn = float.Parse(l.a, CultureInfo.InvariantCulture), c = Mathf.Cos(turn * Mathf.Deg2Rad), q = Mathf.Sin(turn * Mathf.Deg2Rad), len = d.magnitude; var o = new Vector2(d.x * c - d.y * q, d.x * q + d.y * c); s.Append($"<path d=\"M{N(l.r.z)} {N(l.r.w)}A{N(len)} {N(len)} 0 0 {(turn > 0 ? 1 : 0)} {N(l.r.x + o.x)} {N(l.r.y + o.y)}L{N(l.r.x)} {N(l.r.y)}\" fill=\"none\" stroke=\"#A61F2B\" stroke-width=\".13\"/>"); break;
                }
            return s.Append("</svg>").ToString();
        }
    }
}
