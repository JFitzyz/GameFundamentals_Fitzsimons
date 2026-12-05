using UnityEngine;
public class EnemyHealth : MonoBehaviour
{

    private SpriteRenderer spriteRenderer;
    public VFXManager vfx;
    private PlayerBullet playerBullet;
    public float enemyHealth = 100f;
    public float maxEnemyHealth = 100f;
    public bool isEnemyDead;
    bool isEnemyHit = false;
    float time = 0.4f;
    public bool updateEnemyHealth = false;
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerBullet = GetComponent<PlayerBullet>();
        vfx = GetComponent<VFXManager>();
    }
    public void Update()
    {
        if (isEnemyHit == true)
        {
            time -= Time.deltaTime;
        }
        if (time < 0)
        {
            isEnemyHit = false;
        }
    }

    public void EnemyDamage(float playerDamage)
    {
        enemyHealth -= playerDamage;
        updateEnemyHealth = true;
        

        if (enemyHealth <= 0 && isEnemyDead == false)
        {
            isEnemyDead = true;
            Destroy(gameObject);
            vfx.EnemyDeadAnim();
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (gameObject.tag == "PlayerBullet")
        {
            isEnemyHit = true;
            vfx.EnemyDeadAnim();
            Destroy(gameObject);
        }
    }  
}
