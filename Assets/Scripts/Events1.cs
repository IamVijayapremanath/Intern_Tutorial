using UnityEngine;
using UnityEngine.Events;

public class Events1 : MonoBehaviour
{

    public UnityEvent OnPlayerDead;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            Die();
        }
    }

    void Die() {
        Debug.Log("Player is dead");
        OnPlayerDead?.Invoke();
    }
}
