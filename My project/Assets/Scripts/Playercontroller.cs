using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.iOS;
using UnityEngine.SceneManagement;
public class Playercontroller : MonoBehaviour
{

    public string playername;
    private Vector2 moveinput;
    public float movespeed = 8f;
    public float jumpforce = 7f;
    private Rigidbody2D rb;
    private Animator myanimator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        myanimator = GetComponent<Animator>();
        myanimator.SetBool("move", false);
    }

    public void OnMove(InputValue value)
    {
        moveinput = value.Get<Vector2>();
    }

    public void OnJump(InputValue value)
    {
        if (value.isPressed)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpforce);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.name == "Death")
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        else
        {
            SceneManager.LoadScene("PlayScene_" + collision.name);
        }

    }

    // Update is called once per frame
    void Update()
    {
        if(moveinput.x > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
        else if (moveinput.x < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }  
        transform.position += new Vector3(moveinput.x, 0, 0) * movespeed * Time.deltaTime;

        if(moveinput.magnitude > 0)
        {
            myanimator.SetBool("move", true);
        }
        else
        {
            myanimator.SetBool("move", false);
        }
        transform.Translate(Vector3.right * movespeed * moveinput * Time.deltaTime);  
    }
}
