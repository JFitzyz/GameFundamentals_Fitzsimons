using UnityEngine;
using UnityEngine.InputSystem;

public class CharAnim : MonoBehaviour
{

    public SpriteRenderer charShoot;
    public SpriteRenderer charNorm;
    public PlayerCharacterControls controls;
    public GameObject player;
    public float delay = 0.5f;
    void Start()
    {
        charShoot = GetComponent<SpriteRenderer>();
        charNorm = GetComponent<SpriteRenderer>();
        controls = GetComponent<PlayerCharacterControls>();
    }
    void Update()
    {
        delay += Time.deltaTime;

        if (controls.attackAction.WasPressedThisFrame())
        {
            AnimShoot();
        }
        if (delay >= 0.5f && !controls.attackAction.WasPressedThisFrame())
        {
            charNorm.GetComponent<SpriteRenderer>().enabled = true;
            delay = 0f;
        }
    }

    void AnimShoot()
    {
        if (controls.attackAction.WasPressedThisFrame())
        {
            charShoot.GetComponent<SpriteRenderer>().enabled = true;
            charNorm.GetComponent<SpriteRenderer>().enabled = false;
        }
        else
        {
            charShoot.GetComponent<SpriteRenderer>().enabled = false;
            charNorm.GetComponent<SpriteRenderer>().enabled = true;
        }
    }
}
