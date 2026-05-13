using UnityEngine;

public class Playerhealth : MonoBehaviour
{
    public int currentHealth;
    public int maxHealth;
    //public int damageAmount;

    public static Playerhealth instance;
    public Healthbar healthbar;

    public float immortalTime;
    public float immortalCounter;
    private SpriteRenderer sr;

    private Vector2 checkPoint;

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        currentHealth = maxHealth;
        healthbar.SetMaxHealth(currentHealth);
        sr = GetComponent<SpriteRenderer>();

        if (LevelReset.instance != null && LevelReset.instance.useCheckpoint)
        {
            transform.position = LevelReset.instance.checkpointPosition;
        }

        checkPoint = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (immortalCounter > 0)
        {
            immortalCounter -= Time.deltaTime;
            if (immortalCounter <=0)
            {
                sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, 1f);
            }
        }
    }
    public void DealDamage(int damageAmount)
    {
        if(immortalCounter<=0)
        {
            
            currentHealth -= damageAmount;
            Audio.instance.PlaySfx(1);
            healthbar.SetHealth(currentHealth);
            if (currentHealth <= 0)
            {
                Respawn();
            }
            else
            {
                immortalCounter = immortalTime;
                sr.color = new Color(sr.color.r,sr.color.g,sr.color.b,0.6f);

            }
        }

       
    }
    public void UpdatedCheckPoint(Vector2 pos)
    {
        checkPoint = pos;
    }
    public void Respawn()
    {
        currentHealth = maxHealth;
        healthbar.SetHealth(currentHealth);
        transform.position = checkPoint;
    }
}
