using UnityEngine;
using UnityEngine.SceneManagement;

public class GameUi : MonoBehaviour
{
    public void StartGame()
    {
        GameManager.Instance.StartGame();
    }

  
    public void QuitGame()
    {
        Application.Quit();
    }
    public void ContinueGame()
    {
        GameManager.Instance.ResumeGame();
    }
    public void MainMenu()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
