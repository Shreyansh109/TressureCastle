using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    Animator animator;
    Vector2 movementInput;
    //Vector2 playerMovement;

    bool isGrounded = false;
    bool isJump;
    bool isLadder = false;
    bool isAlive = true;

    Rigidbody2D rb;


    [SerializeField] GameObject canvasPressClimb;

    void OnEnable()
    {
        Time.timeScale = 1f;
    }

    void OnLevelLoaded(Scene scene, LoadSceneMode mode)
    {
        Time.timeScale = 1f;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        Run();
        Fall();
        Climb();
    }

    public void OnMove(InputValue value)
    {
        if (!isAlive) return;
        movementInput = value.Get<Vector2>();
        //character flip according to movement direction
        if(movementInput.x != 0)
        {
            ChangeDirection(value);
            animator.SetBool("isRunning", true);
        }
        else
        {
            animator.SetBool("isRunning", false);
        }
    }

    void OnJump(InputValue value)
    {
        if (!isAlive) return;
        if (isGrounded && value.isPressed)
        {
            rb.linearVelocityY = 7f;
            print(isGrounded);
            isJump = true;
        }

        if (!value.isPressed)
        {
            isJump = false;
            print("isJump: " + isJump);
        }
    }

    void ChangeDirection(InputValue value)
    {
        movementInput = value.Get<Vector2>();
        if(movementInput.x != 0 && (gameObject.transform.localScale.x / movementInput.x) <0)
        {
            gameObject.transform.localScale = new Vector3(-gameObject.transform.localScale.x,
                                                           gameObject.transform.localScale.y,
                                                           gameObject.transform.localScale.z);
        }
    }

    void Run()
    {
        if (!isAlive) return;
        //playerMovement = new Vector2(movementInput.x, 0f);
        rb.linearVelocityX = movementInput.x * 3f;
        // rb.linearVelocityY = 2f;
    }

    void Fall()
    {
        //character fall down when not grounded, by increasing the downward velocity
        if (!isGrounded && !isJump && !isLadder)
        {
            rb.linearVelocityY = -7f;
        }else if(isGrounded && !isJump && !isLadder)
        {
            rb.linearVelocityY = 0f;
        }
    }

    void Climb()
    {
        //print("isLadder: " + isLadder + " movementInput.y: " + movementInput.y + " isJump: " + isJump);
        if (isLadder && movementInput.y > 0f)
        {
            rb.linearVelocityY = 3f;
            animator.SetBool("isClimbing", true);
            //rb.gravityScale = 0f;
        }else if (isLadder && movementInput.y < 0f)
        {
            rb.linearVelocityY = -3f;
            animator.SetBool("isClimbing", true);
            //rb.gravityScale = 0f;
        }
        else if (isLadder && movementInput.y == 0f)
        {
            //rb.linearVelocityY = 0f;
            animator.SetBool("isClimbing", false);
            //rb.gravityScale = 0f;
        }
    }

    public bool getAlive()
    {
        return isAlive;
    }

    public void setAlive(bool alive)
    {
        isAlive = alive;
    }

    public void setGrounded(bool grounded)
    {
        isGrounded = grounded;

    }

    public bool getJump()
    {
        return isJump;
    }


    void OnTriggerEnter2D(Collider2D collision)
    {
        if (LayerMask.LayerToName(collision.gameObject.layer) == "Climb")
        {
            isLadder = true;
            canvasPressClimb.SetActive(true);
        }
        if (LayerMask.LayerToName(collision.gameObject.layer) == "Water")
        {
            isAlive = false;
        }
        if (LayerMask.LayerToName(collision.gameObject.layer) == "Enemy")
        {
            Destroy(collision.gameObject, 0.1f);
        }
    }

    void OnTriggerStay2D(Collider2D collision)
    {
        if (LayerMask.LayerToName(collision.gameObject.layer) == "Climb")
        {
            isLadder = true;
            canvasPressClimb.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (LayerMask.LayerToName(collision.gameObject.layer) == "Climb")
        {
            isLadder = false;
            rb.linearVelocityY = 0f;
            animator.SetBool("isClimbing", false);
            canvasPressClimb.SetActive(false);
        }
    }
}
