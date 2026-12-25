using UnityEngine;

public class SeekBehavior : SteeringBehaviorBase
{

    protected Vector3 desiredVel;

    public override Vector3 CalculateForce()
    {
        desiredVel = (target - transform.position).normalized;
        desiredVel = desiredVel * steeringAgent.maxSpeed;
        return (desiredVel - steeringAgent.velocity);
    }
}
