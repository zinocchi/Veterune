using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyMovement : MonoBehaviour
{
    public float moveSpeed = 3f;               // Movement speed
    public float obstacleAvoidDistance = 1f; // How far to check for obstacles
    public int raysToCheck = 5;                // Number of directions to check for avoidance
    private Transform player;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;
        else
            Debug.LogError("Player not found! Make sure it exists and has the 'Player' tag.");
    }

    void FixedUpdate()
    {
        if (player == null) return;

        Vector2 moveDir = (player.position - transform.position).normalized;

        // If there is an obstacle ahead, find alternative direction
        if (Physics2D.Raycast(rb.position, moveDir, obstacleAvoidDistance, LayerMask.GetMask("Obstacles")))
        {
            moveDir = FindClearDirection(moveDir);
        }

        rb.MovePosition(rb.position + moveDir * moveSpeed * Time.fixedDeltaTime);
    }

    Vector2 FindClearDirection(Vector2 desiredDir)
    {
        // Check multiple directions around the original direction
        float angleStep = 45f; // degrees
        for (int i = 1; i <= raysToCheck; i++)
        {
            float angle = angleStep * i;

            // Rotate clockwise
            Vector2 dirClockwise = RotateVector(desiredDir, angle);
            if (!Physics2D.Raycast(rb.position, dirClockwise, obstacleAvoidDistance, LayerMask.GetMask("Obstacles")))
                return dirClockwise;

            // Rotate counter-clockwise
            Vector2 dirCounter = RotateVector(desiredDir, -angle);
            if (!Physics2D.Raycast(rb.position, dirCounter, obstacleAvoidDistance, LayerMask.GetMask("Obstacles")))
                return dirCounter;
        }

        // No clear path found, stop
        return Vector2.zero;
    }

    Vector2 RotateVector(Vector2 v, float degrees)
    {
        float rad = degrees * Mathf.Deg2Rad;
        float cos = Mathf.Cos(rad);
        float sin = Mathf.Sin(rad);
        return new Vector2(v.x * cos - v.y * sin, v.x * sin + v.y * cos).normalized;
    }
}
