// SCENE F - "bigger bathroom, one kitchen with puja". Same outside as Scene E (plinth 26'9" x 22'3" = 595 sq ft, slab 32'9" x 22'9" = 745 sq ft), new inside:
//   - wardrobes stand along the hall-side wall of both bedrooms, so the strip between the bedrooms could grow from 4'0" to 5'6"
//   - bathroom 7'3" x 5'6": bathing side at the west behind glass, dry side with WC, mirror, clothes unit; no basin (a small hand-wash basin is in the hall)
//   - kitchen and puja are one room: puja in its north-east corner facing east, gas stove in the south-east, sink away from both
// Plan axes as in HouseBuilder.cs: x = east, y = south, feet.
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace IndirammaHouse
{
    public static partial class HouseBuilder
    {
        internal const string SCENE_F = DIR + "/IndirammaHouse_F.unity";

        [MenuItem("Indiramma/Scene F (big bathroom, kitchen with puja)/Build, Save and Render All Views")]
        public static void BuildAndSaveF() => BuildSceneF(30, 256);

        // the same in three separate runs of Unity (batch mode on a Mac with little memory): build, light, pictures
        public static void BuildF1() => BuildSceneF(0, 0);
        public static void BuildF2() { var s = EditorSceneManager.OpenScene(SCENE_F); BakeLight(30, 256); EditorSceneManager.SaveScene(s); }
        public static void DraftF2() { var s = EditorSceneManager.OpenScene(SCENE_F); BakeLight(12, 64); EditorSceneManager.SaveScene(s); }   // coarse light, while designing

        static void BuildSceneF(float texels, int samples)
        {
            finish = true; sceneTag = "_F";
            try
            {
                PlayerSettings.colorSpace = ColorSpace.Linear;
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                BuildF(); TeluguList();
                CheckClearances("IndirammaPlan/clearance_report_F.txt"); CheckReach();
                EditorSceneManager.SaveScene(scene, SCENE_F);           // the light bake needs a saved scene
                BakePrepare(); NameBoards(true); SignsF(); NoFlicker();              // after the preparing: letters are not baked, they take their light from the probes
                EditorSceneManager.SaveScene(scene, SCENE_F); UseBothScenes(); AssetDatabase.SaveAssets();
                if (samples == 0) return;
                BakeLight(texels, samples); EditorSceneManager.SaveScene(scene, SCENE_F);
                RenderAllViews("IndirammaPlan/renders_F");
                RenderDimensionPlan("IndirammaPlan/renders_F/dimension_plan.png", 19f, 19.2f);
                AssetDatabase.SaveAssets();
            }
            finally { finish = false; sceneTag = ""; }
        }

        // plan only, no light: used to collect the Telugu sentences and check sizes
        public static void PlanF()
        {
            finish = true; sceneTag = "_F";
            try { EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); BuildF(); TeluguList(); CheckClearances("IndirammaPlan/clearance_report_F.txt"); CheckReach(); }
            finally { finish = false; sceneTag = ""; }
        }

        public static void BuildF()
        {
            root = new GameObject("IndirammaHouse").transform;
            MakeMaterials(); Mat("dim", "#C01818", 0f);
            meshes.Clear(); FinishMaterialsE(); FinishMaterialsF();
            BuildSite();
            var site = root.Find("Site");
            site.Find("Tulsi kota").position += P(5, 15.5f, 0); Object.DestroyImmediate(site.Find("Tulsi plant").gameObject);
            Box(site, "Far land W", -1500, -1500, -80, 1500, -0.7f, -0.35f, "redsoil"); Box(site, "Far land E", 120, -1500, 1500, 1500, -0.7f, -0.35f, "redsoil");
            Box(site, "Far land N", -80, -1500, 120, -80, -0.7f, -0.35f, "redsoil"); Box(site, "Far land S", -80, 120, 120, 1500, -0.7f, -0.35f, "redsoil");
            Object.DestroyImmediate(site.Find("Neem trunk").gameObject);
            Object.DestroyImmediate(site.Find("Neem canopy").GetComponent<Renderer>());  // empty object kept: the plan renderer looks for it
            Box(site, "Walkway to doors", 21.8f, 5.3f, 27.7f, 9.2f, 0, 0.05f, "path");

            const float X1 = 2, X2 = 24.25f, Y1 = 9.25f, Y2 = 36;                      // outer faces, as Scene E
            const float W = X1 + 0.375f, E = X2 - 0.375f, N = Y1 + 0.375f, S = Y2 - 0.375f;
            const float xi1 = X1 + 0.75f, xi2 = X2 - 0.75f, yi1 = Y1 + 0.75f, yi2 = Y2 - 0.75f; // inner faces
            const float t = 0.1875f;
            const float xM = 13.6f;      // bedrooms | hall & kitchen
            const float yC = 19.4375f;   // mother's room | bathroom & passage
            const float yM = 25.3125f;   // bathroom & passage | master
            const float xT = 10.225f;    // bathroom | passage
            const float yK = 27.5875f;   // hall | kitchen with puja
            const float xG = 6.0f;       // glass between bathing side and dry side
            const float SX = 14.45f;     // stair starts / slab strip ends here

            // ---------------- plinth, platforms, steps ----------------
            var fl = Group("Floors");
            Box(fl, "Plinth (red-oxide band)", X1, Y1, X2, Y2, 0, BASE, "redoxide");
            Box(fl, "East door platform", X2, 11, 27.8f, 14.5f, 0, PLINTH - 0.5f, "granite_grey");
            Box(fl, "East step 1", 24.5f, 9.2f, 27.6f, 10.1f, 0, 0.5f, "granite_grey"); Box(fl, "East step 2", 24.5f, 10.1f, 27.6f, 11, 0, 1.0f, "granite_grey");
            Box(fl, "North door platform", 17.35f, 5.3f, 21.75f, Y1, 0, PLINTH - 0.5f, "granite_grey");
            Box(fl, "North step 1", 22.65f, 5.6f, 23.55f, Y1, 0, 0.5f, "granite_grey"); Box(fl, "North step 2", 21.75f, 5.6f, 22.65f, Y1, 0, 1.0f, "granite_grey");
            Box(fl, "Kitchen door platform", 14.1f, Y2, 17.3f, 37.6f, 0, PLINTH - 0.5f, "granite_grey"); Box(fl, "Kitchen step", 17.3f, Y2, 18.3f, 37.6f, 0, 0.75f, "granite_grey");
            // floors stop at the wall faces: under every door the granite threshold takes over
            Box(fl, "F Hall floor", xM + t, yi1, xi2, yK - t, BASE, PLINTH, "fl_hall");
            Box(fl, "F Kitchen floor", xM + t, yK + t, xi2, yi2, BASE, PLINTH, "fl_kitchen");
            Box(fl, "F Puja marble floor", 19.3f, yK + t, xi2, 30.3f, PLINTH - 0.01f, PLINTH + 0.012f, "fl_puja", false);
            Box(fl, "F Mother floor", xi1, yi1, xM - t, yC - t, BASE, PLINTH, "fl_bed");
            Box(fl, "F Bath dry floor", xG, yC + t, xT - t, yM - t, BASE, PLINTH - 0.06f, "fl_bath"); Box(fl, "F Bath wet floor", xi1, yC + t, xG, yM - t, BASE, PLINTH - 0.12f, "fl_bath");   // bathing side 3/4" lower: water stays there
            Box(fl, "F Passage floor", xT + t, yC + t, xM - t, yM - t, BASE, PLINTH, "fl_hall");
            Box(fl, "F Master floor", xi1, yM + t, xM - t, yi2, BASE, PLINTH, "fl_bed");

            // ---------------- walls ----------------
            var w = Group("Walls");
            Opening[] nOps = { Door(18.15f, 21) };
            Opening[] sOps = { Win(6.2f, 9.3f, 2.4f, DOOR_H), Door(14.3f, 17.1f), Win(18.7f, 21.7f, 3.6f, DOOR_H) };        // master window seat, kitchen back door, window over the sink
            Opening[] wOps = { Win(11.3f, 14.05f), Win(19.95f, 22.15f, 5.5f, DOOR_H), Win(27.65f, 31.15f) };              // mother, bathroom, master
            Opening[] wIn = { wOps[0], wOps[1], new Opening(22.75f, 24.65f, 3.3f, 4.9f, false), wOps[2] };               // + soap and shampoo niche, cut 7" into the 9" wall from inside
            Opening[] eOps = { Door(11.2f, 14.2f), Win(16.25f, 20.1f), Win(28.2f, 30.05f, 4.9f, DOOR_H) };                 // main door, hall, morning light above the puja
            BandH(w, "N skin", Y1, Y1 + 0.15f, X1, X2, "ext_paint", false, nOps); BandH(w, "S skin", Y2 - 0.15f, Y2, X1, X2, "ext_paint", false, sOps);
            BandV(w, "W skin", X1, X1 + 0.15f, Y1 + 0.15f, Y2 - 0.15f, "ext_paint", false, wOps); BandV(w, "E skin", X2 - 0.15f, X2, Y1 + 0.15f, Y2 - 0.15f, "ext_paint", false, eOps);
            BandH(w, "N wall", Y1 + 0.15f, yi1, X1 + 0.15f, X2 - 0.15f, "int_paint", true, nOps); BandH(w, "S wall", yi2, Y2 - 0.15f, X1 + 0.15f, X2 - 0.15f, "int_paint", true, sOps);
            BandV(w, "W wall", X1 + 0.15f, xi1, yi1, yi2, "int_paint", true, wIn); BandV(w, "E wall", xi2, X2 - 0.15f, yi1, yi2, "int_paint", true, eOps);
            BandV(w, "Bedrooms | Hall & Kitchen", xM - t, xM + t, yi1, yi2, "int_paint", false, new Opening(20.3f, yM - t, 0, 8.8f, false));   // hall -> passage
            BandH(w, "Mother | Bath & Passage", yC - t, yC + t, xi1, xM - t, "int_paint", false, Door(10.65f, 13.15f));
            BandH(w, "Bath & Passage | Master", yM - t, yM + t, xi1, xM - t, "int_paint", false, Door(10.65f, 13.15f));
            BandV(w, "Bath | Passage", xT - t, xT + t, yC + t, yM - t, "int_paint", false, Door(20.0f, 22.5f));
            BandH(w, "Hall | Kitchen with puja", yK - t, yK + t, xM + t, xi2, "int_paint", false, Door(16.4f, 19.4f));

            // ---------------- doors (press E) ----------------
            var d = Group("Doors");
            LeafV(d, "Main door (left)", E, 11.2f, 12.7f, 90, "teak"); LeafV(d, "Main door (right)", E, 14.2f, 12.7f, -90, "teak");
            LeafH(d, "North door (left)", N, 18.15f, 19.575f, 90, "teak"); LeafH(d, "North door (right)", N, 21, 19.575f, -90, "teak");
            LeafH(d, "Kitchen door (left)", S, 14.3f, 15.7f, -90, "teak"); LeafH(d, "Kitchen door (right)", S, 17.1f, 15.7f, 90, "teak");
            LeafH(d, "Mother's room door", yC, 13.15f, 10.65f, 90, "laminate"); LeafH(d, "Master bedroom door", yM, 13.15f, 10.65f, -90, "laminate");
            LeafV(d, "Bathroom door", xT, 22.5f, 20.0f, 90, "pvc");             // opens outwards: all floor inside stays free, and nobody can be shut in by a fall behind it

            var f = Group("Furniture"); FurnishF(w, f);
            var lt = Group("Lights & fans");

            // ---------------- roof and stair: as Scene E ----------------
            var roof = Group("Roof");
            Box(roof, "RCC slab over house (+6\" east)", X1, Y1, X2 + 0.5f, Y2, TOP, TOP + SLAB, "concrete"); Box(roof, "6'0\" wide slab, north side", SX, Y1 - 6, X2 + 0.5f, Y1, TOP, TOP + SLAB, "concrete");
            Box(roof, "Ceiling plaster (white)", W, N, E, S, TOP - 0.04f, TOP, "ceiling_white", false); Box(roof, "Porch ceiling (white)", SX, Y1 - 6, X2 + 0.5f, Y1, TOP - 0.04f, TOP, "ceiling_white", false);
            Box(roof, "Portico column E", 24.05f, 3.3f, 24.65f, 3.9f, 0, TOP, "ext_paint"); Box(roof, "Portico column W", 17.65f, 3.3f, 18.25f, 3.9f, 0, TOP, "ext_paint");
            LightsF(roof, lt);
            ElevationE(roof, X1, Y1, X2, Y2, SX, new Vector4(28.2f, 30.05f, 4.9f, DOOR_H));
            var stair = Group("Staircase"); const int half = 11; const float land = 5.05f; const float tread = (SX - land) / (half - 1); float rise = (TOP + SLAB) / (2 * half);
            for (int i = 0; i < half - 1; i++)
            {
                Box(stair, $"Flight 1 step {i + 1}", SX - tread * (i + 1), Y1 - 6, SX - tread * i, Y1 - 3, 0, (i + 1) * rise, "granite_grey");
                Box(stair, $"Flight 2 step {i + 1}", land + tread * i, Y1 - 3, land + tread * (i + 1), Y1, (half + i) * rise - 0.6f, (half + i + 1) * rise, "granite_grey");
            }
            Box(stair, "Mid landing", X1, Y1 - 6, land, Y1, half * rise - 0.5f, half * rise, "granite_grey"); Box(stair, "Landing support wall", X1, Y1 - 6, X1 + 0.4f, Y1, 0, half * rise - 0.5f, "ext_paint");

            // ---------------- room names and sizes in Telugu (computed from the walls) ----------------
            var lab = Group("Labels");
            TeRoom(lab, "హాలు", xM + t, yi1, xi2, yK - t, 1.7f); TeRoom(lab, "వంటగది, పూజ", xM + t, yK + t, xi2, yi2, 1.3f);
            TeRoom(lab, "అమ్మ గది", xi1, yi1, xM - t, yC - t, 1.6f); TeRoom(lab, "పెద్ద పడకగది", xi1, yM + t, xM - t, yi2, 1.6f); TeRoom(lab, "స్నానాల గది", xi1, yC + t, xT - t, yM - t, 1.2f, "#FFFFFF", "#FFFFFF");
            TeDimH(lab, X1, X2, 1.5f, 1.7f, "#FFFFFF"); TeDimV(lab, 0.75f, Y1, Y2, 1.7f, "", "#FFFFFF"); TeDimV(lab, 30.2f, Y1 - 6, Y2, 1.7f, "స్లాబ్ ", "#FFFFFF");
            foreach (var o in nOps) TeLabel(lab, "తలుపు " + FtIn(o.b - o.a), (o.a + o.b) / 2, Y1 - 0.6f, 1.4f, WALL_H + 0.2f, 0, "#FFFFFF");
            foreach (var o in sOps) TeLabel(lab, (o.glass ? "కిటికీ " : "తలుపు ") + FtIn(o.b - o.a), (o.a + o.b) / 2, Y2 + 0.6f, 1.4f, WALL_H + 0.2f, 0, "#FFFFFF");
            foreach (var o in wOps) TeLabel(lab, "కిటికీ " + FtIn(o.b - o.a), X1 - 0.4f, (o.a + o.b) / 2, 1.2f, WALL_H + 0.2f, -90, "#FFFFFF");
            foreach (var o in eOps) TeLabel(lab, (o.glass ? "కిటికీ " : "ముఖద్వారం ") + FtIn(o.b - o.a), X2 + 0.75f, (o.a + o.b) / 2, 1.4f, WALL_H + 0.2f, -90, "#FFFFFF");
            TeLabel(lab, "మెట్లు", 9.7f, 4.8f, 1.6f, WALL_H, 0, "#FFFFFF"); TeLabel(lab, "పైన స్లాబ్ 6'0\"", 16.2f, 4.2f, 1.1f, WALL_H, 0, "#FFFFFF");
            TeLabel(lab, "ఉత్తరం ↑", 27, 1.2f, 1.7f, 0.6f, 0, "#FFFFFF"); TeLabel(lab, "దారి", 38, 3.5f, 1.6f, 0.1f);
            lab.gameObject.SetActive(false);

            SunAndSky();
            RenderSettings.sun.intensity = 1.3f; RenderSettings.sun.lightmapBakeType = LightmapBakeType.Mixed; RenderSettings.sun.shadowCustomResolution = 4096; FinishSky(RenderSettings.sun); Look(0f);
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.ExponentialSquared; RenderSettings.fogDensity = 0.0016f; RenderSettings.fogColor = new Color(0.80f, 0.84f, 0.89f);
            RoomProbes(new Vector4(xM + t, yi1, xi2, yK - t), new Vector4(xM + t, yK + t, xi2, yi2), new Vector4(xi1, yi1, xM - t, yC - t), new Vector4(xi1, yM + t, xM - t, yi2), new Vector4(xi1, yC + t, xT - t, yM - t), new Vector4(xT + t, yC + t, xM - t, yM - t));

            // ---------------- where the phone menu "Go to" puts you ----------------
            var g = Group("Places");
            void Place(string name, float x, float y, float h, float yaw) { var p = new GameObject(name).transform; p.SetParent(g, false); p.SetPositionAndRotation(P(x, y, h), Quaternion.Euler(0, yaw, 0)); }
            Place("Gate", 34.5f, 3.5f, 0.1f, -125); Place("Hall", 16.6f, 12.5f, PLINTH + 0.1f, 140); Place("Kitchen", 17.4f, 28.8f, PLINTH + 0.1f, 150); Place("Puja", 19.2f, 29.0f, PLINTH + 0.1f, 90);
            Place("Mother's room", 10.6f, 17.3f, PLINTH + 0.1f, 312); Place("Master bedroom", 10.6f, 26.7f, PLINTH + 0.1f, 228); Place("Bathroom", 9.1f, 20.7f, PLINTH + 0.1f, 245); Place("Roof", 18, 12, TOP + SLAB + 0.1f, 150);

            var director = MakeGame(roof, lab, P(14, 20, 5)); var game = director.gameObject;
            director.Add("Hall (from main door)", Fixed(game, "Hall cam", 21.6f, 10.4f, EYE + 0.2f, 16, 24, 5.6f, 68).gameObject, false, false);
            director.Add("Kitchen", Fixed(game, "Kitchen cam", 15.6f, 28.2f, EYE + 0.3f, 21.6f, 33.6f, 4.9f, 72).gameObject, false, false);
            director.Add("Puja", Fixed(game, "Puja cam", 17.3f, 30.6f, EYE, 23.4f, 28.8f, 5.6f, 62).gameObject, false, false);
            director.Add("Bathroom (bathing side)", Fixed(game, "Bath cam 1", 9.7f, 20.7f, EYE + 0.35f, 3.6f, 23.7f, 4.3f, 74).gameObject, false, false);
            director.Add("Bathroom (clothes side)", Fixed(game, "Bath cam 2", 3.1f, 20.0f, EYE + 0.35f, 9.2f, 23.6f, 4.9f, 74).gameObject, false, false);
            director.Add("Mother's room", Fixed(game, "Mother cam", 3.2f, 18.8f, EYE + 0.2f, 11.6f, 12.2f, 5.4f, 72).gameObject, false, false);
            director.Add("Master bedroom", Fixed(game, "Master cam", 3.2f, 25.9f, EYE + 0.2f, 10.8f, 33.2f, 5.2f, 72).gameObject, false, false);
            director.Add("Hall (towards sofa and main door)", Fixed(game, "Hall cam 2", 14.4f, 26.6f, EYE + 0.2f, 21.5f, 13, 5.6f, 68).gameObject, false, false);
            director.Add("Front elevation", Fixed(game, "Elevation cam", 52, 17.5f, 6.5f, 24, 19.5f, 7.8f, 42).gameObject, false, false);
            director.Add("Stairs and north door", Fixed(game, "Stair cam", 29, -5, 9, 11, 8, 5.5f, 55).gameObject, false, false);
            director.startIndex = 0;
        }

        // Can a person really get there? Fills the floor from the main door with a 1.7 m tall, 45 cm wide person, all doors open, and checks every place that matters.
        static void CheckReach()
        {
            var house = GameObject.Find("IndirammaHouse").transform; var ds = house.GetComponentsInChildren<Door>(); foreach (var d in ds) d.transform.localRotation = Quaternion.Euler(0, d.openAngle, 0);
            Physics.SyncTransforms();
            const float step = 0.2f; const float r = 0.225f; int nx = Mathf.CeilToInt(22.5f / step), ny = Mathf.CeilToInt(27f / step); var seen = new bool[nx, ny]; var q = new System.Collections.Generic.Queue<Vector2Int>();
            bool Free(int i, int j) { var a = P(2 + i * step, 9 + j * step, PLINTH + 0.35f); return !Physics.CheckCapsule(a + Vector3.up * r, a + Vector3.up * (1.6f - r), r); }
            var s0 = new Vector2Int(Mathf.RoundToInt((22.4f - 2) / step), Mathf.RoundToInt((12.7f - 9) / step)); q.Enqueue(s0); seen[s0.x, s0.y] = true;
            while (q.Count > 0) { var c = q.Dequeue(); foreach (var o in new[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right }) { var n = c + o; if (n.x < 0 || n.y < 0 || n.x >= nx || n.y >= ny || seen[n.x, n.y] || !Free(n.x, n.y)) continue; seen[n.x, n.y] = true; q.Enqueue(n); } }
            foreach (var (name, x, y) in new[] { ("hall", 16.5f, 12.5f), ("sofa", 20.0f, 24.2f), ("hand wash", 15.9f, 26.3f), ("kitchen", 18.5f, 31.2f), ("puja", 20.6f, 29.1f), ("stove", 20.6f, 32.0f), ("sink", 19.4f, 32.4f), ("back door", 15.7f, 34.2f), ("fridge", 17.2f, 29.0f),
                ("passage", 11.9f, 21.3f), ("mother door", 11.9f, 18.2f), ("mother wardrobe", 10.5f, 13.0f), ("mother window side", 4.5f, 17.4f), ("master door", 11.9f, 26.8f), ("master wardrobe", 10.4f, 31.0f), ("master window seat", 7.7f, 32.9f), ("bath door", 9.0f, 21.2f), ("WC front", 7.4f, 21.9f), ("mirror", 8.0f, 20.9f), ("clothes unit", 8.6f, 22.4f), ("shower", 4.4f, 22.3f) })
            {
                int i = Mathf.RoundToInt((x - 2) / step), j = Mathf.RoundToInt((y - 9) / step); bool ok = false; for (int a = -1; a <= 1; a++) for (int b = -1; b <= 1; b++) ok |= seen[i + a, j + b];
                if (ok) Debug.Log("[REACH] ok " + name); else Debug.LogWarning("[REACH] BLOCKED " + name);
            }
            foreach (var d in ds) d.transform.localRotation = Quaternion.identity; Physics.SyncTransforms();
        }

        // both houses go into the app: it starts in Scene F, the signboard at the gate and the menu lead to Scene E and back
        static void UseBothScenes()
        {
            var list = new System.Collections.Generic.List<EditorBuildSettingsScene>(); foreach (var s in AppScenes()) list.Add(new EditorBuildSettingsScene(s, true)); EditorBuildSettings.scenes = list.ToArray();
        }
        static string[] AppScenes() => System.Array.FindAll(new[] { SCENE_F, SCENE_E }, System.IO.File.Exists);
    }
}
