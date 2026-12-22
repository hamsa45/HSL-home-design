using UnityEngine;

namespace IndirammaHouse
{
    // Hinged door: the GameObject is the hinge; children are the leaf and handle.
    public class Door : MonoBehaviour
    {
        public float openAngle = 90f, speed = 160f;
        public bool isOpen;
        public string label = "door";
        float current;

        public void Toggle() => isOpen = !isOpen;

        void Update()
        {
            current = Mathf.MoveTowards(current, isOpen ? openAngle : 0f, speed * Time.deltaTime);
            transform.localRotation = Quaternion.Euler(0, current, 0);
        }
    }
}
