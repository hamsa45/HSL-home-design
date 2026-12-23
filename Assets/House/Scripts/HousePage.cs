// Web version only: the start page (Assets/WebGLTemplates/Indiramma/index.html) is the home screen. It says which language, which house and which room;
// the app tells it when the language changes and when somebody goes back to all houses.
using System.Collections;
using UnityEngine;
using UnityEngine.Scripting;

namespace IndirammaHouse
{
    public class HousePage : MonoBehaviour
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        public const bool Covers = true;
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern void HouseLanguage(int english);
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern void HouseHomePage();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Begin() { var g = new GameObject("House page"); DontDestroyOnLoad(g); g.AddComponent<HousePage>(); }
#else
        public static readonly bool Covers = false;
        static void HouseLanguage(int english) { }
        static void HouseHomePage() { }
#endif
        public static void Tell(bool english) => HouseLanguage(english ? 1 : 0);
        public static void Home() => HouseHomePage();
        public static void Rest(bool on) { if (Covers) UnityEngine.Rendering.OnDemandRendering.renderFrameInterval = on ? 12 : 1; }      // nobody sees the house behind the page: save the battery

        // called by the page
        [Preserve] public void Language(string code) => Te.SetEnglish(code == "en");
        [Preserve] public void Enter(string where) => StartCoroutine(Go(where));      // "scene/place"
        [Preserve] public void Leave() => HouseHome.Show();                           // the back button of the browser

        IEnumerator Go(string where)
        {
            while (!FindAnyObjectByType<HouseMenu>() || HouseSwitch.Busy) yield return null;
            yield return null;
            var w = where.Split('/'); HouseHome.Enter(w[0], w[1]);
        }
    }
}
