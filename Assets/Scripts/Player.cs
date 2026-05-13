using System.Collections;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float moveSpeed;
    private Rigidbody2D rb;
    private float horizontalInput;

    public float jumpForce;

    public Transform groundCheck;
    public float groundCheckRadius;
    public LayerMask groundLayers;
    private bool isGrounded;

    private SpriteRenderer sr;

    private Animator anim;

    public Transform attackPoint;
    public float attackRadius;
    public LayerMask enemyLayers;
    public LayerMask bossLayers;

    //dash
    private bool canDash = true;
    private bool isDashing;
    public float dashingPower = 20f;
    public float dashingTime = 0.2f;
    public float dashingCoolDown = 1f;
    public TrailRenderer tr;

    public float attckCooldown = 1f;
    private float nextAttackTime = 0f;
    
    void Start()
    {
        rb=GetComponent<Rigidbody2D>();
        sr=GetComponent<SpriteRenderer>();
        anim =GetComponent<Animator>();
    }

   
    void Update()
    {
        if(isDashing)
        {
            return;
        }

        if(!PauseMenu.instance.isPauesed)
        {

        



        isGrounded = Physics2D.OverlapCircle(groundCheck.position,groundCheckRadius,groundLayers);

       horizontalInput= Input.GetAxis("Horizontal");

        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);

        if(Input.GetButtonDown("Jump") &&  isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                //Audio.instance.PlaySfx(3);
            }

        if(Input.GetKeyDown(KeyCode.LeftShift))
            {
                StartCoroutine(Dash());

            }

        if (rb.linearVelocity.x < 0)
        {
            //sr.flipX = true;
            transform.localScale= new Vector3(-1f,transform.localScale.y,transform.localScale.z);
        }

        else if (rb.linearVelocity.x > 0)
        {
            //sr.flipX = false;
            transform.localScale = new Vector3(1f, transform.localScale.y, transform.localScale.z);
        }

        if(Input.GetMouseButtonDown(0) && Time.time >= nextAttackTime) 
        {
            Attack();
            BossAttack();
            nextAttackTime = Time.time + 1f / attckCooldown;

            }
        }


        anim.SetBool("isGrounded",isGrounded);
        anim.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
    }

    void Attack()
    {
        anim.SetTrigger("Attack");

        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRadius, enemyLayers);

        foreach(Collider2D enemy in hitEnemies)
        {
            enemy.GetComponent<Enemy>().TakeDamage(); 

        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
    }

    void BossAttack()
    {
        anim.SetTrigger("Attack");
        Collider2D[] hitBossenemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRadius, bossLayers);

        foreach(Collider2D bossenemy in hitBossenemies)
        {
            bossenemy.GetComponent<Boss>().TakeDamage();
        }
    }

    IEnumerator Dash()
    {
        canDash = false;
        isDashing = true;
        float originalGravity = rb.gravityScale;
        rb.gravityScale = 0;
        float dashingDirection =Mathf.Sign (transform.localScale.x);
        rb.linearVelocity = new Vector2(dashingDirection * dashingPower, 0f);
        tr.emitting = true;
        yield return new WaitForSeconds(dashingTime);
        tr.emitting = false;
        rb.gravityScale=originalGravity;
        isDashing = false;
        yield return new WaitForSeconds(dashingCoolDown);
        canDash = true;

    }
}
