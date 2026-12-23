// DESIGN-1 (scene E) – "Indiramma House Plan Model 19": plinth 26'9" x 22'3" (~595 sq ft), slab 32'9" x 22'9" (~745 sq ft).
// Menu: Indiramma > Design-1 > Build, Save and Render All Views  -> Assets/House/IndirammaHouse_E.unity
// Changed from the drawing on request: bathroom 7'6" x 4'6" (was 6'0" x 4'0"), so the wall between bedrooms and hall stands 8" further east;
// no window above a bed (mother's window is beside her bed); no window opposite the TV (the hall has a north window instead).
// The drawing has EAST at the top and NORTH on the left; it already matches the plot, so nothing is turned or mirrored.
// Plan feet, x = east, y = south. Outer wall faces x 2..24.25, y 9.25..36.
// Openings and furniture were scaled off the drawing. Not in the drawing, added because the floor is 2 ft above ground:
// steps and small platforms at the three outside doors; a WC (the drawing shows only a basin); columns under the north slab.
// Plot shown is 40' x 30'; ours is ~38' (N-S) x 32' (E-W), so the north strip is 9'3" instead of 11'3" and the east one 7'9" instead of 5'8".
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace IndirammaHouse
{
    public static partial class HouseBuilder
    {
        internal const string SCENE_E = DIR + "/IndirammaHouse_E.unity";

        [MenuItem("Indiramma/Design-1/Build, Save and Render All Views")]
        public static void BuildAndSaveE()
        {
            BuildSceneE(30, 256);
        }

        // the same in two separate runs of Unity (batch mode on a Mac with little memory): build, then light
        public static void BuildE1() => BuildSceneE(0, 0);
        public static void BuildE2() => BakeScene(SCENE_E, 30, 256);

        // quick look while designing: coarse light bake
        public static void DraftE() => BuildSceneE(14, 96);

        static void BuildSceneE(float texels, int samples)
        {
            finish = true;
            try
            {
                PlayerSettings.colorSpace = ColorSpace.Linear;
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                BuildE();
                CheckClearances("IndirammaPlan/clearance_report_E.txt"); CheckReach(reachBoth, reachE); CheckTv();
                EditorSceneManager.SaveScene(scene, SCENE_E);           // the light bake needs a saved scene
                BakePrepare(); NameBoards(true); NoFlicker();           // after the preparing: letters are not baked, they take their light from the probes
                EditorSceneManager.SaveScene(scene, SCENE_E); UseBothScenes(); TeluguList(); AssetDatabase.SaveAssets();
                if (samples == 0) return;
                BakeLight(texels, samples); EditorSceneManager.SaveScene(scene, SCENE_E);
                RenderAllViews("IndirammaPlan/renders_E");
                RenderDimensionPlan("IndirammaPlan/renders_E/dimension_plan.png", 19f, 19.2f);
                AssetDatabase.SaveAssets();
            }
            finally { finish = false; }
        }

        // places that must be reachable on foot (CheckReach)
        static readonly (string, float, float)[] reachBoth = { ("hall", 16.5f, 12.5f), ("sofa", 20.0f, 21.6f), ("fridge", 20.5f, 26.2f), ("TV", 16.0f, 16.5f), ("kitchen", 20.0f, 31.2f), ("sink", 20.2f, 29.2f), ("stove", 20.2f, 33.6f), ("back door", 20.0f, 34.6f), ("puja room", 15.5f, 30.2f) };
        static readonly (string, float, float)[] reachE = { ("puja altar", 15.5f, 32.8f), ("passage", 12.0f, 22.6f), ("mother door", 12.0f, 18.4f), ("mother wardrobe", 6.4f, 17.0f), ("mother window side", 5.4f, 17.0f), ("master door", 12.0f, 26.8f), ("master wardrobe", 11.5f, 32.2f), ("master window seat", 8.4f, 32.4f),
            ("bath door", 9.3f, 21.8f), ("basin", 9.2f, 22.5f), ("WC front", 7.2f, 21.7f), ("shower", 4.3f, 22.4f) };

        // sizes outside and every opening, in Telugu, the same way for both designs
        static void LabelsOutside(Transform lab, Opening[] n, Opening[] s, Opening[] w, Opening[] e)
        {
            const float X1 = 2, X2 = 24.25f, Y1 = 9.25f, Y2 = 36, h = WALL_H + 0.2f; const string white = "#FFFFFF";
            TeDimH(lab, X1, X2, 1.5f, 1.7f, white); TeDimV(lab, 0.75f, Y1, Y2, 1.7f, "", white); TeDimV(lab, 30.2f, Y1 - 6, Y2, 1.7f, "స్లాబ్ ", white);
            string Size(Opening o, string door = "తలుపు ") => (o.glass ? "కిటికీ " : door) + FtIn(o.b - o.a);
            foreach (var o in n) TeLabel(lab, Size(o), (o.a + o.b) / 2, Y1 - 0.6f, 1.3f, h, 0, white); foreach (var o in s) TeLabel(lab, Size(o), (o.a + o.b) / 2, Y2 + 0.6f, 1.3f, h, 0, white);
            foreach (var o in w) TeLabel(lab, Size(o), X1 - 0.4f, (o.a + o.b) / 2, 1.2f, h, -90, white); foreach (var o in e) TeLabel(lab, Size(o, "ముఖద్వారం "), X2 + 0.75f, (o.a + o.b) / 2, 1.4f, h, -90, white);
            TeLabel(lab, "మెట్లు", 9.7f, 4.8f, 1.6f, WALL_H, 0, white); TeLabel(lab, "పైన స్లాబ్ 6'0\"", 16.2f, 4.2f, 1.1f, WALL_H, 0, white); TeLabel(lab, "ఉత్తరం ↑", 27, 1.2f, 1.7f, 0.6f, 0, white); TeLabel(lab, "దారి", 38, 3.5f, 1.6f, 0.1f);
        }

        public static void BuildE()
        {
            var old = GameObject.Find("IndirammaHouse");
            if (old) Object.DestroyImmediate(old);
            root = new GameObject("IndirammaHouse").transform;
            MakeMaterials();
            Mat("dim", "#C01818", 0f);
            meshes.Clear(); FinishMaterialsE();
            BuildSite();
            // the shared tulsi and tree spots are taken by this house: move them to the east garden
            var site = root.Find("Site");
            site.Find("Tulsi kota").position += P(5, 15.5f, 0); Object.DestroyImmediate(site.Find("Tulsi plant").gameObject);
            // land out to the horizon
            Box(site, "Far land W", -1500, -1500, -80, 1500, -0.7f, -0.35f, "redsoil"); Box(site, "Far land E", 120, -1500, 1500, 1500, -0.7f, -0.35f, "redsoil");
            Box(site, "Far land N", -80, -1500, 120, -80, -0.7f, -0.35f, "redsoil"); Box(site, "Far land S", -80, 120, 120, 1500, -0.7f, -0.35f, "redsoil");
            Object.DestroyImmediate(site.Find("Neem trunk").gameObject);                 // real plants are added with the elevation
            Object.DestroyImmediate(site.Find("Neem canopy").GetComponent<Renderer>());  // empty object kept: the plan renderer looks for it
            Box(site, "Walkway to doors", 21.8f, 5.3f, 27.7f, 9.2f, 0, 0.05f, "path");

            const float X1 = 2, X2 = 24.25f, Y1 = 9.25f, Y2 = 36;                      // outer faces
            const float W = X1 + 0.375f, E = X2 - 0.375f, N = Y1 + 0.375f, S = Y2 - 0.375f;
            const float xi1 = X1 + 0.75f, xi2 = X2 - 0.75f, yi1 = Y1 + 0.75f, yi2 = Y2 - 0.75f; // inner faces
            const float t = 0.1875f;
            const float xM = 13.6f;      // bedrooms | hall & puja
            const float yC = 20.1875f;   // mother's room | bathroom & passage
            const float yM = 25.0625f;   // bathroom & passage | master
            const float xT = 10.4375f;   // bathroom | passage
            const float xG = 5.82f;      // glass between shower and dry side: shower 3'0" x 4'6"
            const float yK = 27.5875f;   // hall | kitchen & puja
            const float xK = 17.475f;    // kitchen | puja
            const float SX = 14.45f;     // stair starts / slab strip ends here
            float F0 = PLINTH;

            // ---------------- plinth, platforms, steps ----------------
            var fl = Group("Floors");
            Box(fl, "Plinth (red-oxide band)", X1, Y1, X2, Y2, 0, BASE, "redoxide");
            Box(fl, "East door platform", X2, 11, 27.8f, 14.5f, 0, PLINTH - 0.5f, "granite_grey");
            Box(fl, "East step 1", 24.5f, 9.2f, 27.6f, 10.1f, 0, 0.5f, "granite_grey");
            Box(fl, "East step 2", 24.5f, 10.1f, 27.6f, 11, 0, 1.0f, "granite_grey");
            Box(fl, "North door platform", 17.35f, 5.3f, 21.75f, Y1, 0, PLINTH - 0.5f, "granite_grey");
            Box(fl, "North step 1", 22.65f, 5.6f, 23.55f, Y1, 0, 0.5f, "granite_grey");
            Box(fl, "North step 2", 21.75f, 5.6f, 22.65f, Y1, 0, 1.0f, "granite_grey");
            Box(fl, "Kitchen door platform", 18.4f, Y2, 21.3f, 37.6f, 0, PLINTH - 0.5f, "granite_grey");
            Box(fl, "Kitchen step", 21.3f, Y2, 22.3f, 37.6f, 0, 0.75f, "granite_grey");
            Box(fl, "E Hall floor", xM, N, E, yK, BASE, PLINTH, "fl_hall");
            Box(fl, "E Kitchen floor", xK, yK, E, S, BASE, PLINTH, "fl_kitchen");
            Box(fl, "E Puja floor", xM, yK, xK, S, BASE, PLINTH, "fl_hall");
            Box(fl, "E Mother floor", W, N, xM, yC, BASE, PLINTH, "fl_bed");
            Box(fl, "E Bath dry floor", xG, yC, xT, yM, BASE, PLINTH - 0.06f, "fl_toilet"); Box(fl, "E Bath wet floor", W, yC, xG, yM, BASE, PLINTH - 0.12f, "fl_toilet");   // the shower lies 3/4" lower
            Box(fl, "E Passage floor", xT, yC, xM, yM, BASE, PLINTH, "fl_hall");
            Box(fl, "E Master bedroom floor", W, yM, xM, S, BASE, PLINTH, "fl_bed");

            // ---------------- walls ----------------
            var w = Group("Walls");
            Opening[] nOps = { Win(14.4f, 17.4f), Door(18.15f, 21) };                                      // hall: window (light from the side, never opposite the TV) and north door
            Opening[] sOps = { Win(6.2f, 9.3f, 2.4f, DOOR_H), Win(14.24f, 16.84f, 5f, DOOR_H), Door(18.66f, 21.25f) };   // master window seat, puja (high, above the mandir), kitchen door
            Opening[] wOps = { Win(15.35f, 18.02f), Win(21.4f, 23.85f, 5.5f, DOOR_H) };                      // mother (beside the bed, not above it), bathroom
            Opening[] eOps = { Door(11.2f, 14.2f), Win(28.4f, 32.35f, 3.5f, DOOR_H) };                     // main door, kitchen
            BandH(w, "N skin", Y1, Y1 + 0.15f, X1, X2, "ext_paint", false, nOps);
            BandH(w, "S skin", Y2 - 0.15f, Y2, X1, X2, "ext_paint", false, sOps);
            BandV(w, "W skin", X1, X1 + 0.15f, Y1 + 0.15f, Y2 - 0.15f, "ext_paint", false, wOps);
            BandV(w, "E skin", X2 - 0.15f, X2, Y1 + 0.15f, Y2 - 0.15f, "ext_paint", false, eOps);
            BandH(w, "N wall", Y1 + 0.15f, yi1, X1 + 0.15f, X2 - 0.15f, "int_paint", true, nOps);
            BandH(w, "S wall", yi2, Y2 - 0.15f, X1 + 0.15f, X2 - 0.15f, "int_paint", true, sOps);
            BandV(w, "W wall", X1 + 0.15f, xi1, yi1, yi2, "int_paint", true, wOps);
            BandV(w, "E wall", xi2, X2 - 0.15f, yi1, yi2, "int_paint", true, eOps);

            BandV(w, "Bedrooms | Hall & Puja", xM - t, xM + t, yi1, yi2, "int_paint", false, new Opening(yC + t, yM - t, 0, 8.8f, false)); // hall -> passage
            BandH(w, "Mother | Bath & Passage", yC - t, yC + t, xi1, xM - t, "int_paint", false, Door(10.77f, 13.27f));
            BandH(w, "Bath & Passage | Master", yM - t, yM + t, xi1, xM - t, "int_paint", false, Door(10.77f, 13.27f));
            BandV(w, "Bath | Passage", xT - t, xT + t, yC + t, yM - t, "int_paint", false, Door(20.55f, 22.9f));
            BandH(w, "Hall | Kitchen & Puja", yK - t, yK + t, xM + t, xi2, "int_paint", false, Door(14.29f, 16.79f), Door(18.66f, 21.25f)); // puja door, open kitchen entry
            BandV(w, "Kitchen | Puja", xK - t, xK + t, yK + t, yi2, "int_paint", false);

            // ---------------- doors (press E) ----------------
            var d = Group("Doors");
            LeafV(d, "Main door (left)", E, 11.2f, 12.7f, 90, "teak"); LeafV(d, "Main door (right)", E, 14.2f, 12.7f, -90, "teak");
            LeafH(d, "North door (left)", N, 18.15f, 19.575f, 90, "teak"); LeafH(d, "North door (right)", N, 21, 19.575f, -90, "teak");
            LeafH(d, "Kitchen door (left)", S, 18.66f, 19.95f, -90, "teak"); LeafH(d, "Kitchen door (right)", S, 21.25f, 19.95f, 90, "teak");
            LeafH(d, "Puja door (left)", yK, 14.29f, 15.54f, 90, "teak"); LeafH(d, "Puja door (right)", yK, 16.79f, 15.54f, -90, "teak");
            LeafH(d, "Mother's room door", yC, 13.27f, 10.77f, 90, "laminate");
            LeafH(d, "Master bedroom door", yM, 13.27f, 10.77f, -90, "laminate");
            LeafV(d, "Bathroom door", xT, 20.55f, 22.9f, 90, "pvc");            // opens inwards and lies flat on the north wall, so the small passage stays free

            // ---------------- cupboards, furniture, finishes ----------------
            var f = Group("Furniture");
            FurnishE(w, f);
            var lt = Group("Lights & fans");

            // ---------------- roof: 32'9" x 22'9" overall = house + 6" east + 6'0" north (the stair rises through its west part) ----------------
            var roof = Group("Roof");
            Box(roof, "RCC slab over house (+6\" east)", X1, Y1, X2 + 0.5f, Y2, TOP, TOP + SLAB, "concrete");
            Box(roof, "6'0\" wide slab, north side", SX, Y1 - 6, X2 + 0.5f, Y1, TOP, TOP + SLAB, "concrete");
            Box(roof, "Ceiling plaster (white)", W, N, E, S, TOP - 0.04f, TOP, "ceiling_white", false);
            Box(roof, "Porch ceiling (white)", SX, Y1 - 6, X2 + 0.5f, Y1, TOP - 0.04f, TOP, "ceiling_white", false);
            Box(roof, "Portico column E", 24.05f, 3.3f, 24.65f, 3.9f, 0, TOP, "ext_paint");
            Box(roof, "Portico column W", 17.65f, 3.3f, 18.25f, 3.9f, 0, TOP, "ext_paint");
            LightsE(roof, lt);
            ElevationE(roof, X1, Y1, X2, Y2, SX);

            // ---------------- dog-leg stair on the north: up going west, turn, up going east onto the slab ----------------
            var stair = Group("Staircase");
            const int half = 11; const float land = 5.05f; const float tread = (SX - land) / (half - 1);
            float rise = (TOP + SLAB) / (2 * half);                                    // 6.8" rise, 11.3" tread
            for (int i = 0; i < half - 1; i++)
            {
                Box(stair, $"Flight 1 step {i + 1}", SX - tread * (i + 1), Y1 - 6, SX - tread * i, Y1 - 3, 0, (i + 1) * rise, "granite_grey");
                Box(stair, $"Flight 2 step {i + 1}", land + tread * i, Y1 - 3, land + tread * (i + 1), Y1, (half + i) * rise - 0.6f, (half + i + 1) * rise, "granite_grey");
            }
            Box(stair, "Mid landing", X1, Y1 - 6, land, Y1, half * rise - 0.5f, half * rise, "granite_grey");
            Box(stair, "Landing support wall", X1, Y1 - 6, X1 + 0.4f, Y1, 0, half * rise - 0.5f, "ext_paint");

            // ---------------- room names + dimensions (computed from the wall positions) ----------------
            var lab = Group("Labels");
            TeRoom(lab, "హాలు", xM + t, yi1, xi2, yK - t, 1.6f); TeRoom(lab, "వంటగది", xK + t, yK + t, xi2, yi2, 1.1f); TeRoom(lab, "పూజ గది", xM + t, yK + t, xK - t, yi2, 0.9f);
            TeRoom(lab, "అమ్మ గది", xi1, yi1, xM - t, yC - t, 1.5f); TeRoom(lab, "పెద్ద పడకగది", xi1, yM + t, xM - t, yi2, 1.5f); TeRoom(lab, "స్నానాల గది", xi1, yC + t, xT - t, yM - t, 1.1f, "#FFFFFF", "#FFFFFF");
            LabelsOutside(lab, nOps, sOps, wOps, eOps); PlacesE();
            lab.gameObject.SetActive(false);

            SunAndSky();
            RenderSettings.sun.intensity = 1.3f; RenderSettings.sun.lightmapBakeType = LightmapBakeType.Mixed; RenderSettings.sun.shadowCustomResolution = 4096; FinishSky(RenderSettings.sun); Look(0f);
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.ExponentialSquared; RenderSettings.fogDensity = 0.0016f; RenderSettings.fogColor = new Color(0.80f, 0.84f, 0.89f);
            RoomProbes(new Vector4(xM + t, yi1, xi2, yK - t), new Vector4(xK + t, yK + t, xi2, yi2), new Vector4(xM + t, yK + t, xK - t, yi2), new Vector4(xi1, yi1, xM - t, yC - t), new Vector4(xi1, yM + t, xM - t, yi2), new Vector4(xi1, yC + t, xT - t, yM - t), new Vector4(xT + t, yC + t, xM - t, yM - t));

            var director = MakeGame(roof, lab, P(14, 20, 5));
            var game = director.gameObject;
            director.Add("Hall (from main door)", Fixed(game, "Hall cam", 21.6f, 10.4f, EYE + 0.2f, 16, 24, 5.6f, 68).gameObject, false, false);
            director.Add("Kitchen", Fixed(game, "Kitchen cam", 19.4f, 28.1f, EYE + 0.2f, 22, 34.5f, 5.3f, 72).gameObject, false, false);
            director.Add("Master bedroom", Fixed(game, "Master cam", 13.0f, 25.6f, EYE + 0.2f, 5, 32.7f, 5, 72).gameObject, false, false);
            director.Add("Mother's room", Fixed(game, "Mother cam", 13.0f, 10.4f, EYE + 0.2f, 5, 16.6f, 5, 72).gameObject, false, false);
            director.Add("Hall (towards sofa and main door)", Fixed(game, "Hall cam 2", 14.4f, 26.6f, EYE + 0.2f, 20.6f, 13, 5.6f, 68).gameObject, false, false);
            director.Add("Puja room", Fixed(game, "Puja cam", 15.54f, 27.9f, EYE, 15.54f, 35, 5.6f, 62).gameObject, false, false);
            director.Add("Bathroom", Fixed(game, "Bath cam 1", 9.9f, 20.75f, EYE + 0.35f, 5.4f, 23.7f, 4.5f, 78).gameObject, false, false);
            director.Add("Bathroom (bathing side)", Fixed(game, "Bath cam 2", 8.7f, 21.9f, EYE + 0.2f, 3.0f, 22.75f, 5.2f, 76).gameObject, false, false);
            director.Add("Front elevation", Fixed(game, "Elevation cam", 52, 17.5f, 6.5f, 24, 19.5f, 7.8f, 42).gameObject, false, false);
            director.Add("Stairs and north door", Fixed(game, "Stair cam", 29, -5, 9, 11, 8, 5.5f, 55).gameObject, false, false);
            director.startIndex = 0;
        }

        // one door leaf in a N-S wall, hinged at y = hinge and reaching to y = tip. Hinge on the north: +90 swings west. Hinge on the south: -90 swings west.
        static void LeafV(Transform p, string name, float x, float hinge, float tip, float angle, string mat)
        {
            float s = Mathf.Sign(tip - hinge);
            Leaf(p, name, P(x, hinge + 0.05f * s, PLINTH), angle, mat, x - 0.06f, hinge + 0.08f * s, x + 0.06f, tip - 0.008f * s,
                 x - 0.18f, tip - 0.4f * s, x + 0.18f, tip - 0.25f * s);
        }

        // same in an E-W wall. Hinge on the west: +90 swings south. Hinge on the east: -90 swings south.
        static void LeafH(Transform p, string name, float y, float hinge, float tip, float angle, string mat)
        {
            float s = Mathf.Sign(tip - hinge);
            Leaf(p, name, P(hinge + 0.05f * s, y, PLINTH), angle, mat, hinge + 0.08f * s, y - 0.06f, tip - 0.008f * s, y + 0.06f,
                 tip - 0.4f * s, y - 0.18f, tip - 0.25f * s, y + 0.18f);
        }

        static void Leaf(Transform p, string name, Vector3 pivot, float angle, string mat, float x1, float y1, float x2, float y2, float hx1, float hy1, float hx2, float hy2)
        {
            var hinge = new GameObject(name); hinge.transform.SetParent(p, false); hinge.transform.position = pivot;
            Box(p, name + " leaf", x1, y1, x2, y2, PLINTH + 0.03f, PLINTH + DOOR_H - 0.05f, mats.ContainsKey("door_" + mat) ? "door_" + mat : mat).transform.SetParent(hinge.transform, true);
            if (mats.ContainsKey("handle_gold"))   // slim metal inlays, like the door in the reference photo
                foreach (var h in new[] { 1.2f, 2.4f, 4.6f, 5.8f })
                {
                    bool ns = Mathf.Abs(x2 - x1) < 0.2f; const float o = 0.004f;
                    Box(p, name + " inlay", ns ? x1 - o : x1, ns ? y1 : y1 - o, ns ? x2 + o : x2, ns ? y2 : y2 + o, PLINTH + h, PLINTH + h + 0.03f, "handle_gold", false).transform.SetParent(hinge.transform, true);
                }
            Box(p, name + " handle", hx1, hy1, hx2, hy2, PLINTH + 3.3f, PLINTH + 3.5f, "steel", false).transform.SetParent(hinge.transform, true);
            var door = hinge.AddComponent<Door>(); door.openAngle = angle; door.label = name;
        }
    }
}
