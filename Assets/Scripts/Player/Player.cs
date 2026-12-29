using Codice.Client.BaseCommands.FastExport;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;
using UnityEngine.SceneManagement;
public class Player : MonoBehaviour
{

    [SerializeField]
    private float speed = 5.0f;
    [SerializeField]
    private float turnSpeed = 2.0f;
    [SerializeField]
    private float jumpForce = 5.0f;

    [SerializeField]
    private float forwardForce = 5.0f;

    private Rigidbody rb;
    private Vector3Int moveDir;

    private CharacterController characterController;
    private Vector2 move;

    [SerializeField]
    private float jmpGravity = 6.3f;
    [SerializeField]
    private float normalGravity = 0.3f;
    [SerializeField]
    private float fallingOffMapTreshold = -5.0f;

    [SerializeField]
    private float mass = 2.0f;

    private float vertVelocity = 0.0f;
    private float forwardVelocity = 0.0f;

    [SerializeField]
    private readonly float maxVelocity = 1.0f;

    [SerializeField]
    private AudioSource jumpSfx;
    [SerializeField]
    private AudioSource puffSfx;
    [SerializeField]
    private AudioSource chargingUpSfx;
    [SerializeField]
    private AudioSource gunShotSfx;

    [SerializeField]
    private GameObject[] respawnPoints;
    private int currRespawnIndex = 0;

    private Animator animator;

    [SerializeField]
    private float accel = 2.0f;
    [SerializeField]
    private float deaccel = 2.0f;

    [SerializeField]
    private float dashForceBuildUpSpeed = 5.0f;
    [SerializeField]
    private float maxDashForce = 10.0f;
    [SerializeField]
    private float dashAccel = 5.0f;
    [SerializeField]
    private float dashDeaccel = 2.0f;
    [SerializeField]
    private float dashTime = 0.5f;


    private float dashForce = 0.0f;
    private float dashVel = 0.0f;
    private bool dashDeaccelDelayCompleted = false;
    private bool isBuildupCoroutineRunning = false;
    private bool dash = false;


    private int jmp_count = 0;

    private bool dashing = false;

    [SerializeField]    
    private CinemachineInputAxisController inputAxisControllerCinemachine;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        characterController = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();

        if(PlayerPrefs.GetInt("Respawn") > 0)
        {
            animator.SetTrigger("Respawn");
        }

        transform.position = respawnPoints[currRespawnIndex].transform.position;

    }

    // Update is called once per frame
    void Update()
    {

        UpdateMovements();
        HandleCamRotation();
    }

    public void OnMove(InputValue value)
    {
        move = value.Get<Vector2>();
    }

    void UpdateMovements()
    {

        float rotation = 0.0f;

        Debug.Log(transform.rotation);

        if (Keyboard.current.dKey.isPressed)
        {
            transform.Rotate(Vector3.up * turnSpeed * Time.deltaTime);
        } else
        if (Keyboard.current.aKey.isPressed)
        {
            transform.Rotate(Vector3.up * -turnSpeed * Time.deltaTime);
        }
       
	if(jmp_count > 0) {
        vertVelocity -= mass * jmpGravity * Time.deltaTime;
	} else {
		if(!characterController.isGrounded) {
        		vertVelocity -= mass * normalGravity * Time.deltaTime;
		}
	}	


        if(transform.position.y < fallingOffMapTreshold)
        {
            Die();
        }


        if(characterController.isGrounded)
        {
            jmp_count = 0;
	    vertVelocity = 0;
        }

        if(Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            JetFlap();
            Debug.Log($"Space key was pressed {Keyboard.current.spaceKey.value}");
        }


        Vector3 movDir = (move.y * transform.forward);
        movDir.y = 0;



        characterController.Move(Vector3.up * vertVelocity * Time.deltaTime);
        
        if(move.y > 0)
        {
            //Apply acceleration    
            if(forwardVelocity < maxVelocity)
            {
            forwardVelocity += accel * Time.deltaTime;          
            }

            //Clamps
            if(forwardVelocity < 0)
            {
                forwardVelocity = 0;
            }

            if(forwardVelocity > maxVelocity)
            {
                forwardVelocity = maxVelocity;
            }

            //Debug.Log(forwardVelocity);

            characterController.Move(movDir * forwardVelocity * Time.deltaTime * speed);
        } else
        {
            if(forwardVelocity > 0)
            {
                forwardVelocity -= deaccel * Time.deltaTime;
                characterController.Move(transform.forward * forwardVelocity * Time.deltaTime * speed);
            }
        }
    


        //Handle dodge
        if(Keyboard.current.shiftKey.isPressed)
        {
            if(animator.GetBool("ChargeUp") == false)
            {
                chargingUpSfx.Play();
            }
            animator.SetBool("ChargeUp", true);
            Jitter();

            if(!isBuildupCoroutineRunning)
            {
                StartCoroutine(DashBuildup());  
            }

        } else
        {

            chargingUpSfx.Stop();
            if(animator.GetBool("ChargeUp") == true)
            {
                dash = true;
                StopCoroutine(DashBuildup());
                StartCoroutine(DashDeaccelDelay(0.5f));
                //transform.localRotation.x = ogRot;
                gunShotSfx.Play();
            }
            animator.SetBool("ChargeUp", false);


        }
        
        if(dash == true)
        {
            Dash();
        }
      
    }
    
    private void HandleCamRotation()
    {
        inputAxisControllerCinemachine.enabled = false; 
       if(Mouse.current.leftButton.isPressed)
        {
            inputAxisControllerCinemachine.enabled = true; 
        }
    } 
    
    private void Dash()
    {


        if(dashDeaccelDelayCompleted == false)
        {
            dashVel += dashAccel * dashForce;
            dashVel = Mathf.Clamp(dashVel, 0, maxDashForce);
            //Debug.Log(dashVel);

            characterController.Move(transform.forward * dashVel * Time.deltaTime);

	    dashing = true;
        } else
        {
            //Debug.Log("Deaccelerating now");
            dashVel -= mass * dashDeaccel;
            dashVel = Mathf.Clamp(dashVel, 0, maxDashForce);

            characterController.Move(transform.forward * dashVel * Time.deltaTime);

            if(dashVel <= 0)
            {
                dash = false;
                dashDeaccelDelayCompleted = false;
                dashForce = 0;
		dashing = false;
            }
        }
         
    }

    IEnumerator DashDeaccelDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        dashDeaccelDelayCompleted = true;    
    }

    IEnumerator DashBuildup()
    {
        isBuildupCoroutineRunning = true;
        yield return new WaitForSeconds(0.5f);
        //Debug.Log(dashForce);
        dashForce += dashForceBuildUpSpeed;
        dashForce = Mathf.Clamp(dashForce, 0, maxDashForce);
        isBuildupCoroutineRunning = false;
    }

    private void Jitter()
    {

        float rot_z = Mathf.Sin(Time.time * 50) * 5f;

        Vector3 currentRotation = transform.localEulerAngles;

        transform.localRotation = Quaternion.Euler(currentRotation.x, currentRotation.y, currentRotation
            .z + rot_z);

    }

    void JetFlap()
    {
        
        if(jmp_count < 2)
        {
        animator.SetTrigger("Jump");
        vertVelocity = jumpForce;
        jumpSfx.Play();
        puffSfx.Play();
        }


        jmp_count++;
    }
    

    public bool IsDashing() {
	    return dashing;
    }

    public void LateUpdate()
    {
        
    }

    public void Die() {
        //4. Player spawns again with blinking animation at checkpoint with sound
        //animator.SetTrigger("Respawn");
        PlayerPrefs.SetInt("Respawn", 1);
        SceneManager.LoadScene("Game");
    }



}
