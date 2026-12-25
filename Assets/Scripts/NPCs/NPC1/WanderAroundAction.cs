using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using System.Linq;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "WanderAroundAction", story: "Agent just wanders around", category: "Action", id: "1806eabe11a2c95e5f433bbed4d47057")]
public partial class WanderAroundAction : Action
{



    protected override Status OnStart()
    {
	SeekBehavior seek = GameObject.GetComponents<SeekBehavior>().FirstOrDefault(c => c.GetType() == typeof(SeekBehavior));
	SeekBehavior wanderSeek = GameObject.GetComponents<SeekBehavior>().FirstOrDefault(c => c.GetType() == typeof(WanderSeekBehavior));
	seek.enabled = false;
	wanderSeek.enabled = true;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
		
        return Status.Success;
    }

}

