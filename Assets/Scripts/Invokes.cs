using UnityEngine;

public class Invokes : MonoBehaviour
{
    void Start()
    {
        Invoke("ShowMessage", 2f);

        InvokeRepeating("PrintHello", 1f, 2f);


    }

    void ShowMessage()
    {
        Debug.Log("Hello");
    }

    void PrintHello()
    {
        Debug.Log("Repeated Hello");
    }
}
