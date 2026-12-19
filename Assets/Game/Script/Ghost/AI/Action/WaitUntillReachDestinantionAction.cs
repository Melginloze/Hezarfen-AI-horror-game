using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Wait Untill Reach Destinantion", story: "[AI] wait untill reach destination", category: "Action", id: "66bfa3b9c6920f05932b54d1c2594dbb")]
public partial class WaitUntillReachDestinantionAction : Action
{
    [SerializeReference] public BlackboardVariable<GhostAIController> AI;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (AI.Value == null) return Status.Failure;

        NavMeshAgent agent = AI.Value.NavMeshAgent;
        if (agent == null) return Status.Failure;

        if (agent.pathPending) return Status.Running;

        if (agent.remainingDistance > agent.stoppingDistance + 0.5f)
        {
            return Status.Running;
        }

        return Status.Success;
    }
}