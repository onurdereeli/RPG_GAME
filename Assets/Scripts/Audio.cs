using UnityEngine;

public class Audio : MonoBehaviour
{
    public AudioSource[] soundEffect;
    public static Audio instance;
    private void Awake()
    {

        instance = this;
    }

    public void PlaySfx(int soundToPlay )
    {
        soundEffect[soundToPlay].Play();
    }
}
