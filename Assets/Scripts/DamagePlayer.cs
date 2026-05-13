using UnityEngine;

public class DamagePlayer : MonoBehaviour
{
    public int damageplayerAmount =1;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Player")
        {
            
            Playerhealth.instance.DealDamage(damageplayerAmount);
        }
    }
}
