// Web version only: the start page says which language and which room (Assets/WebGLTemplates/Indiramma/index.html), the app tells the page when the language changes.
using System.Collections;
using UnityEngine;
using UnityEngine.Scripting;

namespace IndirammaHouse
{
    public class HousePage : MonoBehaviour
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern void HouseLanguage(int english);
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Begin() { var g = new GameObject("House page"); DontDestroyOnLoad(g); g.AddComponent<HousePage>(); }
#else
        static void HouseLanguage(int english) { }
#endif
        public static void Tell(bool english) => HouseLanguage(english ? 1 : 0);

        // called by the page
        [Preserve] public void Language(string code) => Te.SetEnglish(code == "en");
        [Preserve] public void Enter(string place) => StartCoroutine(Go(place));

        IEnumerator Go(string place)
        {
            while (!FindAnyObjectByType<HouseMenu>()) yield return null;
            yield return null;
            if (place == "Other house") HouseSwitch.Go(false); else HouseMenu.GoTo(place);
        }
    }
}
