using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class SteeringAgent : MonoBehaviour
{
    public float mass = 1.0f;
    public float maxSpeed = 1.0f;
    public float maxForce = 10.0f;

    public Vector3 velocity = Vector3.zero;

    private List<SteeringBehaviorBase> steeringBehaviors = new List<SteeringBehaviorBase>();

    public float angularDampeningTime = 5.0f;
    public float deadZone = 10.0f;

    public bool reachedGoal = false;

    public bool disable_y_vel = true;
    public bool useGravity = true;

    private Animator animator;
    private CharacterController characterController;

    public Vector3 originalAgentPosition;    

    private void Start()
    {
        animator = GetComponent<Animator>();
        characterController = GetComponent<CharacterController>();

        steeringBehaviors.AddRange(GetComponentsInChildren<SteeringBehaviorBase>());
        foreach(SteeringBehaviorBase behavior in steeringBehaviors)
        {
            behavior.steeringAgent = this;
        }

        //Ex. At the start of wander
        originalAgentPosition = transform.position;
    }

    private Vector3 CalculateSteeringForce()
    {
        Vector3 totalForce = Vector3.zero;
        foreach(SteeringBehaviorBase steeringBehaviorBase in steeringBehaviors)
        {
            if(steeringBehaviorBase.enabled)
            {
                totalForce = totalForce + (steeringBehaviorBase.CalculateForce() * steeringBehaviorBase.weight);
                totalForce = Vector3.ClampMagnitude(totalForce, maxForce);
            }

        }
            return totalForce;
    }


    private void Update()
    {
        Vector3 steeringForce = CalculateSteeringForce(); 
	//Debug.Log(steeringForce);
        if(disable_y_vel)
        {
            steeringForce.y = 0;
        }        

        if(reachedGoal == true)
        {
            velocity = Vector3.zero;
        } else
        {
            Vector3 accel = steeringForce / mass;
            velocity = velocity + (accel * Time.deltaTime);
            velocity = Vector3.ClampMagnitude(velocity, maxSpeed);
            
            if(characterController != null)
            {
                characterController.Move(velocity * Time.deltaTime);
            } else
            {
                Debug.Log("Character controller not found! Is it attached?");
            }
            
            //Rotate agent
            if(velocity.magnitude > 0.0f)
            {
                Vector3 vector3 = new Vector3(velocity.x, 0, velocity.z);
                float angle = Vector3.Angle(transform.forward, vector3);

                if(Mathf.Abs(angle) <= deadZone)
                {
                    transform.LookAt(transform.position + vector3);
                } else
                {
                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(vector3), Time.deltaTime * angularDampeningTime);
                }
            }

        }

    }

    public bool AgentTooFarFromOrigin(float d)
    {
        float distanceFromOrigin = (transform.position - originalAgentPosition).magnitude;
        if(distanceFromOrigin > d)
        {
            return true;
        } else
        {
            return false;
        }

    }

}
