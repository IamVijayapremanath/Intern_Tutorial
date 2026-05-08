using UnityEngine;
using System.Collections;

public class Example : MonoBehaviour
{
    void Start()
    {
        StartCoroutine(MyCoroutine());
    }

    IEnumerator MyCoroutine()
    {
        Debug.Log("Start");

        yield return new WaitForSeconds(2f);

        Debug.Log("After 2 Seconds");
    }
}