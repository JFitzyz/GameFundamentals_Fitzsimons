using UnityEngine;

public class AudioManager : MonoBehaviour
{

    public EnemyHealth enemyHealth;
    public PlayerCharacterControls controls;
    public GameOverScreen gameOverScreen;
    public GameObject playerCharacter;
    public AudioSource shootSound;
    public AudioSource gameOver;
    public AudioSource enemyDeath;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemyHealth = GetComponent<EnemyHealth>();
        gameOverScreen = GetComponent<GameOverScreen>();
        controls = GetComponent<PlayerCharacterControls>();
    }

    // Update is called once per frame
    void Update()
    {
       
    }

    public void EnemyDeadSound()
    {
        if (enemyHealth.enemyHealth <= 0 && enemyHealth.isEnemyDead == false)
        {
            enemyHealth.enemyDeathSound.Play();
        }
    }
    void ShootSound()
    {
        if (controls.attackAction.WasPressedThisFrame())
        {
            controls.playerShoot.Play();
            Debug.Log("Shoot sound played!");
        }
    }

}
