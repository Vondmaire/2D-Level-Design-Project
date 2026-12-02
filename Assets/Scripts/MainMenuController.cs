using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public void playGame(){
        SceneManager.LoadScene("LevelSelect");
    }
    public void quitGame(){
        Application.Quit();
    }
}
