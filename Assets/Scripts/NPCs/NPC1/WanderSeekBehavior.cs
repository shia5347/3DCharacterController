using UnityEngine;

public class WanderSeekBehavior : SeekBehavior
{

    public float wanderDistance = 2.0f;
    public float wanderRadius = 1.0f;
    public float wanderJitter = 20.0f;
    private Vector3 wanderTarget;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        float theta = (float)Random.value * Mathf.PI * 2;
        wanderTarget = new Vector3(wanderRadius * Mathf.Cos(theta), 0.0f, wanderRadius * Mathf.Sin(theta));
    }

    // Update is called once per frame
    void Update()
    {
    }

    public override Vector3 CalculateForce()
    {
        float wanderJitterSlice = wanderJitter * Time.deltaTime;
        wanderTarget = wanderTarget + new Vector3(Random.Range(-1.0f, 1.0f) * wanderJitterSlice, 0.0f, Random.Range(-1.0f, 1.0f) * wanderJitterSlice);

        wanderTarget.Normalize();
        wanderTarget *= wanderRadius;

        target = wanderTarget + new Vector3(0, 0, wanderDistance);
        target = steeringAgent.transform.rotation * target + steeringAgent.transform.position;

        return base.CalculateForce();
    }

    public Vector3 GetRandomPointWithinWanderRegion()
    {
        Vector2 randOffset = Random.insideUnitCircle * wanderRadius;
	Debug.Log(randOffset);
        return new Vector3(randOffset.x,0,randOffset.y);
    }

}
