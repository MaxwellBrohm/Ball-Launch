using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{   
    public GameObject SlimeParticles;
    public float moveSpeed = 10f;
    public float moveMultiplier = 1f;
    public float slideSpeed = 10f;
    public float slidedown = 1f;
    public float JumpDivider = 1f;
    public Rigidbody2D rb;

    private float moveX;
    private float moveY;
    public float JumpSpeed;
    bool CollisionWithPlatform;
    bool onIce;
    bool onIce1;

    // Start is called before the first frame update
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        moveX = Input.GetAxis("Horizontal") * moveSpeed * moveMultiplier;
         if(Input.GetKeyDown("space"))
        {
            if(CollisionWithPlatform == true)
            {
            GetComponent<AudioSource>().Play();
            gameObject.GetComponent<Rigidbody2D>().AddForce (new Vector2(0f, JumpSpeed / JumpDivider));
            }
        }
    }

    private void FixedUpdate()
    {
        Vector2 velocity = rb.velocity;
        velocity.x = moveX;
        if (onIce)
        {
            velocity.y -= slidedown;
            velocity.x += slideSpeed;
        }
        if (onIce1)
        {
            velocity.y -= slidedown;
            velocity.x -= slideSpeed;
        }
        rb.velocity = velocity;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
       CollisionWithPlatform = true;
       if (collision.gameObject.tag == "Ice")
       {
        moveMultiplier = 2;
        onIce = true;
       }
        if (collision.gameObject.tag == "Ice1")
       {
        moveMultiplier = 2;
        onIce1 = true;
       }
       if (collision.gameObject.tag == "Slime")
       {
        moveMultiplier = 0.5f;
        JumpDivider = 2;
        Vector3 position = new Vector3(transform.position.x, transform.position.y - 0.2f, transform.position.z);
        GameObject Effect = Instantiate (SlimeParticles, position, Quaternion.identity);
        Destroy(Effect, 1);
       }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        CollisionWithPlatform = false;
        if (collision.gameObject.tag == "Ice")
       {
        moveMultiplier = 1;
        onIce = false;
       }
        if (collision.gameObject.tag == "Ice1")
       {
        moveMultiplier = 1;
        onIce1 = false;
       }
        if (collision.gameObject.tag == "Slime")
       {
        moveMultiplier = 1;
        JumpDivider = 1;
       } 
    }
}
