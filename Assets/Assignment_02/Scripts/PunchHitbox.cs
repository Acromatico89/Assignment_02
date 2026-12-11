using UnityEngine;

public class PunchHitbox : MonoBehaviour
{
    public int damage = 50;

    void OnTriggerEnter2D(Collider2D other)
    {
        // ignore the enemy attack range (trigger), only hit the body collider
        if (other.isTrigger) return;

        EnemyController enemy = other.GetComponent<EnemyController>();
        if (enemy != null)
            enemy.TakeHit(damage);
    }
}
