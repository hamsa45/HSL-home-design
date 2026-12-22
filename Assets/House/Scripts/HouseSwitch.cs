// Two houses in one app. Go to the other one from the signboard outside the gate (tap it, or E), from the phone menu, or with N on a computer.
// From the menu you arrive in the same room of the other house, so the two are easy to compare. From the signboard you arrive at its gate.
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace IndirammaHouse
{
    public class HouseSwitch : MonoBehaviour
    {
        public const string First = "IndirammaHouse_E", New = "IndirammaHouse_F";
        public static bool Busy { get; private set; }
        static string arriveAt; float dark;

        public static string Other
        {
            get
            {
                string here = SceneManager.GetActiveScene().name, o = here == First ? New : here == New ? First : null;
                return o != null && Application.CanStreamedLevelBeLoaded(o) ? o : null;      // null when only one house is in the build list
            }
        }
        public static string Here => SceneManager.GetActiveScene().name == First ? "House 1" : "House 2";
        public static string GoText => Other == First ? "Go to house 1" : "Go to house 2";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Begin() { Busy = false; arriveAt = null; SceneManager.sceneLoaded -= Arrived; SceneManager.sceneLoaded += Arrived; }

        public static void Go(bool sameRoom)
        {
            if (Busy || Other == null) return;
            HouseMenu.Close();
            arriveAt = sameRoom ? Room() : "Gate"; Busy = true;
            var g = new GameObject("House switch"); DontDestroyOnLoad(g); g.AddComponent<HouseSwitch>();
        }

        IEnumerator Start()
        {
            string to = Other;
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
            HouseMenu.Create(); HouseGuide.Create(); TouchControls.Create(); PhoneQuality.Create(); TvSwitch.Attach();
            var places = GameObject.Find("Places"); var p = places ? places.transform.Find(arriveAt) : null; var fpc = FindAnyObjectByType<FirstPersonController>(FindObjectsInactive.Include);
            if (p && fpc) fpc.Teleport(p.position, p.eulerAngles.y);
            arriveAt = null;
        }

        // the room the player is in, under its name in the other house: told by the floor under the feet, and out of doors by the nearest named place
        internal static string Room()
        {
            var places = GameObject.Find("Places"); var fpc = FindAnyObjectByType<FirstPersonController>(); if (!places || !fpc) return "Gate";
            string best = Floor(fpc.transform.position);
            if (best == null || best == "Kitchen")               // the new house has its puja place inside the kitchen
            {
                bool kitchen = best != null; best = "Gate"; float least = float.MaxValue; var eye = fpc.transform.position + Vector3.up * 1.6f;
                foreach (Transform p in places.transform)
                {
                    if (kitchen && p.name != "Kitchen" && p.name != "Puja") continue;
                    float d = Vector3.Distance(p.position, fpc.transform.position); if (d > 0.5f && Physics.Linecast(eye, p.position + Vector3.up * 1.6f)) d += 20;
                    if (d < least) { least = d; best = p.name; }
                }
            }
            switch (best) { case "Toilet": return "Bathroom"; case "Bathroom": return "Toilet"; case "Puja": return "Puja room"; case "Puja room": return "Puja"; default: return best; }
        }

        static string Floor(Vector3 feet)
        {
            foreach (var hit in Physics.RaycastAll(feet + Vector3.up * 0.5f, Vector3.down, 1.6f))
            {
                string n = hit.collider.name; if (!n.EndsWith("floor")) continue;
                if (n.Contains("Hall") || n.Contains("Passage")) return "Hall"; if (n.Contains("Kitchen")) return "Kitchen"; if (n.Contains("Puja")) return "Puja room"; if (n.Contains("Bath")) return "Bathroom"; if (n.Contains("Toilet")) return "Toilet";
                if (n.Contains("Mother") || n.Contains("C bedroom")) return "Mother's room"; if (n.Contains("Master")) return "Master bedroom";
            }
            return null;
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
