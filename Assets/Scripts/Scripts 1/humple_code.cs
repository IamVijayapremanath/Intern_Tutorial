using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class humplecode : MonoBehaviour
{

    int health = 100; 

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) // input
        {
            health -= 10; // logic 
            Debug.Log("Health: " + health);
        }
    }

    //here we input and logic in same code 
}


