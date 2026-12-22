using UnityEngine;

namespace IndirammaHouse
{
    public class Spin : MonoBehaviour
    {
        public float degreesPerSecond = 400f;
        public bool on = true;
        void Update() { if (on) transform.Rotate(0, degreesPerSecond * Time.deltaTime, 0, Space.Self); }
    }
}
