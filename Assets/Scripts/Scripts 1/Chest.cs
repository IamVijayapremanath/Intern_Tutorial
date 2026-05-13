using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace NewGame
{
    public class Chest : MonoBehaviour, IInteractable
    {
        public void Interact()
        {
            Debug.Log("Chest opened: You found a treasure!");
        }
       
    }
}
