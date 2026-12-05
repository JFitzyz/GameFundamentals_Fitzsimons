using UnityEngine.UI;
using UnityEngine;

public class HUD : MonoBehaviour
{
    public Image healthBar;
    public Image enemyHealthBar;
    private Health healthScript;
    private EnemyHealth enemyHealth;
    void Start()
    {
        healthScript = GetComponent<Health>();
        enemyHealth = GetComponent<EnemyHealth>();
    }

    void Update()
    {
        if (healthScript.updateHealth == true)
        {
            healthBar.fillAmount = healthScript.health / healthScript.maxHealth;
            healthScript.updateHealth = true;
        }
    }
}
