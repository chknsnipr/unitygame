using UnityEngine;
using UnityEngine.SceneManagement;

public class gamemanager : MonoBehaviour
{  
     void Start()
    {
        Cursor.lockState = CursorLockMode.None; 
        Cursor.visible = true; 
    } public void PlayGame()
    {

        SceneManager.LoadScene("stage2");
        PlayerController.playerhealth = 100;
        PlayerController.gundamage = 15;
    }

    public void QuitGame()
    {
        Debug.Log("Game Quit!"); 
        Application.Quit(); 
    }
}
