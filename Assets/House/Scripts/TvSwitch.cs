// The hall TV can be switched on and off (E on a computer, tap or button on a phone). Added by itself to the object called TV (55").
using UnityEngine;

namespace IndirammaHouse
{
    public class TvSwitch : MonoBehaviour
    {
        public bool isOn;
        Material screen; Texture2D picture;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        internal static void Attach()
        {
            var tv = GameObject.Find("TV (55\")"); if (tv == null || tv.GetComponent<TvSwitch>()) return;
            var box = tv.GetComponent<BoxCollider>(); if (!box) box = tv.AddComponent<BoxCollider>();
            box.center = Vector3.zero; box.size = new Vector3(1, 1.7f, 1.1f);   // a little larger than the screen, so aiming is easy (set by hand: a batched mesh reports the bounds of the whole house)
            tv.AddComponent<TvSwitch>();
        }

        public void Toggle()
        {
            isOn = !isOn;
            if (screen == null) { screen = GetComponent<Renderer>().material; picture = Picture(); screen.EnableKeyword("_EMISSION"); screen.SetTexture("_EmissionMap", picture); }
            screen.SetColor("_EmissionColor", isOn ? Color.white * 1.1f : Color.black);
        }

        // a simple evening landscape, so no video file is needed
        static Texture2D Picture()
        {
            const int W = 256, H = 144; var t = new Texture2D(W, H, TextureFormat.RGB24, false) { wrapMode = TextureWrapMode.Clamp };
            Color low = new Color(1f, 0.62f, 0.3f), high = new Color(0.16f, 0.32f, 0.66f), sun = new Color(1f, 0.93f, 0.7f);
            for (int x = 0; x < W; x++)
                for (int y = 0; y < H; y++)
                {
                    float u = x / (float)W, v = y / (float)H; var c = Color.Lerp(low, high, Mathf.Clamp01((v - 0.35f) * 1.6f));
                    float d = Vector2.Distance(new Vector2(u * W / H, v), new Vector2(0.5f * W / H, 0.52f)); c = Color.Lerp(sun, c, Mathf.SmoothStep(0, 1, (d - 0.09f) * 12));
                    if (v < 0.44f + 0.07f * Mathf.Sin(u * 7f) + 0.03f * Mathf.Sin(u * 19f)) c = new Color(0.25f, 0.27f, 0.42f);
                    if (v < 0.28f + 0.05f * Mathf.Sin(u * 5f + 2f)) c = new Color(0.12f, 0.33f, 0.2f);
                    if (v < 0.14f + 0.03f * Mathf.Sin(u * 9f + 1f)) c = new Color(0.07f, 0.2f, 0.12f);
                    t.SetPixel(x, y, c);
                }
            t.Apply(); return t;
        }
    }
}
