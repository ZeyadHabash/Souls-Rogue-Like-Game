using System;
using System.Collections.Generic;
using Unity.GraphToolkit.Editor;
using UnityEngine;

namespace Unity.GraphToolkit.Samples.DungeonGraphGenerator
{
    [Serializable]
    public abstract class EventNode : Node
    {
        protected override void OnDefinePorts(IPortDefinitionContext context)
        {
            base.OnDefinePorts(context);

            context.AddOutputPort("Encounter").Build();
        }
    }

    [Serializable]
    public class RewardNode : EventNode
    {
        public override void OnEnable()
        {
            base.OnEnable();
            
            Title = "Reward";
            DefaultColor = Color.softYellow;
        }

        protected override void OnDefinePorts(IPortDefinitionContext context)
        {
            base.OnDefinePorts(context);

            context.AddInputPort<GameObject>("Prefab").Build();
        }
    }

    [Serializable]
    public class MerchantNode : EventNode
    {
        public override void OnEnable()
        {
            base.OnEnable();
            
            Title = "Merchant";
            DefaultColor = Color.skyBlue;
        }

        protected override void OnDefinePorts(IPortDefinitionContext context)
        {
            base.OnDefinePorts(context);

            context.AddInputPort<List<GameObject>>("Wares").Build();
        }
    }
}
