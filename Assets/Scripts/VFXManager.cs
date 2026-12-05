using UnityEngine;

public class VFXManager : MonoBehaviour
{
    public EnemyHealth enemyHealth;
    public Animation enemyDeadAnim;
    void Start()
    {
        enemyHealth = GetComponent<EnemyHealth>();
        enemyDeadAnim = GetComponent<Animation>();
    }
    public void EnemyDeadAnim()
    {
        if (enemyHealth.enemyHealth <= 0)
        {
            enemyDeadAnim.enabled = true;
            enemyDeadAnim.Play();
            Debug.Log("Enemy died and kaboomed!");
        }
        if (enemyHealth.enemyHealth >= 1)
        {
            enemyDeadAnim.enabled = false;
            Debug.Log("Enemy is ticking timebomb");
        }
        
    }
}
