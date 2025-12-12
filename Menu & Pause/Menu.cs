using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{

	public GameObject SettingsPanel;
	public GameObject InstructionsPanel;


	private void Start()
	{
		SettingsPanel.SetActive(false);
	}

	public void Play()
	{
		SceneManager.LoadScene("Level1");
	}


	public void OpenSettings()
	{
		SettingsPanel.SetActive(true);
	}

	public void CloseSettings()
	{
		SettingsPanel.SetActive(false);
	}


	public void OpenInstructions()
	{
		InstructionsPanel.SetActive(true);
	}

	public void CloseInstructions()
	{
		InstructionsPanel.SetActive(false);
	}

}
