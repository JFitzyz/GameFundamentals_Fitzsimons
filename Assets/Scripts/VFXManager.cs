using UnityEngine;

public class VFXManager : MonoBehaviour
{
    public EnemyHealth enemyHealth;
    public Animation enemyDeadAnim;
    void Start()
    {
        enemyHealth = GetComponent<EnemyHealth>();
        enemyDeadAnim = GetComponent<Animation>();
        EnemyDeadAnim();
    }
    public void EnemyDeadAnim()
    {
        if (gameObject.tag == "PlayerBullet")
        {
            enemyDeadAnim.enabled = true;
            enemyDeadAnim.Play();
            Debug.Log("Enemy died and kaboomed!");
        }

        // TRY USING PLAYER BULLET INSTEAD OF ENEMY HEALTH!
    }

    public void OnCollisionEnter2D(Collision2D other)
    {
        if (gameObject.tag == "PlayerBullet")
        {
            EnemyDeadAnim();
        }
    }
}
