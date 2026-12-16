using System;
using UnityEditor;
using Unity.GraphToolkit.Editor;
using UnityEngine.Pool;

namespace Unity.GraphToolkit.Samples.DungeonGraphGenerator
{
    [Graph(AssetExtension)]
    [Serializable]
    class DungeonGraph : Graph
    {
        public const string AssetExtension = "dg";

        [MenuItem("Assets/Create/Graph Toolkit Samples/Dungeon Graph", false)]
        static void CreateAssetFile()
        {
            GraphDatabase.PromptInProjectBrowserToCreateNewAsset<DungeonGraph>();
        }

        /// <summary>
        /// Helper method to remove all the nodes and variables within a Dungeon Graph.
        /// </summary>
        /// <remarks>
        /// Since clearing a graph requires temporarily storing all its nodes and variables, a ListPool is used as a buffer
        /// in order to avoid having to reallocate memory every time a graph is cleared.
        /// </remarks>
        /// <seealso cref="ListPool{T}"/>
        public void ClearGraph()
        {
            var nodeBuffer = ListPool<INode>.Get();
            nodeBuffer.Clear();

            var variableBuffer = ListPool<IVariable>.Get();
            variableBuffer.Clear();

            foreach (var node in GetNodes())
                nodeBuffer.Add(node);

            foreach (var variable in GetVariables())
                variableBuffer.Add(variable);

            foreach (var node in nodeBuffer)
                RemoveNode(node);

            foreach (var variable in variableBuffer)
                RemoveVariable(variable);

            ListPool<INode>.Release(nodeBuffer);
            ListPool<IVariable>.Release(variableBuffer);
        }
    }
}
