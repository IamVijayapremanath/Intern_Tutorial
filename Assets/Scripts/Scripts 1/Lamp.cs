using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace NewGame
{
    public class Lamp : MonoBehaviour, IInteractable
    {
        public void Interact()
        {
            Debug.Log("Lamp toggled: Light turned On/Off!");
        }
    }
}
