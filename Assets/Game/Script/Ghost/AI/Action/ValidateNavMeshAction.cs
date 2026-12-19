using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Validate NavMesh", story: "Validate NavMesh from [AI]", category: "Action", id: "a437ca8a87b3bb1d409229aad2265161")]
public partial class ValidateNavMeshAction : Action
{
    [SerializeReference] public BlackboardVariable<GhostAIController> AI;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (AI.Value == null) return Status.Failure;
        if (AI.Value.NavMeshAgent == null) return Status.Failure;
        if (!AI.Value.NavMeshAgent.isActiveAndEnabled) return Status.Failure;
        if (!AI.Value.NavMeshAgent.isOnNavMesh) return Status.Failure;

        return Status.Success;
    }
}