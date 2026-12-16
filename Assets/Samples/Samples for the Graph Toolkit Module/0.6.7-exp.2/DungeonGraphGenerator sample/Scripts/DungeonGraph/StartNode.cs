using System;
using Unity.GraphToolkit.Editor;
using UnityEngine;

namespace Unity.GraphToolkit.Samples.DungeonGraphGenerator
{
    [Serializable]
    public class StartNode : Node
    {
        public override void OnEnable()
        {
            base.OnEnable();
            
            Title = "Start";
            DefaultColor = Color.seaGreen;
        }

        protected override void OnDefinePorts(IPortDefinitionContext context)
        {
            base.OnDefinePorts(context);

            context.AddInputPort<GameObject>("Prefab").Build();

            context.AddOutputPort("Output")
                .WithConnectorUI(PortConnectorUI.Arrowhead)
                .AsVertical()
                .Build();
        }
    }
}
