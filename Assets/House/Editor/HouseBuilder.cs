// Shared building blocks for the Indiramma Illu 2 BHK: site, walls, doors, furniture, player, cameras, materials, checks and pictures.
// The houses are in HouseBuilderE.cs (menu Indiramma > Design-1), HouseBuilderF.cs (Design-2) and HouseBuilderG.cs (Design-3), the finishes in HouseBuilderFinishE.cs, -F.cs and -G.cs.
//
// SCALE: 1 Unity unit = 1 metre. Every plan number below is in FEET and converted with FT = 0.3048,
// so a door 7 ft high is 2.13 m and the player (1.75 m tall, eyes at 1.6 m) sees it exactly as a person would.
// Plan axes (same as IndirammaPlan/floorplan.html): plan x = east (0 = west edge of your plot),
// plan y = south (0 = north edge of your plot).  Unity +X = east, +Z = north, +Y = up.
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace IndirammaHouse
{
    public static partial class HouseBuilder
    {
        public const float FT = 0.3048f;
        const float PLINTH = 2f;       // finished floor level above ground (ft)
        const float BASE = PLINTH - 0.2f;
        const float WALL_H = 10f;      // floor to slab soffit (ft)
        const float TOP = PLINTH + WALL_H;
        const float SLAB = 0.42f;      // 5" RCC slab
        const float DOOR_H = 7f;
        const float EYE = PLINTH + 5.25f; // standing eye height inside the house (5'3" above floor)
        const string DIR = "Assets/House";
        const string MAT_DIR = DIR + "/Materials";

        static readonly Dictionary<string, Material> mats = new Dictionary<string, Material>();
        static Transform root;
        static Texture2D tileTex;

        static Vector2 planMove; static bool planTurn;      // set only inside Placed(): furniture written for one design, used again in another place
        static Vector3 P(float x, float y, float h) { if (planTurn) (x, y) = (-y, x); return new Vector3((x + planMove.x) * FT, h * FT, -(y + planMove.y) * FT); }
        static Quaternion Turned => Quaternion.Euler(0, planTurn ? 90 : 0, 0);
        // everything built by 'make' moves by (dx, dy) feet; turn: first a quarter to the right seen from above, east becomes south and south becomes west
        static void Placed(float dx, float dy, bool turn, System.Action make) { planMove = new Vector2(dx, dy); planTurn = turn; try { make(); } finally { planMove = Vector2.zero; planTurn = false; } }

        struct Opening
        {
            public float a, b, sill, head; public bool glass;
            public Opening(float a, float b, float sill, float head, bool glass) { this.a = a; this.b = b; this.sill = sill; this.head = head; this.glass = glass; }
        }
        static Opening Door(float a, float b) => new Opening(a, b, 0, DOOR_H, false);
        static Opening Win(float a, float b, float sill = 3f, float head = DOOR_H) => new Opening(a, b, sill, head, true);

        [MenuItem("Indiramma/Check Clearances")]
        public static void CheckMenu() => CheckClearances("IndirammaPlan/clearance_report_E.txt");

        // ======================================================================= shared by every layout
        static void BuildSite()
        {
            // ---------------- site ----------------
            var site = Group("Site");
            Box(site, "Surroundings (red soil)", -80, -80, 120, 120, -0.7f, -0.35f, "redsoil");
            Box(site, "Your half (~32 x 38 ft)", 0, 0, 32, 38, -0.35f, 0, "plot");
            Box(site, "Brother's half", 32, 0, 42, 38, -0.35f, -0.05f, "redsoil_dry");
            Box(site, "Passage 5 ft (from path F)", 32, 1, 42, 6, -0.05f, 0.03f, "path");
            Box(site, "Path F", 42, 1, 70, 6, -0.35f, 0.03f, "path");
            Box(site, "Walkway gate -> steps", 27.6f, 1, 31.5f, 7.7f, 0, 0.06f, "path");
            Box(site, "Compound wall N", 0, -0.35f, 32, 0.35f, 0, 4, "ext_paint");
            Box(site, "Compound wall S", 0, 37.65f, 32, 38.35f, 0, 4, "ext_paint");
            Box(site, "Compound wall W", -0.35f, 0, 0.35f, 38, 0, 4, "ext_paint");
            Box(site, "Compound wall E (south part)", 31.65f, 6.4f, 32.35f, 38, 0, 4, "ext_paint");
            Box(site, "Compound coping N", -0.45f, -0.45f, 32.45f, 0.45f, 4, 4.25f, "redoxide");
            Box(site, "Compound coping S", -0.45f, 37.55f, 32.45f, 38.45f, 4, 4.25f, "redoxide");
            Box(site, "Compound coping W", -0.45f, 0, 0.45f, 38, 4, 4.25f, "redoxide");
            Box(site, "Compound coping E", 31.55f, 6.4f, 32.45f, 38, 4, 4.25f, "redoxide");
            Box(site, "Gate pillar N", 31.5f, 0.2f, 32.5f, 1.2f, 0, 5, "ext_paint");
            Box(site, "Gate pillar S", 31.5f, 5.6f, 32.5f, 6.6f, 0, 5, "ext_paint");
            // Tulsi kota (holy basil pedestal) in the open north-east, as is customary
            Box(site, "Tulsi kota", 23, 3, 25, 5, 0, 2.6f, "redoxide");
            Prim(site, PrimitiveType.Sphere, "Tulsi plant", 24, 4, 3.3f, 1.6f, 1.4f, 1.6f, "leaf", false);
            // Big tree in the south-west (Vastu: heavy trees SW, keep NE light)
            Prim(site, PrimitiveType.Cylinder, "Neem trunk", 2.0f, 36.2f, 7, 0.9f, 14, 0.9f, "bark");
            Prim(site, PrimitiveType.Sphere, "Neem canopy", 2.0f, 36.2f, 18.5f, 10, 7, 10, "leaf_dark", false); // bottom at 15 ft, clear of the 12.4 ft roof

        }

        static void SunAndSky()
        {
            // ---------------- sun & sky ----------------
            var sunGo = new GameObject("Sun (morning, from the east)");
            sunGo.transform.SetParent(root);
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional; sun.intensity = 1.25f; sun.shadows = LightShadows.Soft;
            sun.color = new Color(1f, 0.95f, 0.86f);
            sunGo.transform.rotation = Quaternion.Euler(48, -65, 0);
            RenderSettings.sun = sun;
            RenderSettings.skybox = AssetDatabase.GetBuiltinExtraResource<Material>("Default-Skybox.mat");
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.58f, 0.66f, 0.78f);
            RenderSettings.ambientEquatorColor = new Color(0.52f, 0.50f, 0.46f);
            RenderSettings.ambientGroundColor = new Color(0.58f, 0.54f, 0.48f);  // light bounced up from floors & ground (lights ceilings, soffits)
            QualitySettings.pixelLightCount = 8;
            QualitySettings.shadowDistance = 60;

        }

        // player, director and the views every layout has (walk, orbit, gate, plan)
        static CameraDirector MakeGame(Transform roof, Transform lab, Vector3 orbitTarget)
        {
            var game = new GameObject("Game");
            game.transform.SetParent(root);
            game.AddComponent<AudioListener>();
            var director = game.AddComponent<CameraDirector>();
            director.roof = roof.gameObject;
            director.labels = lab.gameObject;

            var player = new GameObject("Player (1.75 m, eyes 1.6 m)");
            player.transform.SetParent(game.transform);
            player.transform.position = P(34.5f, 3.5f, 0.1f);
            player.transform.rotation = Quaternion.Euler(0, -125, 0);
            var cc = player.AddComponent<CharacterController>();
            cc.height = 1.75f; cc.radius = 0.25f; cc.center = new Vector3(0, 0.875f, 0);
            cc.stepOffset = 0.3f; cc.slopeLimit = 50; cc.skinWidth = 0.02f;
            var eye = NewCamera(player.transform, "Eye camera", 60);
            eye.transform.localPosition = new Vector3(0, 1.6f, 0);
            var fpc = player.AddComponent<FirstPersonController>();
            fpc.cam = eye.transform;
            fpc.spawnPosition = player.transform.position; fpc.spawnYaw = -125;
            director.Add("Walk (first person)", player, false, false);

            var orbitCam = NewCamera(game.transform, "Orbit camera", 45);
            var orbit = orbitCam.gameObject.AddComponent<OrbitCamera>();
            orbit.target = orbitTarget; orbit.distance = 20; orbit.yaw = 225; orbit.pitch = 28; orbit.Apply();
            director.Add("Orbit (drag / scroll)", orbitCam.gameObject, false, false);

            director.Add("Gate (arriving from path F)", Fixed(game, "Gate cam", 38.5f, 3.5f, 5.25f, 27, 12, 4.5f, 60).gameObject, false, false);
            director.Add("Plan view (roof off, true top-down)", PlanCam(game).gameObject, true, true);
            return director;
        }

        // ======================================================================= helpers
        static Transform Group(string name) { var g = new GameObject(name).transform; g.SetParent(root, false); return g; }

        static GameObject Box(Transform parent, string name, float x1, float y1, float x2, float y2, float h1, float h2, string mat, bool collider = true)
            => BoxM(parent, name, x1, y1, x2, y2, h1, h2, mats[mat], collider);

        static GameObject BoxM(Transform parent, string name, float x1, float y1, float x2, float y2, float h1, float h2, Material mat, bool collider = true)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            var a = P(Mathf.Min(x1, x2), Mathf.Min(y1, y2), Mathf.Min(h1, h2));
            var b = P(Mathf.Max(x1, x2), Mathf.Max(y1, y2), Mathf.Max(h1, h2));
            go.transform.position = (a + b) / 2f;
            go.transform.localScale = new Vector3(Mathf.Abs(b.x - a.x), Mathf.Abs(b.y - a.y), Mathf.Abs(b.z - a.z));
            var r = go.GetComponent<Renderer>(); r.sharedMaterial = mat;
            if (mat.renderQueue >= 3000) r.shadowCastingMode = ShadowCastingMode.Off;
            if (!collider) Object.DestroyImmediate(go.GetComponent<Collider>());
            return go;
        }

        // primitive centred at plan (x,y), centre height h, size in feet
        static GameObject Prim(Transform parent, PrimitiveType type, string name, float x, float y, float h, float sx, float sy, float sz, string mat, bool collider = true)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name; go.transform.SetParent(parent, false);
            go.transform.position = P(x, y, h);
            go.transform.localScale = new Vector3(sx, type == PrimitiveType.Cylinder || type == PrimitiveType.Capsule ? sy / 2f : sy, sz) * FT;
            go.GetComponent<Renderer>().sharedMaterial = mats[mat];
            if (!collider) Object.DestroyImmediate(go.GetComponent<Collider>());
            return go;
        }

        static void Floor(Transform p, string name, float x1, float y1, float x2, float y2, string mat, float tileFt, float drop = 0)
        {
            var path = $"{MAT_DIR}/Floors/{name}.mat";
            Directory.CreateDirectory(MAT_DIR + "/Floors");
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null) { m = new Material(mats[mat]); AssetDatabase.CreateAsset(m, path); }
            m.CopyPropertiesFromMaterial(mats[mat]);
            m.mainTexture = tileTex;
            m.mainTextureScale = new Vector2((x2 - x1) / tileFt, (y2 - y1) / tileFt);
            EditorUtility.SetDirty(m);
            BoxM(p, name + " floor", x1, y1, x2, y2, BASE, PLINTH + drop, m);
        }

        // Wall band running east-west between plan y = yA..yB, from x1 to x2, with openings along x
        static void BandH(Transform p, string name, float yA, float yB, float x1, float x2, string mat, bool fittings, params Opening[] ops)
            => Run(name, x1, x2, ops, mat, fittings, (a, b, h1, h2, m, col) => Box(p, name, a, yA, b, yB, h1, h2, m, col),
                   (a, b, h1, h2, m) => Box(p, name + " glass", a, (yA + yB) / 2 - 0.02f, b, (yA + yB) / 2 + 0.02f, h1, h2, m),
                   (c, h1, h2) => Box(p, name + " grill", c - 0.03f, yA - 0.01f, c + 0.03f, yA + 0.05f, h1, h2, "frame", false));

        // Wall band running north-south between plan x = xA..xB, from y1 to y2, with openings along y
        static void BandV(Transform p, string name, float xA, float xB, float y1, float y2, string mat, bool fittings, params Opening[] ops)
            => Run(name, y1, y2, ops, mat, fittings, (a, b, h1, h2, m, col) => Box(p, name, xA, a, xB, b, h1, h2, m, col),
                   (a, b, h1, h2, m) => Box(p, name + " glass", (xA + xB) / 2 - 0.02f, a, (xA + xB) / 2 + 0.02f, b, h1, h2, m),
                   (c, h1, h2) => Box(p, name + " grill", xA - 0.01f, c - 0.03f, xA + 0.05f, c + 0.03f, h1, h2, "frame", false));

        delegate void Seg(float a, float b, float h1, float h2, string mat, bool collider);
        delegate void Pane(float a, float b, float h1, float h2, string mat);
        delegate void Bar(float c, float h1, float h2);

        static void Run(string name, float s1, float s2, Opening[] ops, string mat, bool fittings, Seg seg, Pane pane, Bar bar)
        {
            var list = new List<Opening>(ops); list.Sort((u, v) => u.a.CompareTo(v.a));
            float cur = s1;
            foreach (var o in list)
            {
                if (o.a > cur) seg(cur, o.a, BASE, TOP, mat, true);
                seg(o.a, o.b, BASE, PLINTH + o.sill, o.sill > 0 ? mat : "granite_grey", true);   // sill / threshold
                seg(o.a, o.b, PLINTH + o.head, TOP, mat, true);                                  // lintel
                if (o.glass && fittings)
                {
                    float lo = PLINTH + o.sill, hi = PLINTH + o.head;
                    pane(o.a, o.b, lo, hi, "glass");
                    // frame
                    seg(o.a, o.a + 0.18f, lo, hi, "frame", false); seg(o.b - 0.18f, o.b, lo, hi, "frame", false);
                    seg(o.a, o.b, lo, lo + 0.15f, "frame", false); seg(o.a, o.b, hi - 0.15f, hi, "frame", false);
                    seg((o.a + o.b) / 2 - 0.08f, (o.a + o.b) / 2 + 0.08f, lo, hi, "frame", false);
                    for (float c = o.a + 0.45f; c < o.b - 0.3f; c += 0.4f) bar(c, lo, hi); // safety grill (4"-5" c/c)
                }
                cur = o.b;
            }
            if (s2 > cur) seg(cur, s2, BASE, TOP, mat, true);
        }

        // door in a N-S wall at plan x, opening y1..y2, hinged at y1. +90 swings west, -90 east.
        static void DoorV(Transform p, string name, float x, float y1, float y2, float angle, string mat, float thick = 0.12f)
        {
            var hinge = new GameObject(name); hinge.transform.SetParent(p, false);
            hinge.transform.position = P(x, y1 + 0.05f, PLINTH);
            var leaf = Box(p, name + " leaf", x - thick / 2, y1 + 0.08f, x + thick / 2, y2 - 0.05f, PLINTH + 0.03f, PLINTH + DOOR_H - 0.05f, mat);
            leaf.transform.SetParent(hinge.transform, true);
            Box(p, name + " handle", x - thick / 2 - 0.12f, y2 - 0.45f, x + thick / 2 + 0.12f, y2 - 0.3f, PLINTH + 3.3f, PLINTH + 3.5f, "steel", false).transform.SetParent(hinge.transform, true);
            var door = hinge.AddComponent<Door>(); door.openAngle = angle; door.label = name;
        }

        // door in an E-W wall at plan y, opening x1..x2, hinged at x1. +90 swings south, -90 north.
        static void DoorH(Transform p, string name, float y, float x1, float x2, float angle, string mat, float thick = 0.12f)
        {
            var hinge = new GameObject(name); hinge.transform.SetParent(p, false);
            hinge.transform.position = P(x1 + 0.05f, y, PLINTH);
            var leaf = Box(p, name + " leaf", x1 + 0.08f, y - thick / 2, x2 - 0.05f, y + thick / 2, PLINTH + 0.03f, PLINTH + DOOR_H - 0.05f, mat);
            leaf.transform.SetParent(hinge.transform, true);
            Box(p, name + " handle", x2 - 0.45f, y - thick / 2 - 0.12f, x2 - 0.3f, y + thick / 2 + 0.12f, PLINTH + 3.3f, PLINTH + 3.5f, "steel", false).transform.SetParent(hinge.transform, true);
            var door = hinge.AddComponent<Door>(); door.openAngle = angle; door.label = name;
        }

        static void Chair(Transform p, float x, float y, bool backNorth)
        {
            Box(p, "Chair seat", x, y, x + 1.4f, y + 1.4f, PLINTH + 1.45f, PLINTH + 1.55f, "teak");
            foreach (var lx in new[] { x, x + 1.25f }) foreach (var ly in new[] { y, y + 1.25f })
                    Box(p, "Chair leg", lx, ly, lx + 0.15f, ly + 0.15f, PLINTH, PLINTH + 1.45f, "teak", false);
            float by = backNorth ? y : y + 1.3f;
            Box(p, "Chair back", x, by, x + 1.4f, by + 0.1f, PLINTH + 1.55f, PLINTH + 3.0f, "teak");
        }

        static void Person(Transform p, string name, float x, float y, float heightFt)
        {
            var g = new GameObject(name).transform; g.SetParent(p, false);
            float floor = PLINTH, legs = heightFt * 0.47f, torso = heightFt * 0.36f, head = heightFt * 0.13f;
            Prim(g, PrimitiveType.Cylinder, "Legs", x, y, floor + legs / 2, 0.95f, legs, 0.6f, "trousers");
            Prim(g, PrimitiveType.Capsule, "Torso", x, y, floor + legs + torso / 2, 1.3f, torso * 1.05f, 0.75f, "shirt");
            Prim(g, PrimitiveType.Sphere, "Head", x, y, floor + heightFt - head / 2 - 0.05f, 0.62f, head + 0.1f, 0.68f, "skin");
            Prim(g, PrimitiveType.Sphere, "Hair", x, y - 0.03f, floor + heightFt - 0.2f, 0.66f, 0.35f, 0.7f, "hair", false);
        }

        static void Fan(Transform p, string name, float x, float y)
        {
            var fan = new GameObject(name); fan.transform.SetParent(p, false);
            fan.transform.position = P(x, y, TOP - 1.35f);
            Prim(p, PrimitiveType.Cylinder, name + " rod", x, y, TOP - 0.65f, 0.12f, 1.3f, 0.12f, "fan", false);
            Prim(p, PrimitiveType.Cylinder, "Motor", x, y, TOP - 1.35f, 0.75f, 0.35f, 0.75f, "fan", false).transform.SetParent(fan.transform, true);
            for (int i = 0; i < 3; i++)
            {
                var blade = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Object.DestroyImmediate(blade.GetComponent<Collider>());
                blade.name = "Blade"; blade.GetComponent<Renderer>().sharedMaterial = mats["fan"];
                blade.transform.SetParent(fan.transform, false);
                blade.transform.localRotation = Quaternion.Euler(0, i * 120, 6);
                blade.transform.localPosition = blade.transform.localRotation * new Vector3(1.25f * FT, 0, 0);
                blade.transform.localScale = new Vector3(1.75f, 0.03f, 0.38f) * FT; // 48" sweep
            }
            fan.AddComponent<Spin>().degreesPerSecond = 420;
        }

        static void Lamp(Transform p, string name, float x, float y, float intensity, float h = TOP - 0.25f)
        {
            Box(p, name + " fitting", x - 0.35f, y - 0.35f, x + 0.35f, y + 0.35f, h - 0.1f, h + 0.25f, "lamp", false);
            var go = new GameObject(name); go.transform.SetParent(p, false);
            go.transform.position = P(x, y, h - 0.4f);
            var l = go.AddComponent<Light>();
            l.type = LightType.Point; l.range = 5.5f; l.intensity = intensity; l.color = new Color(1f, 0.93f, 0.82f);
            l.shadows = LightShadows.None;
        }

        static void Label(Transform p, string text, float x, float y, float scale = 2.4f, float h = 0.1f, float yaw = 0)
        {
            var go = new GameObject("Label " + text.Split('\n')[0]);
            go.transform.SetParent(p, false);
            go.transform.position = P(x, y, PLINTH + h + 0.05f);
            go.transform.rotation = Quaternion.Euler(90, yaw, 0);
            var tm = go.AddComponent<TextMesh>();
            tm.text = text; tm.anchor = TextAnchor.MiddleCenter; tm.alignment = TextAlignment.Center;
            tm.fontSize = 64; tm.characterSize = 0.012f * scale; tm.color = new Color(0.10f, 0.12f, 0.18f);
            tm.fontStyle = FontStyle.Bold;
            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            tm.font = font; go.GetComponent<MeshRenderer>().sharedMaterial = font.material;
        }

        static Camera NewCamera(Transform parent, string name, float fov)
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            var c = go.AddComponent<Camera>();
            c.fieldOfView = fov; c.nearClipPlane = 0.05f; c.farClipPlane = 500;
            c.clearFlags = CameraClearFlags.Skybox;
            if (finish) AddPost(c);
            return c;
        }

        static Camera PlanCam(GameObject game)
        {
            var c = NewCamera(game.transform, "Plan cam (orthographic)", 60);
            c.orthographic = true;
            c.orthographicSize = 21.5f * FT;              // shows ~43 ft north-south
            c.transform.position = P(17, 19.5f, 60);
            c.transform.rotation = Quaternion.Euler(90, 0, 0); // straight down, north at the top
            return c;
        }

        static Camera Fixed(GameObject game, string name, float x, float y, float h, float tx, float ty, float th, float fov)
        {
            var c = NewCamera(game.transform, name, fov);
            c.transform.position = P(x, y, h);
            c.transform.LookAt(P(tx, ty, th));
            return c;
        }

        // ======================================================================= materials (real-world colours)
        static void MakeMaterials()
        {
            mats.Clear();
            Directory.CreateDirectory(MAT_DIR);
            tileTex = MakeTileTexture();
            // site
            Mat("redsoil", "#9A5B3E", 0.05f);        // Telangana red soil
            Mat("redsoil_dry", "#A8714F", 0.05f);
            Mat("plot", "#8F8A55", 0.05f);           // packed earth with dry grass
            Mat("path", "#B89F80", 0.08f);           // murram path
            Mat("leaf", "#4E7A35"); Mat("leaf_dark", "#3D6129"); Mat("bark", "#5A4636");
            // building
            Mat("ext_paint", "#EED9AE", 0.1f);       // warm sandstone exterior emulsion
            Mat("int_paint", "#F4EEE3", 0.12f);      // off-white interior emulsion
            Mat("redoxide", "#8E3B2C", 0.25f);       // red-oxide plinth band & coping
            Mat("concrete", "#B8B4AC", 0.1f);
            Mat("ceiling_white", "#FBF9F4", 0.05f);  // white ceiling emulsion
            Mat("granite_grey", "#77736D", 0.45f);   // sit-out, steps, thresholds
            Mat("granite_black", "#1E1E21", 0.75f);  // kitchen top
            Mat("tile_ivory", "#E6DDCD", 0.55f);     // 2'x2' vitrified tiles
            Mat("tile_sand", "#D9C7AB", 0.5f);
            Mat("tile_kitchen", "#CFC6B6", 0.45f);
            Mat("tile_wet", "#8F9EA6", 0.25f);       // anti-skid
            Mat("tile_wall", "#DCE8EE", 0.6f);
            Mat("tile_dado", "#E9E4DA", 0.6f);
            Mat("frame", "#3B3E44", 0.4f, 0.3f);     // MS window frames & grills
            // doors & furniture
            Mat("teak", "#6B3F22", 0.35f);
            Mat("laminate", "#A9825A", 0.3f);
            Mat("pvc", "#E6E1D6", 0.3f);
            Mat("steel", "#C3C6CA", 0.8f, 0.85f);
            Mat("steel_green", "#5E7A6A", 0.5f, 0.4f); // classic steel almirah
            Mat("fridge", "#D7D9DB", 0.7f, 0.3f);
            Mat("ceramic", "#FAFAF8", 0.85f);
            Mat("mirror", "#D7E3EA", 0.98f, 1f);
            Mat("bedsheet_red", "#9C3446", 0.15f);
            Mat("bedsheet_green", "#5F8A6B", 0.15f);
            Mat("pillow", "#F1ECE2", 0.1f);
            Mat("sofa", "#6E2C2F", 0.2f);
            Mat("tv", "#0E0F12", 0.9f);
            Mat("pooja", "#E0A030", 0.5f, 0.4f);
            Mat("fan", "#E9E7E2", 0.5f);
            Mat("rebar", "#5B3A2A", 0.3f, 0.6f);
            Mat("shirt", "#3E6FA8"); Mat("trousers", "#2E2F38"); Mat("skin", "#8D5A3B"); Mat("hair", "#141414");
            var lamp = Mat("lamp", "#FFFFFF");
            lamp.EnableKeyword("_EMISSION"); lamp.SetColor("_EmissionColor", new Color(1f, 0.95f, 0.85f) * 1.4f);
            Transparent("glass", "#A9CBE0", 0.28f);
            Transparent("ghost", "#E8E8E8", 0.35f);
            AssetDatabase.SaveAssets();
        }

        static Material Mat(string name, string hex, float smooth = 0.15f, float metal = 0f)
        {
            ColorUtility.TryParseHtmlString(hex, out var c);
            string path = $"{MAT_DIR}/{name}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null) { m = new Material(Shader.Find("Standard")); AssetDatabase.CreateAsset(m, path); }
            m.shader = Shader.Find("Standard");
            m.color = c; m.SetFloat("_Glossiness", smooth); m.SetFloat("_Metallic", metal);
            m.mainTexture = null;
            m.SetFloat("_Mode", 0); m.renderQueue = -1;
            EditorUtility.SetDirty(m);
            mats[name] = m; return m;
        }

        static void Transparent(string name, string hex, float alpha)
        {
            var m = Mat(name, hex, 0.95f);
            var c = m.color; c.a = alpha; m.color = c;
            m.SetFloat("_Mode", 3);
            m.SetOverrideTag("RenderType", "Transparent");
            m.SetInt("_SrcBlend", (int)BlendMode.One);
            m.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
            m.SetInt("_ZWrite", 0);
            m.DisableKeyword("_ALPHATEST_ON"); m.DisableKeyword("_ALPHABLEND_ON");
            m.EnableKeyword("_ALPHAPREMULTIPLY_ON");
            m.renderQueue = 3000;
        }

        static Texture2D MakeTileTexture()
        {
            Directory.CreateDirectory(DIR + "/Textures");
            string path = DIR + "/Textures/tile.png";
            const int S = 256, G = 3;
            var t = new Texture2D(S, S, TextureFormat.RGB24, false);
            var rnd = new System.Random(7);
            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                {
                    bool grout = x < G || y < G;
                    float v = grout ? 0.62f : 0.96f + (float)(rnd.NextDouble() * 0.04);
                    t.SetPixel(x, y, new Color(v, v, v));
                }
            File.WriteAllBytes(path, t.EncodeToPNG());
            Object.DestroyImmediate(t);
            AssetDatabase.ImportAsset(path);
            var imp = (TextureImporter)AssetImporter.GetAtPath(path);
            imp.wrapMode = TextureWrapMode.Repeat; imp.anisoLevel = 8; imp.mipmapEnabled = true;
            imp.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }


        // ======================================================================= clearance checker
        // Finds real overlaps using PhysX (oriented boxes, not just bounding boxes):
        //  1. furniture / steps / stair inside a wall or compound wall
        //  2. door leaves hitting furniture anywhere along their swing (checked every 10 degrees)
        //  3. a 0.5 m wide person blocked in front of every doorway (needs ~75 cm clear on both sides)
        public static List<string> CheckClearances(string reportPath)
        {
            var problems = new List<string>();
            var house = GameObject.Find("IndirammaHouse");
            if (!house) { Debug.LogWarning("Build the house first."); return problems; }
            var t = house.transform;
            Physics.SyncTransforms();

            var solids = new List<Collider>();
            solids.AddRange(t.Find("Walls").GetComponentsInChildren<Collider>());
            foreach (var c in t.Find("Site").GetComponentsInChildren<Collider>())
                if (c.name.StartsWith("Compound") || c.name.StartsWith("Gate pillar")) solids.Add(c);

            var items = new List<Collider>();
            items.AddRange(t.Find("Furniture").GetComponentsInChildren<Collider>());
            foreach (var c in t.Find("Floors").GetComponentsInChildren<Collider>())
                if (!c.name.EndsWith(" floor") && !c.name.StartsWith("Plinth")) items.Add(c);
            foreach (Transform g in t) if (g.name.StartsWith("Future staircase") || g.name == "Staircase") items.AddRange(g.GetComponentsInChildren<Collider>());
            foreach (var c in t.Find("Roof").GetComponentsInChildren<Collider>())
                if (c.name.StartsWith("Portico column")) items.Add(c);

            const float TOL = 0.01f; // 1 cm
            foreach (var a in items)
                foreach (var b in solids)
                    if (Overlap(a, b, out float d) && d > TOL)
                        problems.Add($"INSIDE WALL: '{a.name}' goes {d * 100:0} cm into '{b.name}'");

            var furniture = t.Find("Furniture").GetComponentsInChildren<Collider>();
            foreach (var door in t.GetComponentsInChildren<Door>())
            {
                var leaf = door.GetComponentInChildren<Collider>();
                var saved = door.transform.localRotation;
                var hit = new HashSet<string>();
                for (int k = 1; k <= 9; k++)
                {
                    door.transform.localRotation = Quaternion.Euler(0, door.openAngle * k / 9f, 0);
                    Physics.SyncTransforms();
                    foreach (var f in furniture)
                        if (Overlap(leaf, f, out float d) && d > TOL && hit.Add(f.name))
                            problems.Add($"DOOR SWING: '{door.label}' hits '{f.name}' at {Mathf.RoundToInt(door.openAngle * k / 9f)} deg");
                }
                door.transform.localRotation = Quaternion.identity; // measure the doorway with the door CLOSED
                Physics.SyncTransforms();

                // walk-through test: a 50 cm wide, 1.75 m tall person standing just inside and just outside the doorway
                var lb = leaf.bounds; // closed leaf = doorway
                bool alongX = lb.size.x > lb.size.z;
                Vector3 c0 = new Vector3(lb.center.x, lb.min.y + 0.9f, lb.center.z);
                Vector3 n = alongX ? Vector3.forward : Vector3.right;
                foreach (var side in new[] { 1f, -1f })
                {
                    var probe = c0 + n * side * 0.45f;
                    float wide = Mathf.Min(0.25f, Mathf.Max(lb.extents.x, lb.extents.z) - 0.01f);      // half of a double door is narrower than a person: CheckReach walks through the whole opening
                    var half = alongX ? new Vector3(wide, 0.85f, 0.25f) : new Vector3(0.25f, 0.85f, wide);
                    foreach (var f in Physics.OverlapBox(probe, half))
                        if (System.Array.IndexOf(furniture, f) >= 0)
                            problems.Add($"BLOCKED DOORWAY: '{f.name}' stands in front of '{door.label}'");
                }
                door.transform.localRotation = saved;
            }
            Physics.SyncTransforms();

            float slab = MeasuredSlab(t), plinth = Footprint(t.Find("Floors/Plinth (red-oxide band)").GetComponent<Renderer>().bounds);
            if (plinth > MAX_PLINTH + 0.5f) problems.Add($"PLINTH TOO BIG: {plinth:0.0} sq ft, limit {MAX_PLINTH:0}");
            if (slab > MAX_SLAB + 0.5f) problems.Add($"SLAB TOO BIG: {slab:0.0} sq ft, limit {MAX_SLAB:0}");
            var lines = new List<string> { $"Clearance report – {System.DateTime.Now:yyyy-MM-dd HH:mm}", $"Plinth measured from the model: {plinth:0.0} sq ft (limit {MAX_PLINTH:0})", $"RCC slab measured from the model: {slab:0.0} sq ft (limit {MAX_SLAB:0})", "" };
            if (problems.Count == 0) lines.Add("OK: nothing inside walls, every door swings free, every doorway has room to walk through.");
            else { lines.Add($"{problems.Count} problem(s):"); lines.AddRange(problems); }
            File.WriteAllLines(reportPath, lines);
            if (problems.Count == 0) Debug.Log("[Indiramma] Clearance check passed.");
            else foreach (var pr in problems) Debug.LogWarning("[Indiramma] " + pr);
            return problems;
        }

        static bool Overlap(Collider a, Collider b, out float depth)
        {
            depth = 0;
            if (a == b || !a.bounds.Intersects(b.bounds)) return false;
            bool hit = Physics.ComputePenetration(a, a.transform.position, a.transform.rotation,
                                                  b, b.transform.position, b.transform.rotation, out _, out depth);
            return hit;
        }

        // ======================================================================= batch renders of every view
        static void RenderAllViews(string folder)
        {
            Directory.CreateDirectory(folder);
            var director = Object.FindFirstObjectByType<CameraDirector>();
            for (int i = 0; i < director.views.Count; i++)
            {
                var v = director.views[i];
                var cam = v.go.GetComponentInChildren<Camera>(true);
                director.roof.SetActive(!v.hideRoof);
                director.labels.SetActive(v.showLabels);
                // finished scenes need a high-range target: bright light must reach the exposure step uncut
                var rt = new RenderTexture(1600, 900, 24, finish ? RenderTextureFormat.ARGBHalf : RenderTextureFormat.ARGB32) { antiAliasing = finish ? 4 : 8 };
                cam.targetTexture = rt; cam.Render(); if (finish) cam.Render();
                var flat = RenderTexture.GetTemporary(1600, 900, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); if (finish) Graphics.Blit(rt, flat);
                RenderTexture.active = finish ? flat : rt;
                var tex = new Texture2D(1600, 900, TextureFormat.RGB24, false);
                tex.ReadPixels(new Rect(0, 0, 1600, 900), 0, 0); tex.Apply();
                var safe = v.name.Split('(')[0].Trim().Replace(' ', '_').Replace("'", "").Replace("-", "_");
                File.WriteAllBytes($"{folder}/{i + 1:00}_{safe}.png", tex.EncodeToPNG());
                cam.targetTexture = null; RenderTexture.active = null;
                RenderTexture.ReleaseTemporary(flat); Object.DestroyImmediate(rt); Object.DestroyImmediate(tex);
            }
            director.roof.SetActive(true);
            director.labels.SetActive(false);
        }
    }
}
