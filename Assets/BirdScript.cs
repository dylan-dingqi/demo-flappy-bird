using UnityEngine;
using UnityEngine.InputSystem;

public class BirdScript : MonoBehaviour
{
    public Rigidbody2D rb;
    InputAction jumpAction;
    public float jumpForce = 5f;
    public LogicScript gameLogic;
    private bool isAlive = true;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("BirdScript has started.");
        jumpAction = InputSystem.actions.FindAction("Jump");
        gameLogic = GameObject.FindGameObjectsWithTag("Logic")[0].GetComponent<LogicScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if (jumpAction.WasPressedThisFrame() && isAlive)
        {
            rb.linearVelocityY = jumpForce;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        gameLogic.gameOver();
        isAlive = false;
    }

    // void OnCollision(Collider2D collision)
    // {
    //     if (collision.gameObject.CompareTag("ScoreZone"))
    //     {
    //         // gameLogic.addScore();
    //         // Debug.Log("Score Zone Triggered");
    //     }
    //     else
    //         gameLogic.gameOver();
    // }
}
