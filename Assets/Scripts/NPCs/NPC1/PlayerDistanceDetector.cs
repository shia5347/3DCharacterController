using UnityEngine;
using Unity.Behavior;

public class PlayerNearDetector : MonoBehaviour
{
	[SerializeField]
	private Player player;

	[SerializeField]
	float detectionRadiusForPlayer = 2.0f;

	[SerializeField]
	float detectionRadiusForPoint = 7.0f;

	public Transform NpcPointFarTresholdToBeAssigned;

	private BehaviorGraphAgent behaviorGraphAgent;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    	behaviorGraphAgent = GetComponent<BehaviorGraphAgent>(); 
    }

    // Update is called once per frame
    void Update()
    {
	    if(behaviorGraphAgent == null || behaviorGraphAgent.enabled == false) {
		    Debug.Log("Behavior graph is not enabled or not added");
	    } else {

	    if(IsPlayerNearby()) {
		behaviorGraphAgent.BlackboardReference.SetVariableValue<bool>("PlayerNearby",true);
		behaviorGraphAgent.BlackboardReference.SetVariableValue<SEEK_TYPE>("SEEK_TYPE",SEEK_TYPE.SEEK_TO_PLAYER);
	    } else if(IsNpcTooFarFromPoint()){
		behaviorGraphAgent.BlackboardReference.SetVariableValue<bool>("PlayerNearby",false);
		behaviorGraphAgent.BlackboardReference.SetVariableValue<SEEK_TYPE>("SEEK_TYPE",SEEK_TYPE.WANDER_BACK);
		behaviorGraphAgent.BlackboardReference.SetVariableValue<Transform>("NPCPoint",NpcPointFarTresholdToBeAssigned);
	    } else {
		behaviorGraphAgent.BlackboardReference.SetVariableValue<bool>("PlayerNearby",false);
		behaviorGraphAgent.BlackboardReference.SetVariableValue<SEEK_TYPE>("SEEK_TYPE",SEEK_TYPE.WANDER_AROUND);
	    }


	    }



    }



    public bool IsPlayerNearby() {
	return Vector3.Distance(transform.position,player.transform.position) <= detectionRadiusForPlayer;
    }

    public bool IsNpcTooFarFromPoint() {
	return Vector3.Distance(transform.position,NpcPointFarTresholdToBeAssigned.position) >= detectionRadiusForPoint;
    }

}
