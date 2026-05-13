using NewGame;
using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TestTools;

public class DirectionTest
{
    [Test]
    public void EditmodeSimplePasses()
    {
        GameObject player = new GameObject();

        var controller =player.AddComponent<NewGame.PlayerController>();

        float exceptedSpeed = 5f;

        Assert.AreEqual(exceptedSpeed, controller.speed);
    }

    [UnityTest]
    public IEnumerator EditmodeWithEnumeratorPasses()
    {
        GameObject player = new GameObject();

        Rigidbody2D rb = player.AddComponent<Rigidbody2D>();
        player.GetComponent<Rigidbody2D>().gravityScale = 0;
        var controller = player.AddComponent<PlayerController>();
        player.transform.position = Vector3.zero;



        yield return null;

        Assert.IsNotNull(controller);
        Assert.IsNotNull(player.GetComponent<Rigidbody2D>());
    }

}
