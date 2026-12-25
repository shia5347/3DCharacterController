using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using System.Linq;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "WanderBackToPoint", story: "Agent wander back after wandering out too far", category: "Action", id: "589978d7b3aa8fc39955909860e08b98")]
public partial class WanderBackToPointAction : Action
{


    	private BehaviorGraphAgent behaviorGraphAgent;
	
	[SerializeReference]
	private Transform npcPoint;
	

    protected override Status OnStart()
    {

    	behaviorGraphAgent = GameObject.GetComponent<BehaviorGraphAgent>(); 

	if(behaviorGraphAgent != null) {
	behaviorGraphAgent.BlackboardReference.GetVariableValue<Transform>("NPCPoint", out npcPoint);
	}


	SeekBehavior seek = GameObject.GetComponents<SeekBehavior>().FirstOrDefault(c => c.GetType() == typeof(SeekBehavior));
	SeekBehavior wanderSeek = GameObject.GetComponents<SeekBehavior>().FirstOrDefault(c => c.GetType() == typeof(WanderSeekBehavior));

	seek.target = npcPoint.position;

	seek.enabled = true;
	wanderSeek.enabled = false;


        return Status.Running;
    }

    protected override Status OnUpdate()
    {

	Debug.Log("WANDER BACK");
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

