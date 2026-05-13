using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public string menusceneName;
    public GameObject pauseScreen;
    public bool isPauesed;


    public static PauseMenu instance;

    private void Awake()
    {
        instance= this;
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            PauseUnpause();
        }
    }

    public void MainMenu()
    {
        SceneManager.LoadScene(menusceneName);
        Time.timeScale = 1f;
    }
    public void PauseUnpause()
    {
        if(isPauesed)
        {
            isPauesed = false;
            pauseScreen.SetActive(false);
            Time.timeScale = 1f;
            
        }
        else
        {
            isPauesed = true;
            pauseScreen.SetActive(true);
            Time.timeScale = 0f;
        }
    }
}
