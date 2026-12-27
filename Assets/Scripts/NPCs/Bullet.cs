using UnityEngine;
using System.Collections;

public class Bullet : MonoBehaviour
{

	public Vector3 ShootDir;
	private bool movement = false;
	
	public float speed = 1.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       StartCoroutine(DestroyTimer()); 
    }

    // Update is called once per frame
    void Update()
    {
	    if(movement == true) {
    		transform.position += ShootDir * speed * Time.deltaTime;
	    }

    }

    public void BeginMovement() {
	movement = true;	
    }

    IEnumerator DestroyTimer() {
	yield return new WaitForSeconds(12);
	Destroy(this);
    }


}
