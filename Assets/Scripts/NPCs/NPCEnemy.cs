using UnityEngine;
using System.Collections;

public class NPCEnemy : MonoBehaviour
{

	public ParticleSystem exp;
	public AudioSource explosion_sfx;

	private float nozel_angle = 0.0f;

	[SerializeField]
	private float nozel_radius = 2.0f;
	[SerializeField]
	private GameObject nozel;
	[SerializeField]
	private float nozel_rotation_speed = 2.0f;

	private Vector3 normDirVectorNozel;

	[SerializeField]
	private float shootingDelay = 2.0f;

	[SerializeField]
	private float bulletSpeed = 2.0f;

	private void Update() {
		if(nozel != null) {
			UpdateNozelVector();
		} else {
			Debug.Log("Nozel is not assigned!");
		}
	}


	private void Start() {
		StartCoroutine(ShootingTimed());
	}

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

	IEnumerator ShootingTimed() {
		yield return new WaitForSeconds(shootingDelay);
		Shoot();
		StartCoroutine(ShootingTimed());
		Debug.Log("NPC1 SHOOT");
	}

	private void Shoot() {
		var bullet = Resources.Load("Bullets/NPC1Bullet");		
		GameObject instance = Instantiate(Resources.Load("Bullets/NPC1Bullet",typeof(GameObject))) as GameObject;

		instance.transform.position = nozel.transform.position;	
		instance.GetComponent<Bullet>().ShootDir = normDirVectorNozel;
		instance.GetComponent<Bullet>().speed = bulletSpeed;
		instance.GetComponent<Bullet>().BeginMovement();
	}

	void UpdateNozelVector() {
		
		nozel_angle += nozel_rotation_speed * Time.deltaTime;
		nozel_angle = nozel_angle%360;

		float x  = Mathf.Cos(nozel_angle);
		float y  = Mathf.Sin(nozel_angle);

		nozel.transform.position = new Vector3(transform.position.x+x*nozel_radius,nozel.transform.position.y,transform.position.z+y*nozel_radius);
		
		normDirVectorNozel = new Vector3(x,0,y);
		nozel.transform.rotation = Quaternion.LookRotation(normDirVectorNozel,nozel.transform.up);

	}
}
