using UnityEngine;
using UnityEngine.InputSystem;

public class CharAnim : MonoBehaviour
{

    public SpriteRenderer charShoot;
    public SpriteRenderer charNorm;
    public PlayerCharacterControls controls;
    public GameObject player;
    public float delay = 1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        charShoot = GetComponent<SpriteRenderer>();
        charNorm = GetComponent<SpriteRenderer>();
        controls = GetComponent<PlayerCharacterControls>();
    }

    // Update is called once per frame
    void Update()
    {
        delay += Time.deltaTime;

        if (controls.attackAction.WasPressedThisFrame())
        {
            AnimStart();
        }
        if (delay >= 1 && !controls.attackAction.WasPressedThisFrame())
        {
            charNorm.GetComponent<SpriteRenderer>().enabled = true;
            delay = 0f;
        }
    }

    void AnimStart()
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
