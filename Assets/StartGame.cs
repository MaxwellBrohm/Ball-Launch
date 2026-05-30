using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartGame : MonoBehaviour
{
    // Start is called before the first frame update
    
    void Start()
    {
        
    }

    // Update is called once per frame
    public void StartTheGame()
    {
        int sceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(sceneIndex + 1);
    }
        public void RestartTheGame()
    {
        SceneManager.LoadScene("Start Screen");
    }
    public void RestartTheGame1()
    {
        SceneManager.LoadScene("Game");
    }
    public void Instructions()
    {
        SceneManager.LoadScene("Instructions");
    }
}
