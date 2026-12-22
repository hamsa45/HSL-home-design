// The signboard outside the gate that leads to the other house. It hides itself when only one house is in the app.
using UnityEngine;

namespace IndirammaHouse
{
    public class HouseSign : MonoBehaviour
    {
        void Start() { if (HouseSwitch.Other == null) gameObject.SetActive(false); }
    }
}
