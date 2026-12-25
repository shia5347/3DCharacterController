using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;


public class LoadingManager : MonoBehaviour

{

	float loading_val = 0.0f;
	public TMP_Text loadingText;

	public void Start() {
		StartCoroutine(LoadEverySecond());
	}	

	public void Update() {
		loadingText.text = loading_val.ToString() + "%";	
		if(loading_val > 100) {
			SceneManager.LoadScene("MainMenu");
		}
	}	

	IEnumerator LoadEverySecond() {
		yield return new WaitForSeconds(1);
		loading_val += 20.0f;
		StartCoroutine(LoadEverySecond());
	}
}
