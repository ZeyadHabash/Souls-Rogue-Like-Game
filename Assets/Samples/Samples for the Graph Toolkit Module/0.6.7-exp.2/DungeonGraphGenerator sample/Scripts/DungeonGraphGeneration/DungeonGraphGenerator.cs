using System;
using Unity.GraphToolkit.Editor;
using UnityEngine;
using System.Collections.Generic;
using UnityEditor;
using Random = UnityEngine.Random;

namespace Unity.GraphToolkit.Samples.DungeonGraphGenerator
{
    public static class DungeonGraphGenerator
    {
        enum EventType
        {
            None,
            Reward,
            Merchant
        }

        class Room
        {
            public List<int> outputPaths;
            public EventType eventType;
            public Node node;
            public int nodeHeight;
        }

        ///////// Constants used for calculating the layout of the graph /////////
        
        const int k_HorizontalNodeOffset = 750; // Space between encounter nodes (on the x-axis)
        const int k_HorizontalNodeSpacer = 30; // Additional spacing used for cases like in between enemy variable nodes and their encounter node
        const int k_EventNodeWidth = 200; // Estimated width of an event (ie reward, merchant) node
        const int k_VariableNodeWidth = 130; // Arbitrary allocated width for a variable node
        const int k_MerchantWaresNodeWidth = 270; // Estimated width of a merchant wares constant list node

        const int k_VerticalNodeOffset = 70; // Space between nodes (on the y-axis)
        const int k_VerticalRewardVariableNodeOffset = 50; // Additional vertical offset applied on a reward node's variable node
        const int k_VerticalEventNodeOffset = 70; // Additional vertical offset applied on event (ie reward, merchant) nodes
        const int k_EnemyVariableNodeOffset = 70; // Additional vertical offset applied on enemy variable nodes
        const int k_NodeHeight = 150; // Estimated height of start and end nodes
        const int k_EncounterNodeBaseHeight = 350; // Estimated base height of an encounter node
        const int k_EnemyBlockNodeHeight = 50; // Estimated height of an enemy block node
        const int k_EventNodeHeight = 70; // Estimated height of an event (ie reward, merchant) node
        
        ////////////////////////////////////////////////////////////////////////////
        
        static DungeonGraph s_DungeonGraph;
        static DungeonGraphGenerationSheet s_Sheet;
        
        /// <summary>
        /// Procedurally determines the layout of a dungeon graph and creates a corresponding Graph Toolkit graph asset
        /// using the Graph Toolkit graph creation API.
        /// </summary>
        /// <param name="sheet">A scriptable object that details constraints that the generated graph must fulfill.</param>
        public static void Generate(DungeonGraphGenerationSheet sheet)
        {
            s_Sheet = sheet;

            try
            {
                var map = GenerateRoomLayout();

                GenerateDungeonGraph(map);
            }
            finally
            {
                s_Sheet = null;
                s_DungeonGraph = null;
            }
        }

        /// <summary>
        /// Procedurally creates a room layout for a dungeon graph based on a given set of constraints.
        /// </summary>
        /// <returns>A dungeon graph room layout.</returns>
        /// <remarks>
        /// The generated layout always has a root room that connects to a random number of rooms. The rooms at each depth connect to at least
        /// one room in the next depth of rooms. The last depth always contains a singular room that is connected to all rooms in the
        /// previous depth. It is assumed that the root room corresponds to a Start Node and that the last room corresponds to an End Node.
        /// All the other rooms are assumed to correspond to Encounter Nodes. Note that this step only determines the layout of the dungeon
        /// and the event types of the encounters.
        /// </remarks>
        static List<List<Room>> GenerateRoomLayout()
        {
            if (!ValidateDungeonGraphGenerationSheet())
                return null;

            var roomLayout = new List<List<Room>>();

            // Create the start room
            var startRoom = new Room
            {
                outputPaths = new List<int>(),
                eventType = EventType.None,
            };

            roomLayout.Add(new List<Room> { startRoom });

            // Create the rooms in the first depth. The start room must connect to all of these rooms.
            var roomCountInNextDepth = Random.Range(1, s_Sheet.maxRoomsPerDepth + 1);
            var roomsInNextDepth = new List<Room>();
            for (var i = 0; i < roomCountInNextDepth; i++)
            {
                var room = new Room
                {
                    outputPaths = new List<int>(),
                    eventType = PickEventType(),
                };

                startRoom.outputPaths.Add(i);
                roomsInNextDepth.Add(room);
            }

            roomLayout.Add(roomsInNextDepth);

            // Create the rooms of the following depths except the last depth
            var depth = s_Sheet.depth;
            for (var d = 1; d < depth; d++)
            {
                // Create a random number of rooms within the specified constraints
                roomCountInNextDepth = Random.Range(1, s_Sheet.maxRoomsPerDepth + 1);
                roomsInNextDepth = new List<Room>();
                
                for (var i = 0; i < roomCountInNextDepth; i++)
                {
                    var room = new Room
                    {
                        outputPaths = new List<int>(),
                        eventType = PickEventType(),
                    };

                    roomsInNextDepth.Add(room);
                }

                roomLayout.Add(roomsInNextDepth);

                // Ensure that every room will be connected to at least one room in its previous depth and at least one room in its next depth
                // such that all rooms eventually lead to the end room. This is done in two steps.
                
                // (1) For each room in depth d - 1, connect the room to a random one in depth d.
                var remainingOutputsToAssign = new List<bool>();
                for (var i = 0; i < roomCountInNextDepth; i++)
                {
                    remainingOutputsToAssign.Add(false);
                }
                
                var roomCountInPreviousDepth = roomLayout[d].Count;
                for (var i = 0; i < roomCountInPreviousDepth; i++)
                {
                    var destination = Random.Range(0, roomCountInNextDepth);
                    roomLayout[d][i].outputPaths.Add(destination);

                    remainingOutputsToAssign[destination] = true;
                }

                // (2) For any room in depth d that has not been linked to a room from depth d - 1, connect it to a random room in depth d - 1.
                for (var i = 0; i < roomCountInNextDepth; i++)
                {
                    if (remainingOutputsToAssign[i])
                        continue;

                    var origin = Random.Range(0, roomCountInPreviousDepth);
                    roomLayout[d][origin].outputPaths.Add(i);
                }
            }

            // Create the end room. The end room must be connected to all the rooms in the previous depth.
            var endRoom = new Room
            {
                outputPaths = null,
                eventType = EventType.None,
            };

            var lastDepth = roomLayout.Count - 1;
            var roomCountInLastDepth = roomLayout[lastDepth].Count;
            for (var i = 0; i < roomCountInLastDepth; i++)
            {
                roomLayout[lastDepth][i].outputPaths.Add(0);
            }

            roomLayout.Add(new List<Room> { endRoom });

            return roomLayout;
        }

        /// <summary>
        /// Choose an event type between Reward and Merchant. The Merchant type has a chance rate specified in the generation sheet.
        /// </summary>
        /// <returns></returns>
        static EventType PickEventType()
        {
            var random = Random.Range(0f, 1f);

            return random <= s_Sheet.merchantChanceRate ? EventType.Merchant : EventType.Reward;
        }

        /// <summary>
        /// Creates a Graph Toolkit dungeon graph asset based on a given room layout.
        /// </summary>
        /// <param name="roomLayout">Describes the room structure of the dungeon graph.</param>
        /// <remarks>
        /// This method also randomly determines the number and type of enemies in an encounter, the type of rewards,
        /// and the number and type of wares stocked by merchants.
        /// </remarks>
        static void GenerateDungeonGraph(List<List<Room>> roomLayout)
        {
            if (roomLayout == null || roomLayout.Count == 0)
            {
                Debug.LogWarning("The room layout is null or empty. No dungeon graph will be generated.", s_Sheet);
                return;
            }

            // Either reuse an existing graph asset at the provided path or create a new asset.
            var path = $"Assets/Generated/{s_Sheet.dungeonGraphName}.dg";
            s_DungeonGraph = GraphDatabase.LoadGraph<DungeonGraph>(path) ?? GraphDatabase.CreateGraph<DungeonGraph>(path);

            s_DungeonGraph.UndoBeginRecordGraph($"Generate {path}");

            s_DungeonGraph.ClearGraph();
            
            // Create the start node first since it's the only node that does not have an input port
            var startNode = new StartNode
            {
                Position = Vector2.zero
            };
            roomLayout[0][0].node = startNode;
            s_DungeonGraph.AddNode(startNode);
            startNode.GetInputPortByName("Prefab").TrySetValue(s_Sheet.startRoom);

            // Create the encounter nodes and their associated events in the following depths
            
            // In cases like enemy types, prefabs are not used directly in the graph asset, but instead through blackboard variables.
            // This dictionary keeps track of which blackboard variable a gameObject (prefab) maps to so that it can be reused.
            var gameObjectVariables = new Dictionary<GameObject, IVariable>();
            
            var depthCount = roomLayout.Count;
            
            // In order to determine the positions of the nodes to be created, a y-offset is tracked. It is "accumulated" in the sense that
            // for each further depth in the graph, the y-offset increases on top of its current value. The increase amount is determined
            // by the height of the current depth. In other words, for a depth n, its y-offset yn = y0 + y1 + ... + y(n-1).
            // In order to have some space between each depth, an extra vertical offset is added.
            var accumulatedYOffset = k_VerticalNodeOffset + k_NodeHeight;
            
            for (var d = 1; d < depthCount - 1; d++)
            {
                var rooms = roomLayout[d];

                // The relative position of the node. The center node should be at 0.
                // This ordering allows each depth of nodes to be aligned with the center of the graph.
                var horizontalOrder = rooms.Count / 2 * -1;
                
                // The height of a depth is assumed to be the height of its tallest node. The highest node height per depth
                // is hence tracked in order to calculate the accumulated y offset. 
                var highestNodeHeight = 0;
                
                foreach (var room in rooms)
                {
                    var xOffset = horizontalOrder * k_HorizontalNodeOffset;
                    CreateEncounterNode(room, new Vector2(xOffset, accumulatedYOffset), ref gameObjectVariables);
                    
                    if (room.nodeHeight > highestNodeHeight)
                        highestNodeHeight = room.nodeHeight;

                    horizontalOrder++;
                }
                
                accumulatedYOffset += highestNodeHeight + k_VerticalNodeOffset;

                // Connect the rooms from the previous depth to the newly created rooms in the current depth
                var roomsInPreviousDepth = roomLayout[d - 1];
                foreach (var room in roomsInPreviousDepth)
                {
                    foreach (var outputPath in room.outputPaths)
                    {
                        var outputPort = room.node.GetOutputPortByName("Output");
                        var inputPort = rooms[outputPath].node.GetInputPortByName("Input");

                        s_DungeonGraph.Connect(outputPort, inputPort);
                    }
                }
            }

            // Create the end node and connect all the rooms in the previous depth to the end node.
            var endNode = new EndNode
            {
                Position = new Vector2(0, accumulatedYOffset)
            };
            s_DungeonGraph.AddNode(endNode);
            endNode.GetInputPortByName("Prefab").TrySetValue(s_Sheet.endRoom);

            var roomsInDepthBeforeEnd = roomLayout[depthCount - 2];
            var endNodeInputPort = endNode.GetInputPortByName("Input");
            foreach (var room in roomsInDepthBeforeEnd)
            {
                var outputPort = room.node.GetOutputPortByName("Output");
                s_DungeonGraph.Connect(outputPort, endNodeInputPort);
            }

            GraphDatabase.SaveGraph(s_DungeonGraph);
            
            s_DungeonGraph.UndoEndRecordGraph();

            var assetPath = AssetDatabase.LoadMainAssetAtPath(path);
            AssetDatabase.OpenAsset(assetPath);
        }

        /// <summary>
        /// Adds an encounter node context node to the dungeon graph and fills it with a random number of enemy block nodes.
        /// Also adds an accompanying event node (reward or merchant).
        /// For each enemy block node, a gameObject variable is also added.
        /// </summary>
        /// <param name="room">Room data of this encounter node.</param>
        /// <param name="position">The position the encounter node should have.</param>
        /// <param name="gameObjectVariables">A dictionary that keeps track of preexisting gameObject variables to reuse.</param>
        static void CreateEncounterNode(Room room, Vector2 position, ref Dictionary<GameObject, IVariable> gameObjectVariables)
        {
            var encounterRoomNode = new EncounterNode();

            encounterRoomNode.Position = position;

            s_DungeonGraph.AddNode(encounterRoomNode);

            room.node = encounterRoomNode;
            room.nodeHeight = k_EncounterNodeBaseHeight;
            
            var accumulatedEnemyYOffset = position.y + k_VerticalEventNodeOffset + k_EventNodeHeight +
                                          k_EnemyVariableNodeOffset;

            var numberOfEnemies = Random.Range(1, s_Sheet.maxEnemiesPerEncounter + 1);
            for (var i = 0; i < numberOfEnemies; i++)
            {
                var enemyBlockNode = new EnemyBlockNode();
                encounterRoomNode.AddBlockNode(enemyBlockNode);

                var enemyType = Random.Range(0, s_Sheet.enemyTypes.Length);
                var variableNodePosition = new Vector2(encounterRoomNode.Position.x, accumulatedEnemyYOffset);
                var enemyVariableNode = CreateGameObjectVariableNode(s_Sheet.enemyTypes[enemyType], variableNodePosition, ref gameObjectVariables);

                s_DungeonGraph.Connect(enemyVariableNode.GetOutputPort(0),
                    enemyBlockNode.GetInputPortByName("Prefab"));

                room.nodeHeight += k_EnemyBlockNodeHeight;
                accumulatedEnemyYOffset += k_EnemyVariableNodeOffset;
            }
            
            switch (room.eventType)
            {
                case EventType.Reward:
                    CreateRewardNode(encounterRoomNode, ref gameObjectVariables);
                    break;
                case EventType.Merchant:
                    CreateMerchantNode(encounterRoomNode);
                    break;
                case EventType.None:
                default:
                    break;
            }
        }

        /// <summary>
        /// Adds a reward node to the dungeon graph and connects it to its related encounter node.
        /// A gameObject variable node containing a reference to the reward prefab is also added and connected to the reward node.
        /// </summary>
        /// <param name="encounterRoomNode">The encounter node to which the reward node will be connected.</param>
        /// <param name="gameObjectVariables">A dictionary that keeps track of preexisting gameObject variables to reuse.</param>
        static void CreateRewardNode(EncounterNode encounterRoomNode, ref Dictionary<GameObject, IVariable> gameObjectVariables)
        {
            var rewardNode = new RewardNode
            {
                Position = new Vector2(encounterRoomNode.Position.x - k_EventNodeWidth - k_HorizontalNodeSpacer,
                    encounterRoomNode.Position.y + k_VerticalEventNodeOffset)
            };
            s_DungeonGraph.AddNode(rewardNode);
            var rewardType = Random.Range(0, s_Sheet.rewardTypes.Length);
            var position = new Vector2(rewardNode.Position.x,
                rewardNode.Position.y + k_VerticalRewardVariableNodeOffset);
            var rewardVariableNode = CreateGameObjectVariableNode(s_Sheet.rewardTypes[rewardType], position, ref gameObjectVariables);

            s_DungeonGraph.Connect(rewardVariableNode.GetOutputPort(0),
                rewardNode.GetInputPortByName("Prefab"));
            s_DungeonGraph.Connect(rewardNode.GetOutputPortByName("Encounter"),
                encounterRoomNode.GetInputPortByName("Event"));
        }

        /// <summary>
        /// Adds a merchant node to the dungeon graph as well as a randomly selected list of wares.
        /// Connects the merchant node to its related encounter node.
        /// </summary>
        /// <param name="encounterRoomNode">The encounter node to which the merchant node will be connected.</param>
        /// <remarks>The wares are contained in a list constant node that is connected to the merchant node.</remarks>
        static void CreateMerchantNode(EncounterNode encounterRoomNode)
        {
            var merchantNode = new MerchantNode
            {
                Position = new Vector2(encounterRoomNode.Position.x - k_EventNodeWidth - k_HorizontalNodeSpacer,
                    encounterRoomNode.Position.y + k_VerticalEventNodeOffset)
            };

            s_DungeonGraph.AddNode(merchantNode);

            var numberOfProducts = Random.Range(1, s_Sheet.merchantWares.Length + 1);
            var wares = new List<GameObject>();

            for (var i = 0; i < numberOfProducts; i++)
            {
                wares.Add(s_Sheet.merchantWares[Random.Range(0, s_Sheet.merchantWares.Length)]);
            }

            var position =
                new Vector2(merchantNode.Position.x - k_MerchantWaresNodeWidth - k_HorizontalNodeSpacer,
                    merchantNode.Position.y);
            var waresConstantNode = s_DungeonGraph.CreateConstantNode<List<GameObject>>(position);
            waresConstantNode.TrySetValue(wares);

            s_DungeonGraph.Connect(waresConstantNode.GetOutputPort(0),
                merchantNode.GetInputPortByName("Wares"));

            s_DungeonGraph.Connect(merchantNode.GetOutputPortByName("Encounter"),
                encounterRoomNode.GetInputPortByName("Event"));
        }
        
        /// <summary>
        /// Adds a variable node to the dungeon graph and creates a blackboard variable if one does not already exist for the given gameObject.
        /// </summary>
        /// <param name="gameObject">The gameObject of which the created variable node will hold a reference to.</param>
        /// <param name="parentNodePosition">The position of the node that owns this variable node.</param>
        /// <param name="gameObjectVariables">A dictionary that keeps track of preexisting gameObject variables to reuse.</param>
        /// <returns></returns>
        static IVariableNode CreateGameObjectVariableNode(GameObject gameObject, Vector2 parentNodePosition, ref Dictionary<GameObject, IVariable> gameObjectVariables)
        {
            if (!gameObjectVariables.ContainsKey(gameObject))
            {
                var variable = s_DungeonGraph.CreateVariable(gameObject.name, gameObject);
                gameObjectVariables.Add(gameObject, variable);
            }

            var variableNode = s_DungeonGraph.AddVariableNode(gameObjectVariables[gameObject],
                new Vector2(parentNodePosition.x - k_VariableNodeWidth - k_HorizontalNodeSpacer, parentNodePosition.y));

            return variableNode;
        }

        /// <summary>
        /// Checks that the dungeon graph generation sheet does not contain any invalid value.
        /// </summary>
        /// <returns>False if the sheet contains any invalid value, true otherwise.</returns>
        static bool ValidateDungeonGraphGenerationSheet()
        {
            var valid = ValidateGameObjectIsNotNull(s_Sheet.startRoom, "The start room")
                        && ValidateGameObjectIsNotNull(s_Sheet.endRoom, "The end room");

            foreach (var enemyType in s_Sheet.enemyTypes)
            {
                valid = valid && ValidateGameObjectIsNotNull(enemyType, "Enemy types");
            }

            foreach (var rewardType in s_Sheet.rewardTypes)
            {
                valid = valid && ValidateGameObjectIsNotNull(rewardType, "Reward types");
            }

            foreach (var product in s_Sheet.merchantWares)
            {
                valid = valid && ValidateGameObjectIsNotNull(product, "Merchant wares");
            }

            valid = valid && ValidatePropertyIsGreaterThanZero(s_Sheet.depth, "Depth")
                          && ValidatePropertyIsGreaterThanZero(s_Sheet.maxRoomsPerDepth,"Max rooms per depth")
                          && ValidatePropertyIsGreaterThanZero(s_Sheet.maxEnemiesPerEncounter,"Max enemies per encounter");

            if (s_Sheet.merchantChanceRate is < 0.0f or > 1.0f)
            {
                Debug.LogWarning("Merchant chance rate must be at least 0 and not more than 1");
                valid = false;
            }

            return valid;
        }

        /// <summary>
        /// Logs a warning if the provided gameObject is null.
        /// </summary>
        /// <param name="gameObject">The GameObject value to validate.</param>
        /// <param name="propertyName">The name used to refer to the provided gameObject in the warning message (when applicable).</param>
        /// <returns>False if <paramref name="gameObject"/> is null, true otherwise.</returns>
        static bool ValidateGameObjectIsNotNull(GameObject gameObject, string propertyName)
        {
            if (gameObject == null)
            {
                Debug.LogWarning($"{propertyName} cannot be null.", s_Sheet);
                return false;
            }

            return true;
        }

        /// <summary>
        /// Logs a warning if the provided integer value is equal to zero or lower.
        /// </summary>
        /// <param name="value">An integer value to validate.</param>
        /// <param name="name">The name of this value (used in the warning message when applicable).</param>
        /// <returns>True if <paramref name="value"/> is bigger than zero, false otherwise.</returns>
        static bool ValidatePropertyIsGreaterThanZero(int value, string name)
        {
            if (value <= 0)
            {
                Debug.LogWarning($"{name} must be greater than 0", s_Sheet);
                return false;
            }

            return true;
        }
    }
}
