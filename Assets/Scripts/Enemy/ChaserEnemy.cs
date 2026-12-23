using UnityEngine;

public class ChaserEnemy : EnemyBase
{
    private void FixedUpdate()
    {
        if (isDead || IsKnockedBack || playerTransform == null || data == null) return;

        Vector2 dir = ((Vector2)(playerTransform.position - transform.position)).normalized;
        rb.linearVelocity = dir * data.moveSpeed;
    }
}