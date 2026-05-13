using System.Collections;
using UnityEngine;

public class Boss : MonoBehaviour
{
    private GameObject player;
    public float detectingRange;

    public float timeBetweenAttacs = 0.5f;
    private Animator anim;

    public float moveSpeed;
    public float attackRange = 2f;
    private bool isAttacking = false;

    public int currentHealth;
    public int maxHealth;
    public int damageAmount;
    void Start()
    {
        currentHealth = maxHealth;
        player = GameObject.FindGameObjectWithTag("Player");
        anim = GetComponent<Animator>();
    }

    
    void Update()
    {
        float distance = Vector2.Distance(transform.position,player.transform.position);
        Debug.Log(distance);

        if (distance < detectingRange)
        {
            anim.SetBool("PlayerInRange", true);

            if(distance <= attackRange && !isAttacking)
            {
                StartCoroutine(AttackAfterDelay());
            }
            else if(!isAttacking)
            {
                MoveTowardsPlayer(); 
            }
        }
        else
        {
            anim.SetBool("PlayerInRange", false);
        }

    }

    IEnumerator AttackAfterDelay()
    {
        isAttacking = true;
        anim.SetTrigger("Attack");

        yield return new WaitForSeconds(timeBetweenAttacs);
        isAttacking = false;
    }



    private void MoveTowardsPlayer()
    {
        Vector2 playerPosition = new Vector2(player.transform.position.x, transform.position.y);
        Vector2 direction = (playerPosition - (Vector2)transform.position).normalized;

        FlipSprite(direction.x);

        transform.Translate(direction*moveSpeed*Time.deltaTime);
    }

    private void FlipSprite(float directionX)
    {
        if (directionX > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);

        }
        else if(directionX <0)
        { 
            transform.localScale = new Vector3(-1, 1, 1);
        }
    }

    public void TakeDamage()
    {
        currentHealth -= damageAmount;
        if(currentHealth < 0)
        {
            Die();
        }
    }

    void Die()
    {
        anim.SetBool("isDead", true);
        GetComponent<Collider2D>().enabled = false;
        this.enabled = false;
        Destroy(gameObject, 1f);
        Audio.instance.PlaySfx(2);
        Debug.Log("Boss is Dead");
    }

     
}
