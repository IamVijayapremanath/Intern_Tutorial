using UnityEngine;

public class EnumState : MonoBehaviour
{

    enum Activities { Walk, Jumb, run,shoot };

    [SerializeField] Activities activity;
    void Start()
    {
       Debug.Log("Activity: " + activity);
    }

}
