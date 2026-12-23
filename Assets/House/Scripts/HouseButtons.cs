// Buttons drawn on the screen by the home screen and the floor plan, for fingers and for the mouse.
using System.Collections.Generic;
using UnityEngine;

namespace IndirammaHouse
{
    public class HouseButtons
    {
        struct Button { public Rect r; public string text, icon; public Color fill, ink; public System.Action act; }
        readonly List<Button> list = new List<Button>(); static readonly List<TouchControls.Finger> mouse = new List<TouchControls.Finger>();

        // one text unit: 1/400 of the screen height on a phone, a comfortable size on a computer
        public static float Unit => TouchControls.Active ? Screen.height / 400f : Mathf.Clamp(Mathf.Min(Screen.height / 640f, Screen.width / 1000f), 0.6f, 1.7f);

        public void Clear() => list.Clear();
        public void Add(Rect r, string text, string icon, Color fill, Color ink, System.Action act) => list.Add(new Button { r = r, text = text, icon = icon, fill = fill, ink = ink, act = act });
        public bool Tap(Vector2 p) { for (int i = list.Count - 1; i >= 0; i--) if (list[i].r.Contains(p)) { list[i].act?.Invoke(); return true; } return false; }
        public Vector2 Where(string name) { foreach (var b in list) if (b.text == name || b.icon == name) return b.r.center; return -Vector2.one; }      // for the automatic tests

        public void Draw(float u)
        {
            foreach (var b in list)
            {
                if (b.text == "Other language") { HouseMenu.Letters(b.r, u); continue; }
                HouseMenu.Box(b.r, b.fill, 14 * u); float q = Mathf.Min(24 * u, b.r.height - 14 * u), x = b.r.x + 11 * u;
                if (b.text == null) { q = b.r.height * 0.5f; HouseMenu.Icon(new Rect(b.r.center.x - q / 2, b.r.center.y - q / 2, q, q), b.icon, b.ink); continue; }
                if (b.icon != null) { HouseMenu.Icon(new Rect(x, b.r.center.y - q / 2, q, q), b.icon, b.ink); x += q + 3 * u; }
                Te.Draw(new Rect(x, b.r.y, b.r.xMax - x - 9 * u, b.r.height), b.text, 16 * u, b.ink, b.icon != null ? TextAnchor.MiddleLeft : TextAnchor.MiddleCenter);
            }
        }

        // the mouse of a computer as one finger
        public static List<TouchControls.Finger> Mouse()
        {
            mouse.Clear(); TouchControls.AddMouse(mouse); return mouse;
        }
    }
}
