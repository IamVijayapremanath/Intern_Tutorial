using System;
using UnityEngine;

public class Events : MonoBehaviour
{

    public static Action OnplayerDead; 

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            Debug.Log("Key K pressed");
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Player is dead");
        OnplayerDead?.Invoke();
    }
}
