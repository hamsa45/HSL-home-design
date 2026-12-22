// Lighter picture settings on phones and in the web app: capped resolution, no ambient occlusion, cheaper bloom and shadows. Lowers the resolution further if the phone is slow.
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

namespace IndirammaHouse
{
    public class PhoneQuality : MonoBehaviour
    {
        static int w, h, step;     // kept when you go to the other house, so the picture is not made smaller again
        int frames, slow; float t; static readonly float[] scales = { 1f, 0.8f, 0.65f, 0.5f };

        const bool web =
#if UNITY_WEBGL && !UNITY_EDITOR
            true; [System.Runtime.InteropServices.DllImport("__Internal")] static extern void HousePixels(float part);
#else
            false; static void HousePixels(float part) { }
#endif

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        internal static void Create() { if (TouchControls.Active || Application.isMobilePlatform || web) new GameObject("Phone quality").AddComponent<PhoneQuality>(); }

        void Start()
        {
            QualitySettings.vSyncCount = 0; Application.targetFrameRate = web ? -1 : 60;     // a browser sets the pace itself
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            QualitySettings.shadows = ShadowQuality.All; QualitySettings.shadowResolution = ShadowResolution.High; QualitySettings.shadowDistance = 24; QualitySettings.shadowCascades = 2;
            QualitySettings.pixelLightCount = 1; QualitySettings.antiAliasing = 0; QualitySettings.anisotropicFiltering = AnisotropicFiltering.Enable; QualitySettings.lodBias = 1;
            if (RenderSettings.sun) RenderSettings.sun.shadowCustomResolution = 2048;
            foreach (var l in FindObjectsByType<PostProcessLayer>(FindObjectsInactive.Include)) { l.antialiasingMode = PostProcessLayer.Antialiasing.FastApproximateAntialiasing; l.fastApproximateAntialiasing.fastMode = true; }
            var v = FindAnyObjectByType<PostProcessVolume>();
            if (v) { if (v.profile.TryGetSettings(out AmbientOcclusion ao)) ao.enabled.Override(false); if (v.profile.TryGetSettings(out Bloom b)) b.fastMode.Override(true); }
            t = Time.realtimeSinceStartup + 4;     // let loading settle
            if (w > 0 || web) return;      // a web page sets its own size
            w = Screen.width; h = Screen.height; float k = Mathf.Min(1, 1080f / Mathf.Min(w, h)); w = Mathf.RoundToInt(w * k); h = Mathf.RoundToInt(h * k);
            if (Application.isMobilePlatform) Screen.SetResolution(w, h, true);
        }

        void Update()
        {
            float now = Time.realtimeSinceStartup; if (now < t) { frames = 0; return; }
            frames++; if (now - t < 3) return;
            float fps = frames / (now - t); frames = 0; t = now + 0.5f;
            if (fps >= 32 || !(Application.isMobilePlatform || web)) { slow = 0; return; }
            if (web && ++slow < 2) return;       // one slow moment while the page settles does not count
            if (step < scales.Length - 1) { step++; if (web) { HousePixels(scales[step]); return; } if (w < h) (w, h) = (h, w); Screen.SetResolution(Mathf.RoundToInt(w * scales[step]), Mathf.RoundToInt(h * scales[step]), true); }
            else QualitySettings.shadows = ShadowQuality.HardOnly;
        }
    }
}
