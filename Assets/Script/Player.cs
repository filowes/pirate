using System.Transactions;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float speed = 5f; //скорость персонажа
    public float jumpForce = 8f; //сила прыжка
    private Rigidbody2D rb;//подключение физики 
    private float horis; //переменная для семейства клавиш
    public Transform groundCheck;
    private float groundCheckRadius = 0.1f;
    public LayerMask groundMask;
    public bool isGround;
    private Animator anim;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); // получение физики
        anim = GetComponent<Animator>(); // получение анимации
    }   
    void Update()
    {
        horis = Input.GetAxis("Horizontal"); // добавили кнопки вправо и влево

        rb.linearVelocity = new Vector2(horis * speed, rb.linearVelocity.y);
        Flip();
        isGround = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundMask);
        if (Input.GetKeyDown(KeyCode.Space) && isGround) 
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
        anim.SetFloat("speed", Mathf.Abs(horis));
        anim.SetBool("isground", isGround);
    }
    private void Flip()
    {
        if (horis > 0)
        {
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
        else if (horis < 0) 
        {
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }

}
