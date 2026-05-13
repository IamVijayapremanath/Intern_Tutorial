using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using NewGame;

public class Unity_move_Test
{
    [UnityTest]
    public IEnumerator Player_MovesUp_WhenSimulated()
    {
        SimulationMode2D originalMode = Physics2D.simulationMode;
        Physics2D.simulationMode = SimulationMode2D.Script;

        GameObject playerObj = new GameObject("TestPlayer");
        Rigidbody2D rb = playerObj.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.bodyType = RigidbodyType2D.Dynamic;

        var controller = playerObj.AddComponent<PlayerController>();
        controller.speed = 10f;

        yield return null; 

        Vector2 startPos = playerObj.transform.position;

        
        for (int i = 0; i < 10; i++)
        {
            rb.velocity = Vector2.up * controller.speed;
            Physics2D.Simulate(Time.fixedDeltaTime);
            yield return null;
        }

        float endY = playerObj.transform.position.y;
        Debug.Log($"Start Y: {startPos.y}, End Y: {endY}");

        Physics2D.simulationMode = originalMode;

        Assert.Greater(endY, startPos.y, "Player should have moved up!");

        Object.Destroy(playerObj);
    }
}