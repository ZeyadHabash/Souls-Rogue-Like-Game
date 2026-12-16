using System;
using UnityEngine;

namespace Unity.GraphToolkit.Samples.DungeonGraphGenerator
{
    [CreateAssetMenu(fileName = "DGSheet", menuName = "Scriptable Objects/Dungeon Graph Generation Sheet")]
    public class DungeonGraphGenerationSheet : ScriptableObject
    {
        public GameObject startRoom;
        public GameObject endRoom;

        public GameObject[] enemyTypes; // Each enemy will have a random type from this array
        public GameObject[] rewardTypes; // Each rewards will have a random type from this array 
        public GameObject[] merchantWares; // Each merchant will offer a random selection of these wares

        public int depth; // The number of dungeon levels in between the start and the end. Min value of 1 
        public int maxRoomsPerDepth; // Min value of 1
        public int maxEnemiesPerEncounter; // Min value of 1

        public float merchantChanceRate; // Min value of 0.0f and max value of 1.0f inclusively

        public string dungeonGraphName; // The name of the generated asset file
    }
}
