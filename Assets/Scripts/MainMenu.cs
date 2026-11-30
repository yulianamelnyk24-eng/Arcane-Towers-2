
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("game2");
    }

    public void Settings()
    {
        Debug.Log("Налаштування відкрито!");
    }

    public void ExitGame()
    {
        Debug.Log("Вихід з гри!");

        Application.Quit();
    }
}
