using UnityEngine;

public class NPCEnemy : MonoBehaviour
{

	public ParticleSystem exp;
	public AudioSource explosion_sfx;

	private void Explode() {
		exp.Play();
		explosion_sfx.Play();
		Destroy(gameObject,exp.main.duration);
	}

	void OnTriggerEnter(Collider col) {
		if(col.gameObject.CompareTag("Player")) {
			if(col.gameObject.GetComponent<Player>().IsDashing() == true) {
				Debug.Log("Enemy exploded!");
				Explode();
			} else {
				col.gameObject.GetComponent<Player>().Die();
			}

		}
	}
}
