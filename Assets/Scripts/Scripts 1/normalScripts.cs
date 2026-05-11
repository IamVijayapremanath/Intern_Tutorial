using UnityEngine;

public class normalScripts : MonoBehaviour
{

    /*
    public int PlayerHelth = 100; //Pascal case
    private int _enemyCount = 5;  //UnderrScore + CamelCase 
    const int MAX_LEVEL = 10;   // All capital letters


    /*
     if you Wrote the code inside the Start() method, it will be executed once when the game starts.
     if you want to return the values in console you just need to use Debug.Log() method and pass the variable you want to print as an argument.
     
    void Start()
    {
       // Debug.Log("Player Health: " + PlayerHelth);
       // Debug.Log("Enemy Count: " + _enemyCount);
       // Debug.Log("Max Level: " + MAX_LEVEL);

        Jumb();

    }

    
    void Jumb()
    {
       Debug.Log("Player is jumping!");
    }

    */


    private int var = 0;

    private void Start()
    {
        var = Singleton.instance.NonStaticVariable;
        Debug.Log("Value from Singleton: " + var);
    }
}
