using UnityEngine;
using UnityEngine.SceneManagement;
public class LevelEnd : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        if ( collision.tag == "Player")
        {
          int currentScene =  SceneManager.GetActiveScene().buildIndex;
          SceneManager.LoadScene(currentScene + 1);
        }
    }
}
