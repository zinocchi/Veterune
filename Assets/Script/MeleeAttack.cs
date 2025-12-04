using UnityEngine;

public class MeleeAttack : MonoBehaviour
{
    public float attackCooldown;
    public float startAttackCooldown;
    public float attackRange;
    public Transform attackPos;
    public LayerMask whatIsEnemies;
    public int damage;

    void Update()
    {
        if (attackCooldown <= 0)
        {
            if (Input.GetMouseButtonDown(0))
            {
                Collider2D[] enemiesToDamage = Physics2D.OverlapCircleAll(attackPos.position, attackRange);
                for (int i = 0; i < enemiesToDamage.Length; i++)
                {
                    enemiesToDamage[i]. GetComponent<EnemyDMG>().takeDamage(damage); 
                }
            }
            attackCooldown = startAttackCooldown;
        }
        else
        {
            attackCooldown -= Time.deltaTime;
        }
    }
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPos.position, attackRange);
    }
}
