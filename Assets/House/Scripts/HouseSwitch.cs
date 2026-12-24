// Opens another house design: from the home screen (HouseHome), or from the signboard outside the gate (tap it, or E).
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace IndirammaHouse
{
    public class HouseSwitch : MonoBehaviour
    {
        public static bool Busy { get; private set; }
        static string arriveAt; string to; float dark;

        // for the signboard: the next house in the list, null when there is only one in the app
        public static string Other
        {
            get
            {
                var all = HouseHome.houses; int at = System.Array.FindIndex(all, h => h.scene == HouseHome.Here.scene);
                for (int i = 1; i < all.Length; i++) { string s = all[(at + i) % all.Length].scene; if (Application.CanStreamedLevelBeLoaded(s)) return s; }
                return null;
            }
        }
        public static string Here => HouseHome.Here.name;
        public static string GoText { get { foreach (var h in HouseHome.houses) if (h.scene == Other) return "Go to " + h.name.ToLowerInvariant(); return null; } }
        public static bool ToPlan { get; private set; }      // arrives at the floor plan

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Begin() { Busy = ToPlan = false; arriveAt = null; SceneManager.sceneLoaded -= Arrived; SceneManager.sceneLoaded += Arrived; }

        public static void Go(string scene, string place)
        {
            if (Busy || scene == null) return;
            HouseMenu.Close(); arriveAt = place; ToPlan = place == "Floor plan"; Busy = true;
            var g = new GameObject("House switch"); DontDestroyOnLoad(g); g.AddComponent<HouseSwitch>().to = scene;
        }

        IEnumerator Start()
        {
            while (dark < 1) { dark += Time.unscaledDeltaTime / 0.25f; yield return null; }
            yield return null;                                   // the dark picture is on the screen before the phone gets busy
            yield return SceneManager.LoadSceneAsync(to);
            yield return null; yield return null; Busy = false;
            while (dark > 0) { dark -= Mathf.Min(Time.unscaledDeltaTime, 0.05f) / 0.35f; yield return null; }
            Destroy(gameObject);
        }

        // Unity starts the helpers below only in the first scene of the app
        static void Arrived(Scene s, LoadSceneMode mode)
        {
            if (arriveAt == null) return;
            HouseHome.Create(); HousePlan.Create(); HouseMenu.Create(); HouseGuide.Create(); TouchControls.Create(); PhoneQuality.Create(); TvSwitch.Attach();
            var places = GameObject.Find("Places"); var p = places ? places.transform.Find(arriveAt) : null; var fpc = FindAnyObjectByType<FirstPersonController>(FindObjectsInactive.Include);
            if (p && fpc) fpc.Teleport(p.position, p.eulerAngles.y);
            arriveAt = null;
        }

        void OnGUI()
        {
            if (Event.current.type != EventType.Repaint) return;
            GUI.depth = -100; float a = Mathf.Clamp01(dark), s = Mathf.Min(Screen.width, Screen.height) / 14f;
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, HouseMenu.True(new Color(HouseMenu.Granite.r, HouseMenu.Granite.g, HouseMenu.Granite.b, a)), 0, 0);
            Te.Draw(new Rect(0, Screen.height / 2f - s, Screen.width, 2 * s), "Opening the house", s, new Color(HouseMenu.Turmeric.r, HouseMenu.Turmeric.g, HouseMenu.Turmeric.b, a));
        }
    }
}
