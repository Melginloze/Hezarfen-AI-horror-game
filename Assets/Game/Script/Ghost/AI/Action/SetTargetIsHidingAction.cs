using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SetTargetIsHiding", story: "Set [TargetIsHiding] from [AI]", category: "Action", id: "644a833b22719a39b815a64ef9560c41")]
public partial class SetTargetIsHidingAction : Action
{
    [SerializeReference] public BlackboardVariable<bool> TargetIsHiding;
    [SerializeReference] public BlackboardVariable<GhostAIController> AI;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (AI.Value == null || AI.Value.Target == null)
        {
            return Status.Failure;
        }

        TargetIsHiding.Value = AI.Value.Target.IsHiding;
        return Status.Success;
    }
}