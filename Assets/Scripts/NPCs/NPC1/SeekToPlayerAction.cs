using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using System.Linq;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SeekToPlayer", story: "Agent seeks to player after entering vicinity", category: "Action", id: "bf7a3b95b6fb2b892dfb056eb72d61e7")]
public partial class SeekToPlayerAction : Action
{

    	private BehaviorGraphAgent behaviorGraphAgent;

    protected override Status OnStart()
    {
    	behaviorGraphAgent = GameObject.GetComponent<BehaviorGraphAgent>(); 
	
	SeekBehavior seek = GameObject.GetComponents<SeekBehavior>().FirstOrDefault(c => c.GetType() == typeof(SeekBehavior));
	SeekBehavior wanderSeek = GameObject.GetComponents<SeekBehavior>().FirstOrDefault(c => c.GetType() == typeof(WanderSeekBehavior));

	seek.target = GameObject.FindGameObjectWithTag("Player").transform.position;

	seek.enabled = true;
	wanderSeek.enabled = false;

	

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

