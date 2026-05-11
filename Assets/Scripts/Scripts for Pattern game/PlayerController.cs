using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public GridManager gridManager;
    public Transform goal;

    public float moveDuration = 0.2f;
    public float jumpHeight = 0.5f;

    private Vector2Int gridPosition;
    private bool isMoving = false;


    void Start()
    {
        gridPosition = gridManager.WorldToGrid(transform.position);
        transform.position = gridManager.GridToWorld(gridPosition);
    }

    void Update()
    {
        if (isMoving) return;

        Vector2Int direction = Vector2Int.zero;

        if (Input.GetKeyDown(KeyCode.W)) direction = Vector2Int.up;
        if (Input.GetKeyDown(KeyCode.S)) direction = Vector2Int.down;
        if (Input.GetKeyDown(KeyCode.A)) direction = Vector2Int.left;
        if (Input.GetKeyDown(KeyCode.D)) direction = Vector2Int.right;

        if (direction != Vector2Int.zero)
        {
            TryMove(direction);
        }
    }
    void TryMove(Vector2Int direction)
    {


        Vector2Int target = gridPosition + direction;

        if (!gridManager.IsInsideGrid(target))
            return;

        StartCoroutine(Move(target));
    }

    IEnumerator Move(Vector2Int target)
    {
        isMoving = true;

        Vector3 start = transform.position;
        Vector3 end = gridManager.GridToWorld(target);

        float t = 0;

        while (t < 1)
        {
            t += Time.deltaTime / moveDuration;

            Vector3 pos = Vector3.Lerp(start, end, t);
            pos.y += Mathf.Sin(t * Mathf.PI) * jumpHeight;

            transform.position = pos;
            yield return null;
        }
        transform.position = end;
        gridPosition = target;

        CheckWin();

    isMoving = false;
    }

    void CheckWin()
{
    Vector2Int goalGrid = gridManager.WorldToGrid(goal.position);

    if (gridPosition == goalGrid)
    {
        Debug.Log("YOU WIN 🎉");
    }
    }
}