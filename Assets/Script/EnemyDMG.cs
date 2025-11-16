using UnityEngine;

public class EnemyDMG : MonoBehaviour
{
    public int health;

    void Update()
    {
        
    }
    
    public void takeDamage(int damage)
    {
        health -= damage;
        Debug.Log("damage taken");
    }
}
