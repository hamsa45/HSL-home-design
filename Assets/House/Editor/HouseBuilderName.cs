// The name of the house: a big board on the front wall above the main door, a small plate on the gate pillar, and the name of the phone app.
// To change it: change HOUSE_NAME here, the same words in Tools/name_letters.swift and "Title" in Te.cs, run the tool, then menu Indiramma > Put up the name board.
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace IndirammaHouse
{
    public static partial class HouseBuilder
    {
        const string HOUSE_NAME = "హంస సాంబలక్ష్మి నిలయం";      // Hamsa Sambha Laxmi Nilayam

        [MenuItem("Indiramma/Put up the name board")]
        static void NameMenu() { if (NameBoards(true)) EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene()); }

        // adds the board and the plate to the open house. Returns false when there is nothing to do.
        static bool NameBoards(bool again)
        {
            var house = GameObject.Find("IndirammaHouse"); if (!house) return false;
            root = house.transform; var roof = root.Find("Roof"); var front = root.Find("Elevation"); if (!roof || !front) return false;
            foreach (var n in new[] { "te_name_front", "te_name_gate" }) if (!AssetDatabase.LoadAssetAtPath<Mesh>($"{DIR}/Meshes/{n}.obj")) { Debug.LogError("[Indiramma] letters not found: " + n); return false; }
            var old = roof.Find("Name board"); var oldGate = front.Find("Name plate");
            if (old && oldGate && !again) return false;
            if (old) Object.DestroyImmediate(old.gameObject); if (oldGate) Object.DestroyImmediate(oldGate.gameObject);

            mats["granite_black"] = AssetDatabase.LoadAssetAtPath<Material>(FIN + "/granite_black.mat");
            var gold = AssetDatabase.LoadAssetAtPath<Material>(FIN + "/name_gold.mat");
            if (gold == null)
            {   // gold paint with a little light of its own, so the name stays readable in the shade
                gold = Plain("name_gold", "#E2B04A", 0.7f, 0.55f); gold.EnableKeyword("_EMISSION"); gold.SetColor("_EmissionColor", new Color(0.30f, 0.19f, 0.05f)); gold.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            }
            mats["name_gold"] = gold;

            // front wall above the main door: wall face x = 24.75, from the corner (y 3.25) to the stone tower (y 14.75), 3 ft high
            if (EditorSceneManager.GetActiveScene().path == SCENE_G) Board(roof, "Name board", "te_name_front", 28, 16.55f, TOP + SLAB + 1.5f, 9.2f, 1.9f, 0.1f, 8.4f);      // Design-3: on the porch above the main door
            else Board(roof, "Name board", "te_name_front", 24.75f, 9.0f, TOP + SLAB + 1.5f, 10.4f, 2.0f, 0.1f, 9.4f);
            // gate pillar: stone face x = 32.55, 1 ft wide
            Board(front, "Name plate", "te_name_gate", 32.55f, 6.1f, 3.8f, 0.86f, 1.2f, 0.05f, 0.68f);
            OtherHouseSign();
            return true;
        }

        // signboard beside the lane, on the north so it never hides the house; seen when you walk out of the gate: tap it to go to the other house
        static void OtherHouseSign()
        {
            var old = root.Find("Other house sign"); if (old) Object.DestroyImmediate(old.gameObject);
            string here = EditorSceneManager.GetActiveScene().path, to = here == SCENE_E ? "te_sign_new" : here == SCENE_F && System.IO.File.Exists(SCENE_G) ? "te_sign_third" : "te_sign_first";      // 1 > 2 > 3 > 1, as HouseSwitch.Other
             var mesh = AssetDatabase.LoadAssetAtPath<Mesh>($"{DIR}/Meshes/{to}.obj"); if (!mesh) return;
            mats["handle_black"] = AssetDatabase.LoadAssetAtPath<Material>(FIN + "/handle_black.mat");
            const float x = 39.5f, y = -0.8f, mid = 5.3f; float tw = Mathf.Min(3.3f, 1.2f * mesh.bounds.size.x / mesh.bounds.size.y); var g = Group("Other house sign"); g.position = P(x, y, 0); g.gameObject.AddComponent<HouseSign>();
            foreach (var s in new[] { -1f, 1f }) Box(g, "Sign post", x - 0.12f, y + s * 1.75f - 0.08f, x + 0.04f, y + s * 1.75f + 0.08f, 0, mid + 0.95f, "handle_black");
            Box(g, "Sign stone", x, y - 1.95f, x + 0.12f, y + 1.95f, mid - 0.8f, mid + 0.8f, "granite_black");
            Letters(g, to, "Sign letters", x + 0.12f, y, mid, tw, 90, "name_gold"); Letters(g, to, "Sign letters (back)", x, y, mid, tw, -90, "name_gold");
            var touch = g.gameObject.AddComponent<BoxCollider>(); touch.isTrigger = true; touch.size = new Vector3(0.8f, 7, 4.6f) * FT; touch.center = new Vector3(0, 3.5f, 0) * FT;   // answers wherever you look at it
            g.rotation = Quaternion.Euler(0, -128 - 90, 0);          // built facing east, turned towards the gate
        }

        // black granite slab (w x h ft) on an east face, raised gold letters textW ft wide
        static void Board(Transform parent, string name, string mesh, float face, float y, float mid, float w, float h, float thick, float textW)
        {
            var g = new GameObject(name).transform; g.SetParent(parent, false);
            Box(g, "Granite", face, y - w / 2, face + thick, y + w / 2, mid - h / 2, mid + h / 2, "granite_black", false);
            Letters(g, mesh, HOUSE_NAME, face + thick, y, mid, textW, 90, "name_gold");
        }

        // the phone app carries the name of the house
        static void NameSetup()
        {
            if (PlayerSettings.productName != HOUSE_NAME) { PlayerSettings.productName = PlayerSettings.companyName = HOUSE_NAME; AssetDatabase.SaveAssets(); Debug.Log("[Indiramma] app name: " + HOUSE_NAME); }
        }
    }
}
