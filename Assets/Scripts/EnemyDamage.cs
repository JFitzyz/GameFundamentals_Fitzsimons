using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    public float damage = 5;
    void OnCollisionEnter2D(Collision2D collider)
    {
        collider.collider.GetComponent<Health>()?.Damage(damage);
    }
}
