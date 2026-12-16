using System;
using Unity.GraphToolkit.Editor;
using UnityEngine;

namespace Unity.GraphToolkit.Samples.DungeonGraphGenerator
{
    [Serializable]
    public class EndNode : Node
    {
        public override void OnEnable()
        {
            base.OnEnable();
            
            Title = "End";
            DefaultColor = Color.seaGreen;
        }

        protected override void OnDefinePorts(IPortDefinitionContext context)
        {
            base.OnDefinePorts(context);

            context.AddInputPort("Input")
                .WithConnectorUI(PortConnectorUI.Arrowhead)
                .AsVertical()
                .Build();

            context.AddInputPort<GameObject>("Prefab").Build();
        }
    }
}
