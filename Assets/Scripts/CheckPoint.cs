using UnityEngine;

public class CheckPoint : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Playerhealth.instance.UpdatedCheckPoint(transform.position);

            if (LevelReset.instance != null)
            {
                LevelReset.instance.checkpointPosition = transform.position;
                LevelReset.instance.useCheckpoint = true;
            }
        }
    }
}