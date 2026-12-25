using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
	
	public void LoadGame() {
		SceneManager.LoadScene("Game");
	}

	public void Settings() {
		SceneManager.LoadScene("Settings");
	}

}
