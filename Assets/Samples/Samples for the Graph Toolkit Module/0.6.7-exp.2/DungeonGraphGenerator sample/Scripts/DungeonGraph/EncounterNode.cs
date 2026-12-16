using System;
using Unity.GraphToolkit.Editor;
using UnityEngine;

namespace Unity.GraphToolkit.Samples.DungeonGraphGenerator
{
    [Serializable]
    public class EncounterNode : ContextNode
    {
        public override void OnEnable()
        {
            base.OnEnable();
            
            Title = "Encounter";
            DefaultColor = Color.indianRed;
        }

        protected override void OnDefinePorts(IPortDefinitionContext context)
        {
            base.OnDefinePorts(context);

            context.AddInputPort("Input")
                .WithConnectorUI(PortConnectorUI.Arrowhead)
                .AsVertical()
                .Build();

            context.AddInputPort("Event").Build();

            context.AddOutputPort("Output")
                .WithConnectorUI(PortConnectorUI.Arrowhead)
                .AsVertical()
                .Build();
        }
    }

    [UseWithContext(typeof(EncounterNode))]
    [Serializable]
    public class EnemyBlockNode : BlockNode
    {
        public override void OnEnable()
        {
            base.OnEnable();

            Title = "Enemy";
            DefaultColor = Color.indianRed;
        }

        protected override void OnDefinePorts(IPortDefinitionContext context)
        {
            base.OnDefinePorts(context);

            context.AddInputPort<GameObject>("Prefab").Build();
        }
    }
}
