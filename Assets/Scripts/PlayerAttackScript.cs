using UnityEngine;

public class PlayerAttackScript : MonoBehaviour
{
    [SerializeField] private ParticleSystem enemyDiePS;
    
    BoxCollider2D feetCollider;
    PlayerMovement playerMovement;
    private AudioManager audioManager;
    //private 

    void Start()
    {
        feetCollider = GetComponent<BoxCollider2D>();
        playerMovement = GetComponent<PlayerMovement>();
        audioManager = GetComponent<AudioManager>();
    }


    void OnCollisionEnter2D(Collision2D collision)
    {
        if (feetCollider.IsTouchingLayers(LayerMask.GetMask("Platform")) ||
            feetCollider.IsTouchingLayers(LayerMask.GetMask("Bounce")))
        {
            playerMovement.setGrounded(true);
        }
        else if(feetCollider.IsTouchingLayers(LayerMask.GetMask("Enemy")))
        {
            if (enemyDiePS != null)
            {
                enemyDiePS.Play();
                audioManager.EnemyDieAudio();
            }
            Destroy(collision.gameObject, 0.1f);
        }
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (feetCollider.IsTouchingLayers(LayerMask.GetMask("Platform")) ||
            feetCollider.IsTouchingLayers(LayerMask.GetMask("Bounce")))
        {
            playerMovement.setGrounded(true);
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (!feetCollider.IsTouchingLayers(LayerMask.GetMask("Platform")) ||
            !feetCollider.IsTouchingLayers(LayerMask.GetMask("Bounce")))
        {
            playerMovement.setGrounded(false);
        }
    }
}
