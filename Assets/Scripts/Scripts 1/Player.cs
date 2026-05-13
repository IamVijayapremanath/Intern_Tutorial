using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    PlayerLogic playerLogic = new PlayerLogic();

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) // input
        {
            playerLogic.Damage(10);
            Debug.Log("Player took damage!");
        }
    }

    // Here we have input system only
}

