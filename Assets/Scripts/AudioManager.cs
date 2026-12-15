using UnityEngine;

public class AudioManager : MonoBehaviour
{

    public EnemyHealth enemyHealth;
    public EnemyController enemyController;
    public PlayerCharacterControls controls;
    public GameOverScreen gameOverScreen;
    public GameObject playerCharacter;
    public AudioSource shootSound;
    public AudioSource gameOver;
    public AudioSource enemyDeath;

    public AudioSource enemyShoot;
    public AudioSource levelWon;
    public AudioSource projectileHit;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemyHealth = GetComponent<EnemyHealth>();
        gameOverScreen = GetComponent<GameOverScreen>();
        controls = GetComponent<PlayerCharacterControls>();
        
    }

    // Update is called once per frame
    //void Update()
    //{
    //    if (enemyHealth.enemyHealth <= 0 /*&& enemyHealth.isEnemyDead == false*/)
    //    {
    //        enemyDeath.Play();
    //        Debug.Log("ARE YOU PLAYING????");
    //    }
    //}

    public void EnemyDeadSound()
    {
        enemyDeath.enabled = true;
    }
    void ShootSound()
    {
        if (controls.attackAction.WasPressedThisFrame())
        {
            controls.playerShoot.Play();
            Debug.Log("Shoot sound played!");
        }
    }
    void EnemyShootSound()
    {
        if (gameObject.tag == "EnemyBullet")
        {
            Debug.Log("Audio playing!");
            enemyShoot.Play();
        }
    }

}
