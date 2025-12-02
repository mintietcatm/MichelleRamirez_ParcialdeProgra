using UnityEngine;
using UnityEngine.SceneManagement;

public class Personaje : MonoBehaviour
{
    public float fuerzaSalto = 6f;
    bool isGrounded = true;
    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {

        if (Input.GetKeyDown(KeyCode.W) && isGrounded)
        {
            rb.AddForce(new Vector2(0, fuerzaSalto), ForceMode2D.Impulse);
            isGrounded = false;
        }

       
     
    }

    void OnCollisionEnter2D(Collision2D colision)
    {
        if (colision.gameObject.tag == "ground")
        {
            isGrounded = true;
        }

        if (colision.gameObject.tag == "obstaculo")
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}