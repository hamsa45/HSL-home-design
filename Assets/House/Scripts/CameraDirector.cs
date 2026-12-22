// M menu · L language · N other house · switch views: 1-9 pick a view · Tab next · Shift+Tab previous · R roof on/off · G fans on/off · H hide help
using System.Collections.Generic;
using UnityEngine;

namespace IndirammaHouse
{
    public class CameraDirector : MonoBehaviour
    {
        [System.Serializable]
        public class View
        {
            public string name; public GameObject go; public bool hideRoof; public bool showLabels;
        }

        public List<View> views = new List<View>();
        public GameObject roof, labels;
        public int startIndex;
        int current = -1; bool help = true, roofOverride;
        GUIStyle big, key;

        public int Current => current;
        public bool RoofVisible => roof && roof.activeSelf;
        public void ToggleRoof() { roofOverride = !roofOverride; ApplyRoof(); }

        public void Add(string name, GameObject go, bool hideRoof, bool showLabels)
            => views.Add(new View { name = name, go = go, hideRoof = hideRoof, showLabels = showLabels });

        void Start() { Select(startIndex); PlanLanguage(); }

        // the labels on the plan are Telugu pictures; in English the same labels show the English picture, at the same letter size
        readonly Dictionary<Renderer, Vector3> labelSize = new Dictionary<Renderer, Vector3>();
        public void PlanLanguage()
        {
            if (!labels) return;
            foreach (var r in labels.GetComponentsInChildren<MeshRenderer>(true))
            {
                var te = r.sharedMaterial ? r.sharedMaterial.mainTexture as Texture2D : null; if (!te) continue;
                if (!labelSize.TryGetValue(r, out var size)) labelSize[r] = size = r.transform.localScale;
                var en = Te.English ? Te.PlanEnglish(te.name) : null; MaterialPropertyBlock b = null;
                if (en) { b = new MaterialPropertyBlock(); b.SetTexture("_MainTex", en); }
                r.SetPropertyBlock(b); r.transform.localScale = en ? new Vector3(size.x * en.width / te.width, size.y * en.height / te.height, size.z) : size;
            }
        }

        public void Select(int i)
        {
            current = (i % views.Count + views.Count) % views.Count;
            for (int k = 0; k < views.Count; k++) views[k].go.SetActive(k == current);
            roofOverride = false;
            ApplyRoof();
            if (labels) labels.SetActive(views[current].showLabels);
        }

        void ApplyRoof()
        {
            if (roof) roof.SetActive(views[current].hideRoof == roofOverride);
        }

        void Update()
        {
            for (int i = 0; i < Mathf.Min(9, views.Count); i++)
                if (Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1 + i)) || Input.GetKeyDown((KeyCode)((int)KeyCode.Keypad1 + i))) { Select(i); HouseMenu.Close(); }
            if (Input.GetKeyDown(KeyCode.Tab) && !HouseMenu.Open) Select(current + (Input.GetKey(KeyCode.LeftShift) ? -1 : 1));
            if (Input.GetKeyDown(KeyCode.N)) HouseSwitch.Go(true);
            if (Input.GetKeyDown(KeyCode.R)) ToggleRoof();
            if (Input.GetKeyDown(KeyCode.G)) foreach (var s in FindObjectsByType<Spin>(FindObjectsSortMode.None)) s.on = !s.on;
            if (Input.GetKeyDown(KeyCode.H)) help = !help;
        }

        // computer: small tiles with the keys, top left; H hides them
        void OnGUI()
        {
            if (TouchControls.Active || HouseMenu.Open || current < 0) return;      // the phone has its own buttons
            var fpc = views[current].go.GetComponent<FirstPersonController>(); Color dark = HouseMenu.Glass, ink = HouseMenu.White, gold = HouseMenu.Turmeric, granite = HouseMenu.Granite;
            if (big == null) big = new GUIStyle(GUI.skin.label) { fontSize = 22, alignment = TextAnchor.MiddleCenter };
            if (key == null) key = new GUIStyle(GUI.skin.label) { fontSize = 14, alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };

            if (help && !HouseGuide.Showing && Event.current.type == EventType.Repaint)
            {
                const float x = 14, w = 500, h = 38, g = 7; float y = 14; bool other = HouseSwitch.Other != null;
                HouseMenu.Box(new Rect(x, y, w, 58), dark, 14); Te.Draw(new Rect(x + 12, y, 330, 58), "Title", 21, gold, TextAnchor.MiddleLeft); Te.Draw(new Rect(x + 350, y, w - 362, 58), HouseSwitch.Here, 16, ink); y += 58 + g;
                void Row(params (string key, string text)[] row)
                {
                    float at = x, all = 0; foreach (var c in row) all += HouseMenu.KeyWidth(c.key, c.text, 15, h, key); float fit = (w - g * (row.Length - 1)) / all;
                    foreach (var c in row)
                    {
                        var r = new Rect(at, y, HouseMenu.KeyWidth(c.key, c.text, 15, h, key) * fit, h); bool strong = c.key == "M";
                        HouseMenu.Key(r, c.key, c.text, 15, strong ? gold : dark, strong ? granite : ink, key); at += r.width + g;
                    }
                    y += h + g;
                }
                Row(("M", "Menu"), ("L", "Other language"), other ? ("N", "Other house") : ("Tab", "Next view"), ("H", "Hide"));
                if (fpc) Row(("WASD", "Walk"), ("Shift", "Run"), ("Space", "Jump"), ("E", "Door or TV")); else Row(("1", "Walk inside"), ("R", "Roof cover"), ("G", "Fans"), ("Tab", "Next view"));
            }

            if (fpc)
            {
                float cx = Screen.width / 2f, cy = Screen.height / 2f;
                GUI.Label(new Rect(cx - 10, cy - 14, 20, 28), "+", big); if (Event.current.type != EventType.Repaint) return;
                if (fpc.useText != null) { float w = Te.Width(fpc.useText, 21) + 62; HouseMenu.Key(new Rect(cx - w / 2, cy + 28, w, 46), "E", fpc.useText, 21, gold, granite, key); }
                if (Cursor.lockState != CursorLockMode.Locked) { float w = Te.Width("Click to look around", 21) + 36; var r = new Rect(cx - w / 2, cy - 82, w, 46); HouseMenu.Box(r, dark, 14); Te.Draw(r, "Click to look around", 21, ink); }
            }
        }
    }
}
