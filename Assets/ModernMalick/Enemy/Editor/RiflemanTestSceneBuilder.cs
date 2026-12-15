using System.Collections.Generic;
using System.Linq;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

namespace ModernMalick.Huntwave.Rifleman.Editor
{
    /// <summary>
    /// Generates the rifleman test arena ("Twin Lots"): two different two-storey Build 2.0 houses facing each other over a
    /// 25m contested lane, flank yards, an insertion pad (south) and an extraction pad (north). Everything sits on the
    /// 2.5m x 3m grid. Re-running rebuilds the whole scene.
    /// Grid colour key: Light Gray outer walls, White inner walls, Dark Gray floors/stairs, Gray roofs, Violet cover,
    /// Orange climbable, Blue insertion, Green extraction, Red loot, Black boundary.
    /// </summary>
    public static class RiflemanTestSceneBuilder
    {
        public const string ScenePath = RiflemanAssetBuilder.Root + "/Scenes/RiflemanTest.unity";
        private const string NavMeshPath = RiflemanAssetBuilder.Root + "/Scenes/RiflemanTest NavMesh.asset";
        private const string SourceScene = "Assets/ModernMalick/Scenes/Playground.unity";
        private const string Base = "Assets/Art/Synty/PolygonGeneric/Prefabs/Base/";
        private const string Block = "Assets/Art/Synty/PolygonPrototype/Prefabs/Buildings/Simple/SM_Buildings_Block_1x1_01.prefab";
        private const string Grid = "Assets/Art/Scalable Grid Prototype Materials/Materials/";
        private const float U = 2.5f;
        private const float H = 3f;

        private static Material _outer, _inner, _floor, _roof, _cover, _climb, _insert, _extract, _loot, _lootTaken, _boundary, _ground;
        private static readonly Dictionary<string, GameObject> Prefabs = new();

        [MenuItem("MM/Rifleman/Build Test Scene")]
        public static string Build()
        {
            var log = new System.Text.StringBuilder();
            LoadMaterials();

            // Copy the environment look from Playground before replacing the scene.
            if (SceneManager.GetActiveScene().path != SourceScene) EditorSceneManager.OpenScene(SourceScene, OpenSceneMode.Single);
            var env = EnvSettings.Capture();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            env.Apply();

            Instantiate("Assets/ModernMalick/Prefabs/Levels/Rendering.prefab", null, Vector3.zero, 0f);
            Instantiate("Assets/ModernMalick/Prefabs/Levels/Game Manager.prefab", null, Vector3.zero, 0f);
            Instantiate("Assets/ModernMalick/Prefabs/Player.prefab", null, new Vector3(30f, 0.05f, 3f), 0f);

            var level = new GameObject("Level").transform;
            BuildGroundAndBoundary(level);
            BuildWestHouse(Group(level, "House West"));
            BuildEastHouse(Group(level, "House East"));
            BuildLane(Group(level, "Lane Cover"));
            BuildYards(Group(level, "Yards"));

            var surface = level.gameObject.AddComponent<NavMeshSurface>();
            surface.collectObjects = CollectObjects.Children;
            surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
            surface.layerMask = 1;
            surface.BuildNavMesh();

            var gameplay = new GameObject("Gameplay").transform;
            BuildMarkers(gameplay);
            var enemies = new GameObject("Enemies").transform;
            BuildEnemies(enemies, log);

            EditorSceneManager.SaveScene(scene, ScenePath);
            if (AssetDatabase.LoadAssetAtPath<NavMeshData>(NavMeshPath)) AssetDatabase.DeleteAsset(NavMeshPath);
            AssetDatabase.CreateAsset(surface.navMeshData, NavMeshPath);
            EditorUtility.SetDirty(surface);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);

            var tri = NavMesh.CalculateTriangulation();
            log.AppendLine($"Scene saved: {ScenePath}, navmesh {tri.vertices.Length} verts");
            return log.ToString();
        }

        // ---------- Layout ----------

        private static void BuildGroundAndBoundary(Transform level)
        {
            Box(level, "Ground", new Vector3(-12f, -1f, -12f), new Vector3(84f, 1f, 69f), _ground);
            var b = Group(level, "Boundary");
            Box(b, "Boundary S", new Vector3(-1f, 0f, -1f), new Vector3(62f, 6f, 1f), _boundary);
            Box(b, "Boundary N", new Vector3(-1f, 0f, 45f), new Vector3(62f, 6f, 1f), _boundary);
            Box(b, "Boundary W", new Vector3(-1f, 0f, 0f), new Vector3(1f, 6f, 45f), _boundary);
            Box(b, "Boundary E", new Vector3(60f, 0f, 0f), new Vector3(1f, 6f, 45f), _boundary);
        }

        // West house: 12.5 x 15m (x 5..17.5, z 15..30). Two rooms per floor on the west, a 5m hall with a straight
        // 2.5m-wide stair on the lane side, doors on every facade.
        private static void BuildWestHouse(Transform house)
        {
            const float x0 = 5f, z0 = 15f, x1 = 17.5f, z1 = 30f;
            FloorRect(Group(house, "Floor 0"), x0, z0, x1, z1, 0f, _floor, null);
            FloorRect(Group(house, "Floor 1"), x0, z0, x1, z1, H, _floor, (x, z) => x >= 15f && z >= 17.5f && z < 22.5f);
            FloorRect(Group(house, "Roof"), x0, z0, x1, z1, 2 * H, _roof, null);

            var g0 = Group(house, "Walls 0");
            WallRun(g0, 'x', z0, x0, 0f, "SWSDS", _outer);  // south
            WallRun(g0, 'x', z1, x0, 0f, "SWSDS", _outer);  // north
            WallRun(g0, 'z', x1, z0, 0f, "DWSWSD", _outer); // east (lane)
            WallRun(g0, 'z', x0, z0, 0f, "SWDSWS", _outer); // west (yard)
            WallRun(g0, 'z', 12.5f, z0, 0f, "SDSSDS", _inner);
            WallRun(g0, 'x', 22.5f, x0, 0f, "SDS", _inner);

            var g1 = Group(house, "Walls 1");
            WallRun(g1, 'x', z0, x0, H, "WSWSS", _outer);
            WallRun(g1, 'x', z1, x0, H, "SWSWS", _outer);
            WallRun(g1, 'z', x1, z0, H, "WSSWWS", _outer);
            WallRun(g1, 'z', x0, z0, H, "SWSSWS", _outer);
            WallRun(g1, 'z', 12.5f, z0, H, "SDSSDS", _inner);
            WallRun(g1, 'x', 22.5f, x0, H, "SDS", _inner);
            // Stairwell guard rails around the opening (x 15..17.5, z 17.5..22.5).
            WallRun(g1, 'z', 15f, 17.5f, H, "RR", _inner);
            WallRun(g1, 'x', 17.5f, 15f, H, "R", _inner);

            var stairs = Group(house, "Stairs");
            Stairs(stairs, 15f, 17.5f, 0f, 'z');
            Stairs(stairs, 15f, 20f, 1.5f, 'z');
            Corners(Group(house, "Corners"), x0, z0, x1, z1);
        }

        // East house: 12.5 x 15m (x 42.5..55, z 12.5..27.5). Open front bay facing the lane, side room, a large back room
        // with the stair along the north wall, and an upper balcony on the north side reachable by climbing.
        private static void BuildEastHouse(Transform house)
        {
            const float x0 = 42.5f, z0 = 12.5f, x1 = 55f, z1 = 27.5f;
            FloorRect(Group(house, "Floor 0"), x0, z0, x1, z1, 0f, _floor, null);
            FloorRect(Group(house, "Floor 1"), x0, z0, x1, z1, H, _floor, (x, z) => z >= 25f && x >= 47.5f && x < 52.5f);
            FloorRect(Group(house, "Roof"), x0, z0, x1, z1, 2 * H, _roof, null);

            var g0 = Group(house, "Walls 0");
            WallRun(g0, 'z', x0, z0, 0f, "DWDWDS", _outer); // west (lane)
            WallRun(g0, 'x', z0, x0, 0f, "SWSDS", _outer);  // south
            WallRun(g0, 'z', x1, z0, 0f, "SWSDWS", _outer); // east (yard)
            WallRun(g0, 'x', z1, x0, 0f, "WSSSS", _outer);  // north
            WallRun(g0, 'z', 50f, z0, 0f, "SDS", _inner);
            WallRun(g0, 'x', 20f, x0, 0f, "SDSSD", _inner);

            var g1 = Group(house, "Walls 1");
            WallRun(g1, 'z', x0, z0, H, "WWSWSS", _outer);
            WallRun(g1, 'x', z0, x0, H, "SWSWS", _outer);
            WallRun(g1, 'z', x1, z0, H, "SWSSWS", _outer);
            WallRun(g1, 'x', z1, x0, H, "DWSSS", _outer);
            WallRun(g1, 'x', 20f, x0, H, "SDSSD", _inner);
            WallRun(g1, 'x', 25f, 47.5f, H, "RR", _inner);
            WallRun(g1, 'z', 47.5f, 25f, H, "R", _inner);

            var stairs = Group(house, "Stairs");
            Stairs(stairs, 47.5f, 25f, 0f, 'x');
            Stairs(stairs, 50f, 25f, 1.5f, 'x');
            Corners(Group(house, "Corners"), x0, z0, x1, z1);

            // Balcony (x 42.5..50, z 27.5..30) at 3m: climbable from the ground through the rail gap at x 45..47.5.
            var balcony = Group(house, "Balcony");
            FloorRect(balcony, x0, z1, 50f, 30f, H, _climb, null);
            WallRun(balcony, 'x', 30f, x0, H, "S-S", _outer, Base + "SM_Bld_Base_Wall_Half_01.prefab");
            WallRun(balcony, 'z', 50f, z1, H, "S", _outer, Base + "SM_Bld_Base_Wall_Half_01.prefab");
            Box(balcony, "Climb Step", new Vector3(45f, 0f, 30.25f), new Vector3(2.5f, 1.5f, 1.25f), _climb);
            Pillar(balcony, new Vector3(50f, 0f, 30f), 2);
            Pillar(balcony, new Vector3(42.5f, 0f, 30f), 2);
        }

        // Contested lane between the houses (x 17.5..42.5): a climbable centre berm, low crouch walls and tall blocks.
        private static void BuildLane(Transform lane)
        {
            Box(lane, "Berm (climb 1.5m)", new Vector3(27.5f, 0f, 20f), new Vector3(5f, 1.5f, 5f), _climb);
            Box(lane, "Low Wall SW", new Vector3(21.25f, 0f, 9.5f), new Vector3(3.75f, 1.25f, 0.5f), _cover);
            Box(lane, "Low Wall NE", new Vector3(37f, 0f, 33.5f), new Vector3(3.75f, 1.25f, 0.5f), _cover);
            Box(lane, "Low Wall E", new Vector3(36.5f, 0f, 16.5f), new Vector3(0.5f, 1.25f, 3.75f), _cover);
            Box(lane, "Low Wall W", new Vector3(23f, 0f, 26f), new Vector3(0.5f, 1.25f, 3.75f), _cover);
            Box(lane, "Tall Block W", new Vector3(19.5f, 0f, 20.5f), new Vector3(2.5f, 2.75f, 2.5f), _cover);
            Box(lane, "Tall Block E", new Vector3(38.5f, 0f, 23f), new Vector3(2.5f, 2.75f, 2.5f), _cover);
            Box(lane, "Tall Block S", new Vector3(29f, 0f, 10.5f), new Vector3(2f, 2.75f, 3f), _cover);
            Box(lane, "Tall Block N", new Vector3(29f, 0f, 32f), new Vector3(2f, 2.75f, 4f), _cover);
        }

        // Insertion (south), extraction (north) and the flank yards behind the houses.
        private static void BuildYards(Transform yards)
        {
            // Insertion screen: a tall wall so the player spawns unseen and chooses a side to leave by.
            Box(yards, "Insertion Screen", new Vector3(25f, 0f, 7f), new Vector3(10f, 2.75f, 0.5f), _cover);
            Box(yards, "Insertion Screen W", new Vector3(24.5f, 0f, 0f), new Vector3(0.5f, 2.75f, 5.5f), _cover);
            Box(yards, "Insertion Screen E", new Vector3(35f, 0f, 0f), new Vector3(0.5f, 2.75f, 5.5f), _cover);
            Box(yards, "Low Wall SW Yard", new Vector3(7f, 0f, 7f), new Vector3(4f, 1.25f, 0.5f), _cover);
            Box(yards, "Tall Block SE Yard", new Vector3(48f, 0f, 5f), new Vector3(2.5f, 2.75f, 2.5f), _cover);
            Box(yards, "Tall Block NW Yard", new Vector3(8f, 0f, 36f), new Vector3(2.5f, 2.75f, 2.5f), _cover);
            Box(yards, "Tall Block NE Yard", new Vector3(52f, 0f, 36f), new Vector3(2.5f, 2.75f, 2.5f), _cover);
            Box(yards, "Low Wall W Yard", new Vector3(1.5f, 0f, 22.5f), new Vector3(0.5f, 1.25f, 3.75f), _cover);
            Box(yards, "Low Wall E Yard", new Vector3(57.5f, 0f, 17.5f), new Vector3(0.5f, 1.25f, 3.75f), _cover);
            // Extraction ring: half-height walls the guard fights from.
            Box(yards, "Extract Wall W", new Vector3(24.5f, 0f, 38.5f), new Vector3(0.5f, 1.25f, 3.75f), _cover);
            Box(yards, "Extract Wall E", new Vector3(35f, 0f, 38.5f), new Vector3(0.5f, 1.25f, 3.75f), _cover);
            Box(yards, "Extract Wall S", new Vector3(27.5f, 0f, 36.5f), new Vector3(5f, 1.25f, 0.5f), _cover);
        }

        private static void BuildMarkers(Transform gameplay)
        {
            var insertion = Box(gameplay, "Insertion", new Vector3(26f, 0f, 1.5f), new Vector3(8f, 0.02f, 4f), _insert);
            RemoveColliders(insertion);

            var extraction = Box(gameplay, "Extraction", new Vector3(26.5f, 0f, 39.5f), new Vector3(7f, 0.02f, 4.5f), _extract);
            RemoveColliders(extraction);
            var trigger = new GameObject("Extraction Zone");
            trigger.transform.SetParent(gameplay, false);
            trigger.transform.position = new Vector3(30f, 1.5f, 41.75f);
            var box = trigger.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(7f, 3f, 4.5f);
            trigger.AddComponent<ExtractionZone>();

            var loot = Group(gameplay, "Loot");
            var spots = new (string name, Vector3 pos)[] {
                ("Loot West Kitchen", new Vector3(8.75f, 0f, 27f)),
                ("Loot West Upstairs N", new Vector3(8.75f, H, 27f)),
                ("Loot West Upstairs S", new Vector3(8.75f, H, 18f)),
                ("Loot East Side Room", new Vector3(52.5f, 0f, 16.25f)),
                ("Loot East Upstairs", new Vector3(48.75f, H, 15f)),
                ("Loot East Back Room", new Vector3(44f, 0f, 24f)),
                ("Loot Berm", new Vector3(30f, 1.5f, 22.5f)),
                ("Loot NW Yard", new Vector3(9.25f, 0f, 40f)),
            };
            foreach (var (name, pos) in spots) {
                var pad = Box(loot, name, pos + new Vector3(-0.4f, 0.01f, -0.4f), new Vector3(0.8f, 0.15f, 0.8f), _loot);
                RemoveColliders(pad);
                var col = pad.AddComponent<BoxCollider>();
                col.isTrigger = true;
                col.center = new Vector3(0.5f, 5f, 0.5f);
                col.size = new Vector3(1.75f, 12f, 1.75f);
                var lp = pad.AddComponent<LootPoint>();
                var so = new SerializedObject(lp);
                so.FindProperty("marker").objectReferenceValue = pad.GetComponentInChildren<Renderer>();
                so.FindProperty("collectedMaterial").objectReferenceValue = _lootTaken;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        // ---------- Enemies ----------

        private static void BuildEnemies(Transform parent, System.Text.StringBuilder log)
        {
            var routes = Group(parent, "Routes");

            // 1. Solo guard near insertion (1v1 tuning), watching the south yard from behind the SE block.
            Enemy(parent, "Rifleman Solo Guard", new Vector3(47f, 0f, 9f), 150f, 0, null, new[] { 0f, -40f, 60f });

            // 2-3. Patrol pair looping the lane (squad 1), starting on opposite corners.
            var lanePoints = new[] { new Vector3(21f, 0f, 14f), new Vector3(21f, 0f, 31f), new Vector3(39f, 0f, 31f), new Vector3(39f, 0f, 14f) };
            var laneA = Route(routes, "Route Lane A", lanePoints, false, new[] { 2f, 2f, 2f, 2f });
            var laneB = Route(routes, "Route Lane B", lanePoints.Skip(2).Concat(lanePoints.Take(2)).ToArray(), false, new[] { 2f, 2f, 2f, 2f });
            Enemy(parent, "Rifleman Lane A", lanePoints[0], 0f, 1, laneA, null);
            Enemy(parent, "Rifleman Lane B", lanePoints[2], 180f, 1, laneB, null);

            // 4-5. West house (squad 2): upstairs window overwatch on the lane, ground-floor room patrol.
            Enemy(parent, "Rifleman West Overwatch", new Vector3(15.75f, H, 26.25f), 90f, 2, null, new[] { 0f, -35f, 35f });
            var westRooms = Route(routes, "Route West Rooms", new[] { new Vector3(8.75f, 0f, 18.75f), new Vector3(8.75f, 0f, 26.25f), new Vector3(14f, 0f, 27.5f) }, true, null);
            Enemy(parent, "Rifleman West Rooms", new Vector3(8.75f, 0f, 18.75f), 90f, 2, westRooms, null);

            // 6-7. East house (squad 3): upstairs window overwatch on the lane, ground-floor patrol bay <-> back room.
            Enemy(parent, "Rifleman East Overwatch", new Vector3(44.25f, H, 16.25f), 270f, 3, null, new[] { 0f, -35f, 35f });
            var eastRooms = Route(routes, "Route East Rooms", new[] { new Vector3(46.25f, 0f, 16.25f), new Vector3(48.75f, 0f, 22.5f), new Vector3(53.5f, 0f, 22.5f) }, true, null);
            Enemy(parent, "Rifleman East Rooms", new Vector3(46.25f, 0f, 16.25f), 270f, 3, eastRooms, null);

            // 8. Backyard flank patroller, east side to the north yard and back.
            var flank = Route(routes, "Route East Yard", new[] { new Vector3(57.5f, 0f, 8f), new Vector3(57.5f, 0f, 31f), new Vector3(47f, 0f, 40f) }, true, null);
            Enemy(parent, "Rifleman Yard Patrol", new Vector3(57.5f, 0f, 8f), 0f, 0, flank, null);

            // 9. Extraction guard inside the extraction ring, facing the lane.
            Enemy(parent, "Rifleman Extraction Guard", new Vector3(30f, 0f, 41.5f), 180f, 4, null, new[] { 0f, -50f, 50f });
            log.AppendLine("Placed 9 riflemen.");
        }

        private static void Enemy(Transform parent, string name, Vector3 position, float yaw, int squad, PatrolRoute route, float[] lookAngles)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(RiflemanAssetBuilder.PrefabPath);
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            go.name = name;
            if (NavMesh.SamplePosition(position, out var hit, 1.5f, NavMesh.AllAreas)) position = hit.position;
            go.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
            var so = new SerializedObject(go.GetComponent<Rifleman>());
            so.FindProperty("squad").intValue = squad;
            so.FindProperty("route").objectReferenceValue = route;
            if (lookAngles != null) {
                var arr = so.FindProperty("guardLookAngles");
                arr.arraySize = lookAngles.Length;
                for (var i = 0; i < lookAngles.Length; i++) arr.GetArrayElementAtIndex(i).floatValue = lookAngles[i];
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static PatrolRoute Route(Transform parent, string name, Vector3[] points, bool pingPong, float[] waits)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            for (var i = 0; i < points.Length; i++) {
                var p = new GameObject($"Point {i + 1}").transform;
                p.SetParent(go.transform, false);
                p.position = points[i];
                var next = points[(i + 1) % points.Length];
                var prev = points[(i + points.Length - 1) % points.Length];
                var look = pingPong && i == points.Length - 1 ? points[i] - prev : next - points[i];
                look.y = 0f;
                if (look.sqrMagnitude > 0.01f) p.rotation = Quaternion.LookRotation(look);
            }
            var route = go.AddComponent<PatrolRoute>();
            var so = new SerializedObject(route);
            so.FindProperty("pingPong").boolValue = pingPong;
            if (waits != null) {
                var arr = so.FindProperty("waits");
                arr.arraySize = waits.Length;
                for (var i = 0; i < waits.Length; i++) arr.GetArrayElementAtIndex(i).floatValue = waits[i];
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            return route;
        }

        // ---------- Build 2.0 helpers ----------

        /// <summary>
        /// One Build 2.0 piece per 2.5m segment. S solid, W window (1.5m sill, open above), D double-large door
        /// (2.38 x 2.6m opening), R stair rail (1.5m), '-' nothing. Axis 'x' runs along X at z = line; 'z' along Z at x = line.
        /// </summary>
        private static void WallRun(Transform parent, char axis, float line, float start, float y, string pattern, Material mat, string solidOverride = null)
        {
            for (var i = 0; i < pattern.Length; i++) {
                var prefab = pattern[i] switch {
                    'S' => solidOverride ?? Base + "SM_Bld_Base_Wall_01.prefab",
                    'W' => Base + "SM_Bld_Base_Wall_Half_01.prefab",
                    'D' => Base + "SM_Bld_Base_Wall_Door_Double_Large_01.prefab",
                    'R' => Base + "SM_Bld_Base_Stairwell_Wall_01.prefab",
                    _ => null
                };
                if (prefab == null) continue;
                var a = start + i * U;
                var go = axis == 'x'
                    ? Instantiate(prefab, parent, new Vector3(a + U, y, line), 0f)
                    : Instantiate(prefab, parent, new Vector3(line, y, a), 90f);
                Paint(go, mat);
            }
        }

        private static void FloorRect(Transform parent, float x0, float z0, float x1, float z1, float y, Material mat, System.Func<float, float, bool> skip)
        {
            for (var x = x0; x < x1 - 0.01f; x += U)
            for (var z = z0; z < z1 - 0.01f; z += U) {
                if (skip != null && skip(x, z)) continue;
                Paint(Instantiate(Base + "SM_Bld_Base_Floor_Combined_01.prefab", parent, new Vector3(x + U, y, z), 0f), mat);
            }
        }

        /// <summary>A 2.5 x 2.5m flight rising 1.5m from cell min corner (x0, z0) along +X or +Z.</summary>
        private static void Stairs(Transform parent, float x0, float z0, float y, char rise)
        {
            var go = rise == 'z'
                ? Instantiate(Base + "SM_Bld_Base_Stairs_01.prefab", parent, new Vector3(x0, y, z0), 180f)
                : Instantiate(Base + "SM_Bld_Base_Stairs_01.prefab", parent, new Vector3(x0, y, z0 + U), 270f);
            Paint(go, _floor);
        }

        private static void Corners(Transform parent, float x0, float z0, float x1, float z1)
        {
            foreach (var c in new[] { new Vector3(x0, 0f, z0), new Vector3(x1, 0f, z0), new Vector3(x0, 0f, z1), new Vector3(x1, 0f, z1) })
                Pillar(parent, c, 2);
        }

        private static void Pillar(Transform parent, Vector3 basePos, int storeys)
        {
            for (var s = 0; s < storeys; s++)
                Paint(Instantiate(Base + "SM_Bld_Base_Pillar_01.prefab", parent, basePos + Vector3.up * (s * H), 0f), _outer);
        }

        // ---------- Prototype blockout ----------

        private static GameObject Box(Transform parent, string name, Vector3 min, Vector3 size, Material mat)
        {
            var go = Instantiate(Block, parent, min, 0f);
            go.name = name;
            go.transform.localScale = size;
            Paint(go, mat);
            return go;
        }

        // ---------- Utilities ----------

        private static GameObject Instantiate(string path, Transform parent, Vector3 position, float yaw)
        {
            if (!Prefabs.TryGetValue(path, out var prefab) || !prefab) Prefabs[path] = prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (!prefab) throw new System.Exception($"Missing prefab {path}");
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent ? parent.gameObject.scene : SceneManager.GetActiveScene());
            if (parent) go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
            return go;
        }

        private static void Paint(GameObject go, Material mat)
        {
            foreach (var r in go.GetComponentsInChildren<MeshRenderer>(true))
                r.sharedMaterials = Enumerable.Repeat(mat, r.sharedMaterials.Length).ToArray();
        }

        private static void RemoveColliders(GameObject go)
        {
            foreach (var c in go.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(c);
        }

        private static Transform Group(Transform parent, string name)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false);
            return t;
        }

        private static void LoadMaterials()
        {
            Material M(string n) => AssetDatabase.LoadAssetAtPath<Material>(Grid + n + ".mat") ?? throw new System.Exception($"Missing material {n}");
            _outer = M("Light_Gray_Prototype");
            _inner = M("White_Prototype");
            _floor = M("Dark_Gray_Prototype");
            _roof = M("Gray_Prototype");
            _cover = M("Violet_Prototype");
            _climb = M("Orange_Prototype");
            _insert = M("Blue_Prototype");
            _extract = M("Green_Prototype");
            _loot = M("Red_Prototype");
            _lootTaken = M("Gray_Prototype");
            _boundary = M("Black_Prototype");
            _ground = M("Ground/Gray_Ground_Prototype");
        }

        private struct EnvSettings
        {
            private Material _skybox;
            private UnityEngine.Rendering.AmbientMode _ambientMode;
            private Color _ambientLight, _ambientSky, _ambientEquator, _ambientGround;
            private float _ambientIntensity, _reflectionIntensity;
            private bool _fog;
            private Color _fogColor;
            private FogMode _fogMode;
            private float _fogDensity, _fogStart, _fogEnd;
            private UnityEngine.Rendering.DefaultReflectionMode _reflectionMode;
            private LightingSettings _lighting;

            public static EnvSettings Capture()
            {
                var s = new EnvSettings {
                    _skybox = RenderSettings.skybox, _ambientMode = RenderSettings.ambientMode, _ambientLight = RenderSettings.ambientLight,
                    _ambientSky = RenderSettings.ambientSkyColor, _ambientEquator = RenderSettings.ambientEquatorColor, _ambientGround = RenderSettings.ambientGroundColor,
                    _ambientIntensity = RenderSettings.ambientIntensity, _reflectionIntensity = RenderSettings.reflectionIntensity,
                    _fog = RenderSettings.fog, _fogColor = RenderSettings.fogColor, _fogMode = RenderSettings.fogMode, _fogDensity = RenderSettings.fogDensity,
                    _fogStart = RenderSettings.fogStartDistance, _fogEnd = RenderSettings.fogEndDistance, _reflectionMode = RenderSettings.defaultReflectionMode
                };
                try { s._lighting = Lightmapping.lightingSettings; } catch { s._lighting = null; }
                return s;
            }

            public void Apply()
            {
                RenderSettings.skybox = _skybox;
                RenderSettings.ambientMode = _ambientMode;
                RenderSettings.ambientLight = _ambientLight;
                RenderSettings.ambientSkyColor = _ambientSky;
                RenderSettings.ambientEquatorColor = _ambientEquator;
                RenderSettings.ambientGroundColor = _ambientGround;
                RenderSettings.ambientIntensity = _ambientIntensity;
                RenderSettings.reflectionIntensity = _reflectionIntensity;
                RenderSettings.defaultReflectionMode = _reflectionMode;
                RenderSettings.fog = _fog;
                RenderSettings.fogColor = _fogColor;
                RenderSettings.fogMode = _fogMode;
                RenderSettings.fogDensity = _fogDensity;
                RenderSettings.fogStartDistance = _fogStart;
                RenderSettings.fogEndDistance = _fogEnd;
                if (_lighting) Lightmapping.lightingSettings = _lighting;
            }
        }
    }
}
