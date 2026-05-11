using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Documents : MonoBehaviour
{

    public int _weight = 100;
    // Start is called before the first frame update
    
    public bool isGrounded => transform.position.y == 0;
    public bool isweightDown => _weight > 100;

    public bool CanJump => isGrounded && isweightDown;

    // Update is called once per frame
    void Update()
    {
        // in the function
        /*
                if(Input.GetKeyDown(KeyCode.Space) && transform.position.y == 0 && _weight > 100)
                {
                    Debug.Log("Space key was pressed.");
                }

                */

        if (Input.GetKeyDown(KeyCode.Space) && CanJump)
        {
            Debug.Log("Space key was pressed.");
        }
    }
}
