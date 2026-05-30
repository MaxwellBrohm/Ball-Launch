using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class cameramove : MonoBehaviour
{
    // Start is called before the first frame update
    public float MaxSpeed = 10f;
    public float StartingSpeed = 2f;
    void Start()
    {
        GetComponent<Rigidbody2D>().AddForce (new Vector2(0f, StartingSpeed));
    }

    // Update is called once per frame
    void Update()
    {
       
        if (GetComponent<Rigidbody2D>().velocity.y <= MaxSpeed)
        {
            GetComponent<Rigidbody2D>().AddForce (new Vector2(0f, 0.005f));
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Normal")
       {
        FindObjectOfType<GameManager>().DeductPlatform();
       }
       if (collision.gameObject.tag == "Bounce")
       {
        FindObjectOfType<GameManagerBounce>().DeductPlatform();
       }
        if (collision.gameObject.tag == "Ice")
       {
        FindObjectOfType<GameManagerIce>().DeductPlatform();
       }
       if (collision.gameObject.tag == "Ice1")
       {
        FindObjectOfType<GameManagerIce1>().DeductPlatform();
       }
       if (collision.gameObject.tag == "Slime")
       {
        FindObjectOfType<GameManagerSlime>().DeductPlatform();
       }
       if (collision.gameObject.tag == "Ball")
       {
        int sceneIndex = SceneManager.GetActiveScene().buildIndex;
        EndGame.Score = FindObjectOfType<Score>().time.ToString("F0");
        SceneManager.LoadScene(sceneIndex + 1);
       }
        Destroy(collision.gameObject);
       
    }
}
 