using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Movment : MonoBehaviour
{
    public float moveSpeed = 5f;
    Rigidbody2D rb;
    Animator anim;
    bool isGrounded;
    bool isGrounded1;
    bool isGrounded2;
    bool isGrounded3;
    bool isEnemyed;
    bool isEnemyed1;
    bool isEnemyed2;
    bool isEnemyed3;
    float moveInput;
    public Transform feetPos;
    public Transform upPos;
    public Transform upPos1;
    public Transform upPos2;
    public float checkRadius;
    public LayerMask whatIsGround;
    public LayerMask whatIsEnemy;
    public float jumpForce;

    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }


    void Update()
    {

        isGrounded = Physics2D.OverlapCircle(feetPos.position, checkRadius, whatIsGround);
        isEnemyed = Physics2D.OverlapCircle(feetPos.position, checkRadius, whatIsEnemy);
        isEnemyed1 = Physics2D.OverlapCircle(feetPos.position, checkRadius, whatIsEnemy);
        isEnemyed2 = Physics2D.OverlapCircle(feetPos.position, checkRadius, whatIsEnemy);
        isEnemyed3 = Physics2D.OverlapCircle(feetPos.position, checkRadius, whatIsEnemy);

        isGrounded1 = Physics2D.OverlapCircle(upPos.position, checkRadius, whatIsGround);
        isGrounded2 = Physics2D.OverlapCircle(upPos1.position, checkRadius, whatIsGround);
        isGrounded3 = Physics2D.OverlapCircle(upPos2.position, checkRadius, whatIsGround);

        if (isGrounded1 == true || isGrounded2 == true || isGrounded3 == true || isEnemyed == true || isEnemyed1 == true || isEnemyed2 == true || isEnemyed3 == true)
        {
            string currentSceneName = SceneManager.GetActiveScene().name;
            SceneManager.LoadScene(currentSceneName);
        }

        if (isGrounded == true && Input.GetKeyDown(KeyCode.Space))
        {
            rb.velocity = Vector2.up * jumpForce;
        }

        moveInput = Input.GetAxisRaw("Horizontal");

        if (moveInput == 0)
        {
            anim.SetBool("is runing", false);
        }
        else
        {
            anim.SetBool("is runing", true);
        }

        if (moveInput > 0)
        {
            transform.eulerAngles = new Vector3(0, 0, 0);
        }
        else if (moveInput<0)
        {
            transform.eulerAngles = new Vector3(0, 180, 0);
        }
    }
    void FixedUpdate()
    {
        rb.velocity = new Vector2(moveInput * moveSpeed,  rb.velocity.y);
    }
}
