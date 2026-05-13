using UnityEngine;
using UnityEngine.Rendering;

public class Enemy : MonoBehaviour
{
    public Transform pointA, pointB;
    public int speed;
    private Vector3 currentTarget;

    private SpriteRenderer sr;

    public int currentHealth;
    public int maxHealth;
    public int damageAmaount;

    private Animator anim;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        currentHealth = maxHealth;
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position == pointA.position)
        {
            currentTarget = pointB.position;
            sr.flipX = false;
        }
        else if (transform.position == pointB.position)
        {
            currentTarget = pointA.position;
            sr.flipX=true;
        }



        transform.position= Vector3.MoveTowards(transform.position,currentTarget, speed * Time.deltaTime);

    }

    public void TakeDamage()
    {
        currentHealth -= damageAmaount;

        if (currentHealth < 0)
        {
            Die();
        }
    }

    void Die()
    {
        anim.SetBool("isDead", true);
        GetComponent<Collider2D>().enabled = false;
        this.enabled = false;
        Audio.instance.PlaySfx(2);

        Debug.Log("Enemy is Dead");
    }
}
