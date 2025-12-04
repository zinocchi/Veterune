using UnityEngine;

public class EnemyDMG : MonoBehaviour
{
    public int health;

    void Update()
    {
        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
    
    public void takeDamage(int damage)
    {
        health -= damage;
        Debug.Log("damage taken");
    }
}
