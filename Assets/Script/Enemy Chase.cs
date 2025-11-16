using UnityEngine;

public class EnemyChase : MonoBehaviour
{
    public GameObject player;
    public float chaseSpeed;
    private float distance;
 
    void Update()
    {
        distance = Vector2.Distance(transform.position, player.transform.position);
        Vector2 direction = player.transform.position - transform.position;

        if (distance < 8)
        {
            transform.position = Vector2.MoveTowards(this.transform.position, player.transform.position, chaseSpeed * Time.deltaTime);
        }
    }
}
