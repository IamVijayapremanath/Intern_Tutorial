using UnityEngine;

public class GameManager : MonoBehaviour
{
    private void OnEnable()
    {
        Events.OnplayerDead += ShowGameOver;
    }

    private void OnDisable()
    {
        Events.OnplayerDead -= ShowGameOver;
    }

    void ShowGameOver()
    {
        Debug.Log("Game Over");
    }
}
