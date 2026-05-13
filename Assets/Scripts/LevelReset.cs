using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelReset : MonoBehaviour
{ 
    public static LevelReset instance;

    public Vector2 checkpointPosition;
    public bool useCheckpoint;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // Sahne geçse bile bu obje kalýr
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}