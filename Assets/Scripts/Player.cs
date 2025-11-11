    using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{

    public float speed = 5;
    public int vida = 3;
    private Rigidbody2D rb2D;

    private float move;

    public float jumForce = 4;
    private bool isGrounded;
    public Transform groundCheck;
    public float groundRadius = 0.1f;
    public LayerMask groundLayer;

    private Animator animator;

    private int coins;
    public TMP_Text textCoins;

    private bool recibiendoDanio;
    private bool atacando;
    public bool muerto;
    public float fuerzaRebote = 3;


    void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (!muerto)
        {
            if (!atacando)
            {
                move = Input.GetAxisRaw("Horizontal");
            rb2D.linearVelocity = new Vector2(move * speed, rb2D.linearVelocity.y);

            if (move != 0 && !recibiendoDanio)
            {
                transform.localScale = new Vector3(Mathf.Sign(move), 1, 1);
            }

            if (Input.GetButtonDown("Jump") && isGrounded && !recibiendoDanio)
            {
                rb2D.linearVelocity = new Vector2(rb2D.linearVelocity.x, jumForce);
            }
            }

            if(Input.GetKeyDown(KeyCode.Z) && !atacando && isGrounded)
            {
                Atacando();
            }
        }

        

        animator.SetFloat("Speed", Mathf.Abs(move));
        animator.SetFloat("VerticalVelocity", rb2D.linearVelocity.y);
        animator.SetBool("isGrounded", isGrounded);
        animator.SetBool("recibeDanio", recibiendoDanio);
        animator.SetBool("Atacando", atacando);
        animator.SetBool("Muerto", muerto);

    }

    public void RecibeDanio(Vector2 direccion, int cantDanio)
    {
        if (!recibiendoDanio)
        {
            recibiendoDanio = true;
            vida -= cantDanio;
            if(vida <= 0)
            {
                muerto = true;
                rb2D.linearVelocity = Vector2.zero;

                if(GameManager.Instance != null){
                    GameManager.Instance.GameOver();
                }
            }
            else
            {
                Vector2 rebote = new Vector2(transform.position.x - direccion.x, 1).normalized;
                rb2D.AddForce(rebote * fuerzaRebote, ForceMode2D.Impulse);
            }
            
        }
        
    }

    public void DesactivaDanio()
    {
        recibiendoDanio = false;
        rb2D.linearVelocity = Vector2.zero;

    }

    public void Atacando()
    {
        atacando = true;
        rb2D.linearVelocity = new Vector2(0, rb2D.linearVelocity.y); // Detiene movimiento horizontal
    }


    public void DesactivaAtaque()
    {
        atacando = false;
    }

    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundLayer);

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.CompareTag("Coin"))
        {
            Destroy(collision.gameObject);
           /** coins++;
            textCoins.text = coins.ToString(); **/
        }

        if (collision.transform.CompareTag("Spikes"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        if(collision.transform.CompareTag("Barrel")){
            Vector2 knockbackDir = (rb2D.position - (Vector2)collision.transform.position).normalized;
            rb2D.linearVelocity = Vector2.zero;
            rb2D.AddForce(knockbackDir * 3, ForceMode2D.Impulse);

            BoxCollider2D[] colliders = collision.gameObject.GetComponents<BoxCollider2D>();
            foreach (BoxCollider2D col in colliders)
            {
                col.enabled = false;
            }

            collision.GetComponent<Animator>().enabled=true;
            Destroy(collision.gameObject, 0.5f);

        }
    }
}
