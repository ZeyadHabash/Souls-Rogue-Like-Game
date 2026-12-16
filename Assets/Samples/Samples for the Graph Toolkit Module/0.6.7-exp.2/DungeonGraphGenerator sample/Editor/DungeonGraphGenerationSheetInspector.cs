using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace Unity.GraphToolkit.Samples.DungeonGraphGenerator.Editor
{
    [CustomEditor(typeof(DungeonGraphGenerationSheet))]
    public class DungeonGraphGenerationSheetInspector : UnityEditor.Editor
    {
        public override VisualElement CreateInspectorGUI()
        {
            var root = new VisualElement();
            InspectorElement.FillDefaultInspector(root, serializedObject, this);

            var sheet = (DungeonGraphGenerationSheet)target;
            var regenerateButton = new Button(() => DungeonGraphGenerator.Generate(sheet))
            {
                text = "Generate",
            };

            root.Add(regenerateButton);
            return root;
        }
    }
}
