using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerLogic : MonoBehaviour
{
    int health = 100;
    public void Damage(int amount)
    {
        health -= amount;
    }


    //Here we have the logic
}
