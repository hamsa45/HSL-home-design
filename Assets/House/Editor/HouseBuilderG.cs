// DESIGN-3 (scene G). 20' x 30' outside = 600 sq ft, slab 735 sq ft (house + porch over the main door + stair).
//   - both bedrooms 10'0" x 10'0" inside, one behind the other on the west side, the bathroom between them
//   - the hall runs along the east side (8'1.5" x 16'3") and opens to the west between the bedrooms, where it is 13'7" wide; no beam or step in the floor
//   - dining place beside the kitchen; the kitchen (8'1.5" x 8'0") is open to the hall and has an L-shaped platform; the cook faces east
//   - puja room of its own in the north-east (Kedareswara Vratham: never where non-veg food is cooked); you pray facing east
//   - no window above a bed, no window opposite the TV
//   - the stair stands in front of the kitchen at the south-east: a 30 ft long house leaves no room for it in the north
// Plan axes as in HouseBuilder.cs: x = east, y = south, feet.
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace IndirammaHouse
{
    public static partial class HouseBuilder
    {
        internal const string SCENE_G = DIR + "/IndirammaHouse_G.unity";

        [MenuItem("Indiramma/Design-3/Build, Save and Render All Views")]
        public static void BuildAndSaveG() => BuildSceneG(30, 256);

        // the same in separate runs of Unity (batch mode on a Mac with little memory): build, then light
        public static void BuildG1() => BuildSceneG(0, 0);
        public static void BuildG2() => BakeScene(SCENE_G, 30, 256);
        public static void DraftG2() => BakeScene(SCENE_G, 12, 64);   // coarse light, while designing

        static void BuildSceneG(float texels, int samples)
        {
            finish = true; sceneTag = "_G";
            try
            {
                PlayerSettings.colorSpace = ColorSpace.Linear;
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                BuildG(); TeluguList();
                CheckClearances("IndirammaPlan/clearance_report_G.txt"); CheckReach(new Vector2(20.4f, 16.8f), 4, 30, reachG); CheckTv(TV_WALL_G, TV_MID_G, SOFA_G, 19.75f, 24.9f);
                EditorSceneManager.SaveScene(scene, SCENE_G);           // the light bake needs a saved scene
                BakePrepare(); NameBoards(true); SignsG(); NoFlicker();              // after the preparing: letters are not baked, they take their light from the probes
                EditorSceneManager.SaveScene(scene, SCENE_G); UseAllScenes(); AssetDatabase.SaveAssets();
                if (samples == 0) return;
                BakeLight(texels, samples); EditorSceneManager.SaveScene(scene, SCENE_G);
                RenderAllViews("IndirammaPlan/renders_G");
                RenderDimensionPlan("IndirammaPlan/renders_G/dimension_plan.png", 19f, 19.2f);
                AssetDatabase.SaveAssets();
            }
            finally { finish = false; sceneTag = ""; }
        }

        public static void BuildG()
        {
            root = new GameObject("IndirammaHouse").transform;
            MakeMaterials(); Mat("dim", "#C01818", 0f);
            meshes.Clear(); FinishMaterialsE(); FinishMaterialsG();
            BuildSite();
            var site = root.Find("Site");      // the tulsi stays where BuildSite puts it: in the open north-east, seen from the gate
            Object.DestroyImmediate(site.Find("Tulsi plant").gameObject);
            Box(site, "Far land W", -1500, -1500, -80, 1500, -0.7f, -0.35f, "redsoil"); Box(site, "Far land E", 120, -1500, 1500, 1500, -0.7f, -0.35f, "redsoil");
            Box(site, "Far land N", -80, -1500, 120, -80, -0.7f, -0.35f, "redsoil"); Box(site, "Far land S", -80, 120, 120, 1500, -0.7f, -0.35f, "redsoil");
            Object.DestroyImmediate(site.Find("Neem trunk").gameObject);
            Object.DestroyImmediate(site.Find("Neem canopy").GetComponent<Renderer>());  // empty object kept: the plan renderer looks for it
            Box(site, "Walkway to doors", 23.2f, 9.2f, 27.6f, 13.0f, 0, 0.05f, "path"); Box(site, "Walkway to the stair", 27.6f, 7.7f, 31.0f, 21.5f, 0, 0.05f, "path"); Box(site, "Walkway to the stair", 25.0f, 18.8f, 27.6f, 21.5f, 0, 0.05f, "path");

            const float X1 = 2, X2 = 22, Y1 = 4, Y2 = 34;                              // outer faces
            const float W = X1 + 0.375f, E = X2 - 0.375f, N = Y1 + 0.375f, S = Y2 - 0.375f;
            const float xi1 = X1 + 0.75f, xi2 = X2 - 0.75f, yi1 = Y1 + 0.75f, yi2 = Y2 - 0.75f; // inner faces
            const float t = 0.1875f;
            const float xM = 12.9375f;   // bedrooms | puja, hall, kitchen
            const float yA = 14.9375f;   // mother's room | bathroom & passage
            const float yB = 23.0625f;   // bathroom & passage | master
            const float xT = 7.4375f;    // bathroom | passage
            const float yP = 8.4375f;    // puja | hall
            const float yK = 25.0625f;   // hall | kitchen
            const float yG = 18.195f;    // glass between shower and dry side: shower 3'0" x 4'6"
            const float XS = X2 + 6, YP = 11.55f, YS = 21.55f;      // porch: east edge, north edge; where the stair starts

            // ---------------- plinth, platforms, steps ----------------
            var fl = Group("Floors");
            Box(fl, "Plinth (red-oxide band)", X1, Y1, X2, Y2, 0, BASE, "redoxide");
            Box(fl, "East door platform", X2, 14.8f, 27.2f, 18.8f, 0, PLINTH - 0.5f, "granite_grey");
            Box(fl, "East step 1", 23.2f, 13.0f, 27.0f, 13.9f, 0, 0.5f, "granite_grey"); Box(fl, "East step 2", 23.2f, 13.9f, 27.0f, 14.8f, 0, 1.0f, "granite_grey");
            Box(fl, "Kitchen door platform", 13.1f, Y2, 16.2f, 35.7f, 0, PLINTH - 0.5f, "granite_grey"); Box(fl, "Kitchen step", 16.2f, Y2, 17.2f, 35.7f, 0, 0.75f, "granite_grey");
            Box(fl, "G Hall floor", xM + t, yP + t, xi2, yK - t, BASE, PLINTH, "fl_hall_g"); Box(fl, "G Passage floor", xT + t, yA + t, xM + t, yB - t, BASE, PLINTH, "fl_hall_g");      // one floor without a joint
            Box(fl, "G Kitchen floor", xM + t, yK + t, xi2, yi2, BASE, PLINTH, "fl_kitchen_g"); Box(fl, "G Puja floor", xM + t, yi1, xi2, yP - t, BASE, PLINTH, "fl_puja_g");
            Box(fl, "G Mother floor", xi1, yi1, xM - t, yA - t, BASE, PLINTH, "fl_bed_g"); Box(fl, "G Master bedroom floor", xi1, yB + t, xM - t, yi2, BASE, PLINTH, "fl_bed_g");
            Box(fl, "G Bath wet floor", xi1, yA + t, xT - t, yG, BASE, PLINTH - 0.12f, "fl_toilet_g"); Box(fl, "G Bath dry floor", xi1, yG, xT - t, yB - t, BASE, PLINTH - 0.06f, "fl_toilet_g");

            // ---------------- walls ----------------
            var w = Group("Walls");
            Opening[] nOps = { Win(15.2f, 17.6f, 3.6f, DOOR_H) };                                                         // puja room: beside the people sitting there
            Opening[] sOps = { Win(6.2f, 9.3f, 2.4f, DOOR_H), Door(13.4f, 15.85f), Win(17.0f, 20.0f, 3.5f, DOOR_H) };      // master window seat, kitchen back door, kitchen
            Opening[] wOps = { Win(10.1f, 12.77f), Win(18.475f, 20.675f, 5.2f, DOOR_H) };                                 // mother (beside the bed, not above it), bathroom (above the WC, too high to look in)
            Opening[] eOps = { Door(15.3f, 18.3f), Win(19.3f, 21.9f) };                                                   // main door, dining place. No window further north: it would shine in the TV
            BandH(w, "N skin", Y1, Y1 + 0.15f, X1, X2, "ext_paint", false, nOps); BandH(w, "S skin", Y2 - 0.15f, Y2, X1, X2, "ext_paint", false, sOps);
            BandV(w, "W skin", X1, X1 + 0.15f, Y1 + 0.15f, Y2 - 0.15f, "ext_paint", false, wOps); BandV(w, "E skin", X2 - 0.15f, X2, Y1 + 0.15f, Y2 - 0.15f, "ext_paint", false, eOps);
            BandH(w, "N wall", Y1 + 0.15f, yi1, X1 + 0.15f, X2 - 0.15f, "int_paint", true, nOps); BandH(w, "S wall", yi2, Y2 - 0.15f, X1 + 0.15f, X2 - 0.15f, "int_paint", true, sOps);
            BandV(w, "W wall", X1 + 0.15f, xi1, yi1, yi2, "int_paint", true, wOps); BandV(w, "E wall", xi2, X2 - 0.15f, yi1, yi2, "int_paint", true, eOps);
            BandV(w, "Mother | Hall", xM - t, xM + t, yi1, yA + t, "int_paint", false); BandV(w, "Master | Hall & Kitchen", xM - t, xM + t, yB - t, yi2, "int_paint", false);
            Box(w, "Beam over the wide part of the hall", xM - t, yA + t, xM + t, yB - t, PLINTH + 9.0f, TOP, "int_paint");
            BandH(w, "Mother | Bath & Passage", yA - t, yA + t, xi1, xM - t, "int_paint", false, Door(10.11f, 12.61f)); BandH(w, "Bath & Passage | Master", yB - t, yB + t, xi1, xM - t, "int_paint", false, Door(10.11f, 12.61f));
            BandV(w, "Bath | Passage", xT - t, xT + t, yA + t, yB - t, "int_paint", false, Door(20.25f, 22.6f));          // not opposite the main door
            BandH(w, "Puja | Hall", yP - t, yP + t, xM + t, xi2, "int_paint", false, Door(14.85f, 17.65f)); BandH(w, "Hall | Kitchen", yK - t, yK + t, xM + t, xi2, "int_paint", false, Door(15.5f, 19.05f));

            // ---------------- doors (press E) ----------------
            var d = Group("Doors");
            LeafV(d, "Main door (left)", E, 15.3f, 16.8f, 90, "teak"); LeafV(d, "Main door (right)", E, 18.3f, 16.8f, -90, "teak");
            LeafH(d, "Kitchen door (left)", S, 13.4f, 14.625f, -90, "teak"); LeafH(d, "Kitchen door (right)", S, 15.85f, 14.625f, 90, "teak");
            LeafH(d, "Puja door (left)", yP, 14.85f, 16.25f, -90, "teak"); LeafH(d, "Puja door (right)", yP, 17.65f, 16.25f, 90, "teak");
            LeafH(d, "Mother's room door", yA, 12.61f, 10.11f, 90, "laminate"); LeafH(d, "Master bedroom door", yB, 12.61f, 10.11f, -90, "laminate");
            LeafV(d, "Bathroom door", xT, 22.6f, 20.25f, 90, "pvc");            // opens outwards and lies flat on the wall of the master bedroom: all floor inside stays free

            var f = Group("Furniture"); FurnishG(w, f);
            var lt = Group("Lights & fans");

            // ---------------- roof: slab over the house, porch slab over the main door, dog-leg stair in the south-east: up going south, turn, up going north onto the porch slab ----------------
            var roof = Group("Roof");
            Box(roof, "RCC slab over the house", X1, Y1, X2, Y2, TOP, TOP + SLAB, "concrete"); Box(roof, "Porch slab over the main door", X2, YP, XS, YS, TOP, TOP + SLAB, "concrete");
            Box(roof, "Ceiling plaster (white)", W, N, E, S, TOP - 0.04f, TOP, "ceiling_white", false); Box(roof, "Porch ceiling (white)", X2, YP, XS, YS, TOP - 0.04f, TOP, "ceiling_white", false);
            Box(roof, "Portico column N", XS - 0.65f, YP, XS - 0.05f, YP + 0.6f, 0, TOP, "ext_paint"); Box(roof, "Portico column S", XS - 0.65f, 18.0f, XS - 0.05f, 18.6f, 0, TOP, "ext_paint");      // 3 ft before the stair, so its first step stays free
            LightsG(roof, lt);
            ElevationG(roof, X1, Y1, X2, Y2, XS, YP, YS);
            var stair = Group("Staircase"); const int half = 11; const float land = 30.95f; const float tread = (land - YS) / (half - 1); float rise = (TOP + SLAB) / (2 * half);     // 6.8" rise, 11.3" tread
            for (int i = 0; i < half - 1; i++)
            {
                Box(stair, $"Flight 1 step {i + 1}", X2 + 3, YS + tread * i, XS, YS + tread * (i + 1), 0, (i + 1) * rise, "granite_grey");
                Box(stair, $"Flight 2 step {i + 1}", X2, land - tread * (i + 1), X2 + 3, land - tread * i, (half + i) * rise - 0.6f, (half + i + 1) * rise, "granite_grey");
            }
            Box(stair, "Mid landing", X2, land, XS, Y2, half * rise - 0.5f, half * rise, "granite_grey"); Box(stair, "Landing support wall", X2, Y2 - 0.4f, XS, Y2, 0, half * rise - 0.5f, "ext_paint");

            // ---------------- room names and sizes in Telugu (computed from the walls) ----------------
            var lab = Group("Labels");
            TeRoom(lab, "హాలు", xM + t, yP + t, xi2, yK - t, 1.5f); TeRoom(lab, "వంటగది", xM + t, yK + t, xi2, yi2, 1.3f); TeRoom(lab, "పూజ గది", xM + t, yi1, xi2, yP - t, 0.9f); TeRoom(lab, "నడవా", xT + t, yA + t, xM - t, yB - t, 1.0f);
            TeRoom(lab, "అమ్మ గది", xi1, yi1, xM - t, yA - t, 1.5f); TeRoom(lab, "పెద్ద పడకగది", xi1, yB + t, xM - t, yi2, 1.5f); TeRoom(lab, "స్నానాల గది", xi1, yA + t, xT - t, yB - t, 0.85f, "#FFFFFF", "#FFFFFF");
            {
                const float h = WALL_H + 0.2f; const string white = "#FFFFFF"; string Size(Opening o, string door = "తలుపు ") => (o.glass ? "కిటికీ " : door) + FtIn(o.b - o.a);
                TeDimH(lab, X1, X2, 1.9f, 1.7f, white); TeDimV(lab, 30.2f, Y1, Y2, 1.7f, "", white);
                foreach (var o in nOps) TeLabel(lab, Size(o), (o.a + o.b) / 2, Y1 - 0.6f, 1.3f, h, 0, white); foreach (var o in sOps) TeLabel(lab, Size(o), (o.a + o.b) / 2, Y2 + 0.6f, 1.3f, h, 0, white);
                foreach (var o in wOps) TeLabel(lab, Size(o), X1 - 0.4f, (o.a + o.b) / 2, 1.2f, h, -90, white); foreach (var o in eOps) TeLabel(lab, Size(o, "ముఖద్వారం "), X2 + 0.75f, (o.a + o.b) / 2, 1.4f, h, -90, white);
                TeLabel(lab, "మెట్లు", 25, 27, 1.6f, WALL_H, 0, white); TeLabel(lab, "ఉత్తరం ↑", 27, 1.2f, 1.7f, 0.6f, 0, white); TeLabel(lab, "దారి", 38, 3.5f, 1.6f, 0.1f);
            }
            lab.gameObject.SetActive(false);

            SunAndSky();
            RenderSettings.sun.intensity = 1.3f; RenderSettings.sun.lightmapBakeType = LightmapBakeType.Mixed; RenderSettings.sun.shadowCustomResolution = 4096; FinishSky(RenderSettings.sun); Look(0f);
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.ExponentialSquared; RenderSettings.fogDensity = 0.0016f; RenderSettings.fogColor = new Color(0.80f, 0.84f, 0.89f);
            RoomProbes(new Vector4(xM + t, yP + t, xi2, yK - t), new Vector4(xT + t, yA + t, xM + t, yB - t), new Vector4(xM + t, yK + t, xi2, yi2), new Vector4(xM + t, yi1, xi2, yP - t), new Vector4(xi1, yi1, xM - t, yA - t), new Vector4(xi1, yB + t, xM - t, yi2), new Vector4(xi1, yA + t, xT - t, yB - t));

            // ---------------- where the phone menu "Go to" puts you ----------------
            var g = Group("Places");
            void Place(string name, float x, float y, float h, float yaw) { var p = new GameObject(name).transform; p.SetParent(g, false); p.SetPositionAndRotation(P(x, y, h), Quaternion.Euler(0, yaw, 0)); }
            Place("Gate", 34.5f, 3.5f, 0.1f, -125); Place("Hall", 14.0f, 21.6f, PLINTH + 0.1f, 28); Place("Kitchen", 16.7f, 26.3f, PLINTH + 0.1f, 155); Place("Puja room", 14.0f, 6.7f, PLINTH + 0.1f, 92);
            Place("Mother's room", 11.4f, 6.05f, PLINTH + 0.1f, 235); Place("Master bedroom", 11.4f, 24.5f, PLINTH + 0.1f, 218); Place("Bathroom", 6.1f, 21.6f, PLINTH + 0.1f, 340); Place("Roof", 17, 13, TOP + SLAB + 0.1f, 120);

            var director = MakeGame(roof, lab, P(13.5f, 19, 5)); var game = director.gameObject;
            director.Add("Hall (from main door)", Fixed(game, "Hall cam", 16.6f, 24.6f, EYE + 0.2f, 15.7f, 11, 5.5f, 70).gameObject, false, false);
            director.Add("Kitchen", Fixed(game, "Kitchen cam", 16.6f, 24.75f, EYE + 0.2f, 17.9f, 32.2f, 5.2f, 72).gameObject, false, false);
            director.Add("Puja room", Fixed(game, "Puja cam", 13.5f, 7.6f, EYE + 0.1f, 20.2f, 6.1f, 6.0f, 74).gameObject, false, false);
            director.Add("Bathroom", Fixed(game, "Bath cam 1", 6.3f, 22.55f, EYE + 0.35f, 4.2f, 17.6f, 4.4f, 80).gameObject, false, false);
            director.Add("Bathroom (bathing side)", Fixed(game, "Bath cam 2", 5.7f, 21.1f, EYE + 0.2f, 4.7f, 15.3f, 5.2f, 76).gameObject, false, false);
            director.Add("Mother's room", Fixed(game, "Mother cam", 12.35f, 5.15f, EYE + 0.2f, 4.6f, 11.35f, 5, 74).gameObject, false, false);
            director.Add("Master bedroom", Fixed(game, "Master cam", 12.35f, 23.6f, EYE + 0.2f, 4.6f, 30.7f, 5, 74).gameObject, false, false);
            director.Add("Hall (towards sofa and main door)", Fixed(game, "Hall cam 2", 16.2f, 8.85f, EYE + 0.2f, 16.3f, 22, 5.3f, 72).gameObject, false, false);
            director.Add("Front elevation", Fixed(game, "Elevation cam", 52, 16.5f, 6.5f, 24, 18.8f, 7.8f, 42).gameObject, false, false);
            director.Add("Stairs", Fixed(game, "Stair cam", 43, 9, 9.5f, 24.5f, 23, 5.8f, 52).gameObject, false, false);
            director.startIndex = 0;
        }

        // places that must be reachable on foot from the main door (CheckReach)
        static readonly (string, float, float)[] reachG = { ("hall", 15.4f, 17.0f), ("between sofa and TV", 15.4f, 11.6f), ("puja door", 16.2f, 9.6f), ("mandir", 18.6f, 6.5f), ("dining chair W", 16.8f, 21.7f), ("dining chair S", 17.6f, 24.2f), ("kitchen", 17.0f, 27.0f), ("sink", 18.5f, 26.8f), ("stove", 18.5f, 29.9f),
            ("kitchen window", 18.0f, 30.4f), ("fridge", 16.5f, 26.4f), ("store cupboard", 15.6f, 29.0f), ("back door", 14.6f, 31.9f), ("passage", 10.6f, 19.0f), ("mother door", 11.3f, 13.4f), ("mother wardrobe", 5.8f, 11.75f), ("mother window side", 5.0f, 11.75f), ("master door", 11.3f, 24.4f), ("master wardrobe", 11.0f, 30.3f), ("master window seat", 8.4f, 30.4f),
            ("bath door", 6.3f, 21.4f), ("basin", 5.2f, 21.6f), ("WC front", 6.2f, 19.5f), ("shower", 5.2f, 16.7f) };
    }
}
