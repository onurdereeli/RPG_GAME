using UnityEngine;

public class BossCombat : MonoBehaviour
{
    public Transform AttackPoint;
    public float attackRadius = 1f;
    public LayerMask playerLayer;
    public int playerDamageAmount = 4;
    
    
    void Update()
    {
        Collider2D[] hitPlayer =Physics2D.OverlapCircleAll(AttackPoint.position, attackRadius,playerLayer);

        foreach(Collider2D player in hitPlayer)
        {
            Playerhealth playerhealth =player.GetComponent<Playerhealth>();

            if(playerhealth != null)
            {
                playerhealth.DealDamage(playerDamageAmount);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(AttackPoint.position, attackRadius);
    }
}
