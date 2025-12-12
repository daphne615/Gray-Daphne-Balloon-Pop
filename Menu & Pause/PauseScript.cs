using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseScript : MonoBehaviour
{

    public GameObject PausePanel;

    void Start()
    {
        Time.timeScale = 1;
    }

    public void Pause()
	{
        Time.timeScale = 0;
        PausePanel.SetActive(true);
    }

    public void Resume()
	{
        Time.timeScale = 1;
        PausePanel.SetActive(false);
    }

    public void Home()
	{
        Time.timeScale = 1;
        SceneManager.LoadScene("Menu");
	}
}
