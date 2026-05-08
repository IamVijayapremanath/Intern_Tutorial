using UnityEngine;

public class GetterSetter : MonoBehaviour
{

    //public int PlayerHealth { get; private set; } 


    [SerializeField]
    private int playerHealth = 10;
    void Start()
    {
        Debug.Log("PLayer Health: " + playerHealth);


        /* PlayerHealth = 100; 
         Debug.Log("Player Health: " + PlayerHealth);


         PlayerHealth = 200;
         Debug.Log("New Player Health: " + PlayerHealth);

         */





    }

    
}
