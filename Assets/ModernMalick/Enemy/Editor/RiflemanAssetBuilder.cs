using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.AI;

namespace ModernMalick.Huntwave.Rifleman.Editor
{
    /// <summary>
    /// Builds every rifleman asset inside Assets/ModernMalick/Enemy: copied clips and masks, animator controller,
    /// materials, data, the orb projectile and the rifleman prefab. Re-running overwrites them in place.
    /// </summary>
    public static class RiflemanAssetBuilder
    {
        public const string Root = "Assets/ModernMalick/Enemy";
        public const string ClipsDir = Root + "/Animations/Clips";
        public const string ControllerPath = Root + "/Animations/Rifleman.controller";
        public const string UpperMaskPath = Root + "/Animations/Rifleman Upper Body.mask";
        public const string ArmsMaskPath = Root + "/Animations/Rifleman Arms.mask";
        public const string DataPath = Root + "/Data/Rifleman - Standard.asset";
        public const string PrefabPath = Root + "/Prefabs/Rifleman.prefab";
        public const string OrbPrefabPath = Root + "/Prefabs/Rifleman Orb.prefab";
        public const string MaterialsDir = Root + "/Materials";

        private const string KI = "Assets/Art/Kevin Iglesias/Human Animations";
        private const string KIMasks = KI + "/Models/Avatar Masks";
        private const string ModelPath = "Assets/Art/Synty/PolygonPrototype/Prefabs/Characters/Character_Dummy_Male_01_FixedScale.prefab";
        private const string RiflePath = "Assets/Art/Synty/PolygonPrototype/Prefabs/Props/SM_Prop_Rifle_01.prefab";
        private const int EnemyLayer = 7;

        // Rifle mesh facts (SM_Prop_Rifle_01): barrel along +Z, muzzle at z 0.72, stock at z -0.32.
        private const float RifleGripZ = 0.02f;
        private const float RifleGripY = -0.07f;
        private const float RifleMuzzleZ = 0.72f;
        private const float RifleMuzzleY = 0.05f;

        // Rest pose of Kevin Iglesias' spine proxy bone (Rig/B-root/B-spineProxy) in the source rig.
        private static readonly Vector3 ProxyRestPosition = new(0f, 1.063f, 0.023f);
        private static readonly Vector3 ProxyRestEuler = new(0.3f, 0f, 0f);

        private const float WalkSpeed = 1.4f;
        private const float RunSpeed = 3.6f;

        private static readonly (string name, string file, bool loop)[] ClipSources =
        {
            ("Idle", "MilitaryIdle01", true),
            ("Walk_F", "Walk01_Forward", true), ("Walk_B", "Walk01_Backward", true),
            ("Walk_L", "Walk01_Left", true), ("Walk_R", "Walk01_Right", true),
            ("Walk_FL", "Walk01_ForwardLeft", true), ("Walk_FR", "Walk01_ForwardRight", true),
            ("Walk_BL", "Walk01_BackwardLeft", true), ("Walk_BR", "Walk01_BackwardRight", true),
            ("Run_F", "Run01_Forward", true), ("Run_B", "Run01_Backward", true),
            ("Run_L", "Run01_Left", true), ("Run_R", "Run01_Right", true),
            ("Run_FL", "Run01_ForwardLeft", true), ("Run_FR", "Run01_ForwardRight", true),
            ("Run_BL", "Run01_BackwardLeft", true), ("Run_BR", "Run01_BackwardRight", true),
            ("Hold", "WeaponHold_AssaultRifle01", true),
            ("Aim", "AssaultRifle_Aim01", true),
            ("AimPrecise", "AssaultRifle_AimPrecise01", true),
            ("Shoot", "AssaultRifle_AimPrecise01_Shoot01", false),
            ("Stagger", "CombatDamage01", false),
            ("Stun", "Stun01", true),
            ("Hit1", "Damage01", false), ("Hit2", "Damage02", false), ("Hit3", "Damage03", false),
            ("Hit4", "Damage04", false), ("Hit5", "Damage05", false),
            ("Death1", "Death01", false), ("Death2", "Death02", false), ("Death3", "Death03", false),
            ("Death4", "Death04", false), ("Death5", "Death05", false),
        };

        [MenuItem("MM/Rifleman/Build Assets")]
        public static string BuildAll()
        {
            var log = new System.Text.StringBuilder();
            var clips = CopyClips(log);
            var upper = CopyMask("Human Body Upper Mask.mask", UpperMaskPath);
            var arms = CopyMask("Arms/Human Arms Mask.mask", ArmsMaskPath);
            var controller = BuildController(clips, upper, arms, log);
            var data = BuildData();
            var orb = BuildOrbPrefab();
            BuildPrefab(controller, data, orb, clips, log);
            AssetDatabase.SaveAssets();
            log.AppendLine("Built rifleman assets.");
            return log.ToString();
        }

        // ---------- Clips & masks ----------

        private static Dictionary<string, AnimationClip> CopyClips(System.Text.StringBuilder log)
        {
            var result = new Dictionary<string, AnimationClip>();
            var allModels = Directory.GetFiles(KI + "/Animations/Male", "*.fbx", SearchOption.AllDirectories).Select(p => p.Replace('\\', '/'))
                .Concat(Directory.GetFiles(KI + "/Animations/Masked Poses", "*.fbx", SearchOption.AllDirectories).Select(p => p.Replace('\\', '/')))
                .ToArray();
            var wanted = new HashSet<string>();
            foreach (var (name, file, loop) in ClipSources) {
                var path = allModels.FirstOrDefault(p => p.EndsWith("/HumanM@" + file + ".fbx"));
                if (path == null) {
                    log.AppendLine($"MISSING clip source {file}");
                    continue;
                }
                var source = AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().FirstOrDefault(c => !c.name.StartsWith("__preview__"));
                if (!source) {
                    log.AppendLine($"NO CLIP in {path}");
                    continue;
                }
                var target = $"{ClipsDir}/Rifleman_{name}.anim";
                wanted.Add(target);
                var copy = Object.Instantiate(source);
                copy.name = $"Rifleman_{name}";
                var settings = AnimationUtility.GetAnimationClipSettings(copy);
                settings.loopTime = loop;
                settings.loopBlendOrientation = true;
                settings.loopBlendPositionY = true;
                settings.keepOriginalOrientation = true;
                settings.keepOriginalPositionY = true;
                AnimationUtility.SetAnimationClipSettings(copy, settings);

                var existing = AssetDatabase.LoadAssetAtPath<AnimationClip>(target);
                if (existing) {
                    EditorUtility.CopySerialized(copy, existing);
                    existing.name = copy.name;
                    Object.DestroyImmediate(copy);
                    result[name] = existing;
                } else {
                    AssetDatabase.CreateAsset(copy, target);
                    result[name] = copy;
                }
            }
            // Drop clips from earlier builds that are no longer used.
            foreach (var old in Directory.GetFiles(ClipsDir, "Rifleman_*.anim").Select(p => p.Replace('\\', '/')))
                if (!wanted.Contains(old)) {
                    AssetDatabase.DeleteAsset(old);
                    log.AppendLine($"  removed old clip {Path.GetFileName(old)}");
                }
            return result;
        }

        /// <summary>Copies one of Kevin Iglesias' avatar masks (which include the B-spineProxy transform) into the enemy folder.</summary>
        private static AvatarMask CopyMask(string source, string target)
        {
            if (AssetDatabase.LoadAssetAtPath<AvatarMask>(target)) AssetDatabase.DeleteAsset(target);
            AssetDatabase.CopyAsset($"{KIMasks}/{source}", target);
            var mask = AssetDatabase.LoadAssetAtPath<AvatarMask>(target);
            // Let the left-hand grip IK act on these layers.
            mask.SetHumanoidBodyPartActive(AvatarMaskBodyPart.LeftHandIK, true);
            mask.SetHumanoidBodyPartActive(AvatarMaskBodyPart.RightHandIK, true);
            EditorUtility.SetDirty(mask);
            return mask;
        }

        // ---------- Controller ----------

        private static AnimatorController BuildController(Dictionary<string, AnimationClip> clips, AvatarMask upper, AvatarMask arms, System.Text.StringBuilder log)
        {
            if (AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath)) AssetDatabase.DeleteAsset(ControllerPath);
            var controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
            controller.AddParameter("VelocityX", AnimatorControllerParameterType.Float);
            controller.AddParameter("VelocityZ", AnimatorControllerParameterType.Float);

            // 0 Base: locomotion, stagger -> stun loop, deaths.
            var layers = controller.layers;
            layers[0].name = "Base";
            layers[0].iKPass = true;
            controller.layers = layers;
            var baseSm = controller.layers[0].stateMachine;

            var tree = new BlendTree {
                name = "Locomotion", blendType = BlendTreeType.FreeformCartesian2D,
                blendParameter = "VelocityX", blendParameterY = "VelocityZ", useAutomaticThresholds = false
            };
            AssetDatabase.AddObjectToAsset(tree, controller);
            AddMotion(tree, clips, "Idle", Vector2.zero, log);
            var dirs = new (string suffix, Vector2 dir)[] {
                ("F", new Vector2(0, 1)), ("B", new Vector2(0, -1)), ("L", new Vector2(-1, 0)), ("R", new Vector2(1, 0)),
                ("FL", new Vector2(-1, 1)), ("FR", new Vector2(1, 1)), ("BL", new Vector2(-1, -1)), ("BR", new Vector2(1, -1))
            };
            foreach (var (suffix, dir) in dirs) AddMotion(tree, clips, "Walk_" + suffix, dir.normalized * WalkSpeed, log);
            foreach (var (suffix, dir) in dirs) AddMotion(tree, clips, "Run_" + suffix, dir.normalized * RunSpeed, log);

            var locomotion = baseSm.AddState("Locomotion", new Vector3(300, 0));
            locomotion.motion = tree;
            baseSm.defaultState = locomotion;

            var stagger = baseSm.AddState("Stagger", new Vector3(300, 120));
            stagger.motion = Get(clips, "Stagger");
            stagger.speed = 1.3f;
            var stun = baseSm.AddState("Stun", new Vector3(560, 120));
            stun.motion = Get(clips, "Stun");
            var toStun = stagger.AddTransition(stun);
            toStun.hasExitTime = true;
            toStun.exitTime = 0.6f;
            toStun.duration = 0.25f;
            for (var i = 1; i <= 5; i++) baseSm.AddState($"Death{i}", new Vector3(560, -120 + i * 50)).motion = Get(clips, $"Death{i}");

            // 1 Hold: rifle carry pose on the arms only.
            var holdSm = AddLayer(controller, "Hold", arms, 1f);
            var hold = holdSm.AddState("Hold", new Vector3(300, 0));
            hold.motion = Get(clips, "Hold");
            holdSm.defaultState = hold;

            // 2 Aim: upper body aim, shouldered wind-up, shots.
            var aimSm = AddLayer(controller, "Aim", upper, 0f);
            var aim = aimSm.AddState("Aim", new Vector3(300, 0));
            aim.motion = Get(clips, "Aim");
            aimSm.defaultState = aim;
            var precise = aimSm.AddState("AimPrecise", new Vector3(300, 120));
            precise.motion = Get(clips, "AimPrecise");
            var shoot = aimSm.AddState("Shoot", new Vector3(560, 120));
            shoot.motion = Get(clips, "Shoot");
            shoot.speed = 1.6f;
            var shootBack = shoot.AddTransition(precise);
            shootBack.hasExitTime = true;
            shootBack.exitTime = 0.85f;
            shootBack.duration = 0.1f;

            // 3 Hit: upper body hit reactions, weighted in by script for each flinch.
            var hitSm = AddLayer(controller, "Hit", upper, 0f);
            var empty = hitSm.AddState("Empty", new Vector3(300, 0));
            empty.motion = Get(clips, "Aim");
            hitSm.defaultState = empty;
            for (var i = 1; i <= 5; i++) {
                var hit = hitSm.AddState($"Hit{i}", new Vector3(560, -120 + i * 50));
                hit.motion = Get(clips, $"Hit{i}");
                hit.speed = 1.5f;
                var back = hit.AddTransition(empty);
                back.hasExitTime = true;
                back.exitTime = 0.9f;
                back.duration = 0.1f;
            }

            EditorUtility.SetDirty(controller);
            return controller;
        }

        private static AnimatorStateMachine AddLayer(AnimatorController controller, string name, AvatarMask mask, float weight)
        {
            var sm = new AnimatorStateMachine { name = name, hideFlags = HideFlags.HideInHierarchy };
            AssetDatabase.AddObjectToAsset(sm, controller);
            controller.AddLayer(new AnimatorControllerLayer {
                name = name, avatarMask = mask, defaultWeight = weight, blendingMode = AnimatorLayerBlendingMode.Override,
                iKPass = true, stateMachine = sm
            });
            return sm;
        }

        private static void AddMotion(BlendTree tree, Dictionary<string, AnimationClip> clips, string name, Vector2 position, System.Text.StringBuilder log)
        {
            var clip = Get(clips, name);
            if (!clip) {
                log.AppendLine($"  missing blend clip {name}");
                return;
            }
            tree.AddChild(clip, position);
        }

        private static AnimationClip Get(Dictionary<string, AnimationClip> clips, string name) => clips.TryGetValue(name, out var c) ? c : null;

        // ---------- Data, materials, orb ----------

        /// <summary>Resets the standard data asset to the class defaults (the asset is owned by this builder).</summary>
        private static RiflemanData BuildData()
        {
            var fresh = ScriptableObject.CreateInstance<RiflemanData>();
            var data = AssetDatabase.LoadAssetAtPath<RiflemanData>(DataPath);
            if (!data) {
                AssetDatabase.CreateAsset(fresh, DataPath);
                return fresh;
            }
            EditorUtility.CopySerialized(fresh, data);
            data.name = Path.GetFileNameWithoutExtension(DataPath);
            Object.DestroyImmediate(fresh);
            EditorUtility.SetDirty(data);
            return data;
        }

        private static Material UnlitMaterial(string name, Color color)
        {
            var path = $"{MaterialsDir}/{name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!mat) {
                mat = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.SetColor("_BaseColor", color);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static GameObject BuildOrbPrefab()
        {
            var orbMat = UnlitMaterial("Rifleman Orb", new Color(4f, 1.1f, 0.25f));
            var trailMat = UnlitMaterial("Rifleman Orb Trail", new Color(2.5f, 0.6f, 0.1f));
            var go = new GameObject("Rifleman Orb") { layer = EnemyLayer };
            try {
                go.AddComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Sphere.fbx");
                var renderer = go.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = orbMat;
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                go.transform.localScale = Vector3.one * 0.26f;

                var trail = go.AddComponent<TrailRenderer>();
                trail.sharedMaterial = trailMat;
                trail.time = 0.12f;
                trail.startWidth = 0.2f;
                trail.endWidth = 0f;
                trail.minVertexDistance = 0.05f;
                trail.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

                var light = go.AddComponent<Light>();
                light.type = LightType.Point;
                light.color = new Color(1f, 0.45f, 0.15f);
                light.range = 3f;
                light.intensity = 3f;
                light.shadows = LightShadows.None;

                return PrefabUtility.SaveAsPrefabAsset(go, OrbPrefabPath);
            } finally {
                Object.DestroyImmediate(go);
            }
        }

        // ---------- Prefab ----------

        private static void BuildPrefab(AnimatorController controller, RiflemanData data, GameObject orbPrefab,
            Dictionary<string, AnimationClip> clips, System.Text.StringBuilder log)
        {
            var root = new GameObject("Rifleman") { layer = EnemyLayer };
            try {
                var model = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath), root.transform);
                var modelAnimator = model.GetComponent<Animator>();
                var avatar = modelAnimator ? modelAnimator.avatar : null;
                if (modelAnimator) Object.DestroyImmediate(modelAnimator);
                SetLayer(model, EnemyLayer);

                // Spine proxy bone at the path Kevin Iglesias' clips animate (Rig/B-root/B-spineProxy, relative to the Animator).
                var rig = new GameObject("Rig").transform;
                rig.SetParent(root.transform, false);
                var rigRoot = new GameObject("B-root").transform;
                rigRoot.SetParent(rig, false);
                var proxy = new GameObject("B-spineProxy").transform;
                proxy.SetParent(rigRoot, false);
                proxy.localPosition = ProxyRestPosition;
                proxy.localRotation = Quaternion.Euler(ProxyRestEuler);

                var animator = root.AddComponent<Animator>();
                animator.avatar = avatar;
                animator.runtimeAnimatorController = controller;
                animator.applyRootMotion = false;
                animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;

                var agent = root.AddComponent<NavMeshAgent>();
                agent.radius = 0.4f;
                agent.height = 1.9f;
                agent.speed = data.combatSpeed;
                agent.acceleration = 16f;
                agent.angularSpeed = 0f;
                agent.stoppingDistance = 0.15f;
                agent.obstacleAvoidanceType = ObstacleAvoidanceType.HighQualityObstacleAvoidance;

                var capsule = root.AddComponent<CapsuleCollider>();
                capsule.center = new Vector3(0f, 0.76f, 0f);
                capsule.radius = 0.3f;
                capsule.height = 1.52f;
                var bodyHealth = root.AddComponent<HealthComponent>();
                SetInt(bodyHealth, "maxHealth", data.maxHealth);

                var head = animator.GetBoneTransform(HumanBodyBones.Head);
                var rightHand = animator.GetBoneTransform(HumanBodyBones.RightHand);
                var spine = animator.GetBoneTransform(HumanBodyBones.Spine);
                var chest = animator.GetBoneTransform(HumanBodyBones.UpperChest) ?? animator.GetBoneTransform(HumanBodyBones.Chest);

                var headBox = new GameObject("Head Hitbox") { layer = EnemyLayer };
                headBox.transform.SetParent(head, false);
                headBox.transform.localPosition = head.InverseTransformVector(Vector3.up * 0.09f);
                var box = headBox.AddComponent<BoxCollider>();
                box.size = head.InverseTransformVector(Vector3.one * 0.27f).Abs();
                var headHealth = headBox.AddComponent<HealthComponent>();
                SetInt(headHealth, "maxHealth", 100000);

                var eyes = new GameObject("Eyes").transform;
                eyes.SetParent(head, false);
                eyes.position = head.position + Vector3.up * 0.08f + root.transform.forward * 0.12f;

                var rifleMount = BuildRifle(root, animator, clips, rightHand, out var muzzle, out var grip, out var laser, out var flash, out var charge, log);

                var indicator = new GameObject("Awareness Indicator");
                indicator.transform.SetParent(root.transform, false);
                indicator.transform.localPosition = new Vector3(0f, 2.45f, 0f);
                var textMesh = indicator.AddComponent<TextMesh>();
                textMesh.anchor = TextAnchor.MiddleCenter;
                textMesh.alignment = TextAlignment.Center;
                textMesh.fontSize = 96;
                textMesh.characterSize = 0.045f;
                textMesh.fontStyle = FontStyle.Bold;
                var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                textMesh.font = font;
                indicator.GetComponent<MeshRenderer>().sharedMaterial = font.material;
                indicator.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

                var rifleman = root.AddComponent<Rifleman>();
                SetRef(rifleman, "data", data);
                var perception = Ensure<RiflemanPerception>(root);
                SetRef(perception, "eyes", eyes);
                var weapon = Ensure<RiflemanWeapon>(root);
                SetRef(weapon, "muzzle", muzzle);
                SetRef(weapon, "laser", laser);
                SetRef(weapon, "muzzleFlash", flash);
                SetRef(weapon, "chargeOrb", charge);
                SetRef(weapon, "projectilePrefab", orbPrefab);
                var health = Ensure<RiflemanHealth>(root);
                SetRef(health, "body", bodyHealth);
                SetRef(health, "head", headHealth);

                var spineProxy = proxy.gameObject.AddComponent<RiflemanSpineProxy>();
                SetRef(spineProxy, "proxy", proxy);
                SetRef(spineProxy, "spine", spine);
                SetRef(spineProxy, "chest", chest);
                SetRef(spineProxy, "rifleman", rifleman);

                var anim = Ensure<RiflemanAnimator>(root);
                SetRef(anim, "leftHandGrip", grip);
                SetRef(anim, "spineProxy", spineProxy);
                var indicatorComp = indicator.AddComponent<RiflemanIndicator>();
                SetRef(indicatorComp, "rifleman", rifleman);
                SetRef(indicatorComp, "text", textMesh);

                BuildFeedback(root, rifleman, model);

                PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
                log.AppendLine($"Prefab saved: {PrefabPath} (rifle mount {rifleMount.localPosition:F3} {rifleMount.localEulerAngles:F1}, spine {spine?.name}, chest {chest?.name})");
            } finally {
                Object.DestroyImmediate(root);
            }
        }

        /// <summary>Health bar (with damage chip), stun bar and stun stars above the head.</summary>
        private static void BuildFeedback(GameObject root, Rifleman rifleman, GameObject model)
        {
            var quad = Resources.GetBuiltinResource<Mesh>("Quad.fbx");
            var cube = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
            var back = UnlitMaterial("Rifleman Bar Back", new Color(0.04f, 0.04f, 0.04f));
            var fill = UnlitMaterial("Rifleman Bar Health", new Color(0.95f, 0.15f, 0.1f));
            var chip = UnlitMaterial("Rifleman Bar Chip", new Color(1f, 0.95f, 0.85f));
            var stunMat = UnlitMaterial("Rifleman Bar Stun", new Color(1.4f, 1.1f, 0.15f));
            var starMat = UnlitMaterial("Rifleman Stun Star", new Color(3f, 2.4f, 0.3f));

            Transform Part(string name, Transform parent, Mesh mesh, Material mat, Vector3 position, Vector3 scale, Quaternion rotation = default)
            {
                var go = new GameObject(name) { layer = EnemyLayer };
                go.transform.SetParent(parent, false);
                go.transform.localPosition = position;
                go.transform.localRotation = rotation == default ? Quaternion.identity : rotation;
                go.transform.localScale = scale;
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                var r = go.AddComponent<MeshRenderer>();
                r.sharedMaterial = mat;
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                r.receiveShadows = false;
                return go.transform;
            }

            const float width = 0.9f;
            var bar = new GameObject("Health Bar").transform;
            bar.SetParent(root.transform, false);
            bar.localPosition = new Vector3(0f, 2.15f, 0f);
            Part("Back", bar, quad, back, Vector3.zero, new Vector3(width + 0.05f, 0.11f, 1f));
            var chipFill = Part("Chip", bar, quad, chip, new Vector3(0f, 0f, -0.002f), new Vector3(width, 0.075f, 1f));
            var healthFill = Part("Fill", bar, quad, fill, new Vector3(0f, 0f, -0.004f), new Vector3(width, 0.075f, 1f));

            var stunBar = new GameObject("Stun Bar").transform;
            stunBar.SetParent(root.transform, false);
            stunBar.localPosition = new Vector3(0f, 2.04f, 0f);
            Part("Back", stunBar, quad, back, Vector3.zero, new Vector3(width + 0.05f, 0.07f, 1f));
            var stunFill = Part("Fill", stunBar, quad, stunMat, new Vector3(0f, 0f, -0.004f), new Vector3(width, 0.04f, 1f));

            var stars = new GameObject("Stun Stars").transform;
            stars.SetParent(root.transform, false);
            stars.localPosition = new Vector3(0f, 1.9f, 0f);
            for (var i = 0; i < 4; i++) {
                var angle = i * Mathf.PI * 0.5f;
                Part($"Star {i}", stars, cube, starMat, new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * 0.32f, Vector3.one * 0.09f,
                    Quaternion.Euler(45f, 45f, 0f));
            }

            var feedback = root.AddComponent<RiflemanFeedback>();
            SetRef(feedback, "rifleman", rifleman);
            SetRef(feedback, "bar", bar);
            SetRef(feedback, "healthFill", healthFill);
            SetRef(feedback, "chipFill", chipFill);
            SetRef(feedback, "stunBar", stunBar);
            SetRef(feedback, "stunFill", stunFill);
            SetRef(feedback, "stars", stars);
            var so = new SerializedObject(feedback);
            var renderers = so.FindProperty("bodyRenderers");
            var bodies = model.GetComponentsInChildren<SkinnedMeshRenderer>();
            renderers.arraySize = bodies.Length;
            for (var i = 0; i < bodies.Length; i++) renderers.GetArrayElementAtIndex(i).objectReferenceValue = bodies[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>
        /// Parents the rifle to the right hand, oriented from the aim pose: barrel along the right-to-left-hand line, top towards world up.
        /// Adds muzzle, left-hand grip, telegraph laser, charge orb and muzzle flash.
        /// </summary>
        private static Transform BuildRifle(GameObject root, Animator animator, Dictionary<string, AnimationClip> clips, Transform rightHand,
            out Transform muzzle, out Transform grip, out LineRenderer laser, out Light flash, out Transform charge, System.Text.StringBuilder log)
        {
            var mount = new GameObject("Rifle Mount").transform;
            mount.SetParent(rightHand, false);

            var aim = Get(clips, "Aim");
            var leftHand = animator.GetBoneTransform(HumanBodyBones.LeftHand);
            var leftMiddle = animator.GetBoneTransform(HumanBodyBones.LeftMiddleProximal);
            var rightMiddle = animator.GetBoneTransform(HumanBodyBones.RightMiddleProximal);
            var gripDistance = 0.4f;
            if (aim) {
                AnimationMode.StartAnimationMode();
                try {
                    AnimationMode.BeginSampling();
                    AnimationMode.SampleAnimationClip(root, aim, 0f);
                    AnimationMode.EndSampling();
                    var rightPalm = rightMiddle ? Vector3.Lerp(rightHand.position, rightMiddle.position, 0.6f) : rightHand.position;
                    var leftPalm = leftMiddle ? Vector3.Lerp(leftHand.position, leftMiddle.position, 0.6f) : leftHand.position;
                    // The aim clip points the rifle straight ahead of the character; the hands sit along it.
                    var handLine = (leftPalm - rightPalm).normalized;
                    var forward = Vector3.Slerp(root.transform.forward, handLine, 0.15f).normalized;
                    gripDistance = Vector3.Dot(leftPalm - rightPalm, forward);
                    var up = Vector3.ProjectOnPlane(Vector3.up, forward).normalized;
                    var rotation = Quaternion.LookRotation(forward, up);
                    var position = rightPalm - rotation * new Vector3(0f, RifleGripY, RifleGripZ);
                    mount.SetPositionAndRotation(position, rotation);
                    log.AppendLine($"  aim pose: hands {gripDistance:F2}m apart, barrel dir {forward:F2}");
                } finally {
                    AnimationMode.StopAnimationMode();
                }
            }

            var rifle = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(RiflePath), mount);
            rifle.transform.localPosition = Vector3.zero;
            rifle.transform.localRotation = Quaternion.identity;
            SetLayer(rifle, EnemyLayer);
            foreach (var col in rifle.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(col);

            muzzle = new GameObject("Muzzle").transform;
            muzzle.SetParent(mount, false);
            muzzle.localPosition = new Vector3(0f, RifleMuzzleY, RifleMuzzleZ + 0.05f);

            grip = new GameObject("Left Hand Grip").transform;
            grip.SetParent(mount, false);
            grip.localPosition = new Vector3(0f, RifleGripY, RifleGripZ + Mathf.Clamp(gripDistance, 0.25f, 0.55f));
            grip.localRotation = Quaternion.Euler(0f, 0f, 90f);

            laser = muzzle.gameObject.AddComponent<LineRenderer>();
            laser.sharedMaterial = UnlitMaterial("Rifleman Laser", new Color(2f, 0.25f, 0.1f));
            laser.positionCount = 2;
            laser.useWorldSpace = true;
            laser.startWidth = 0.015f;
            laser.endWidth = 0.015f;
            laser.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            laser.enabled = false;

            var chargeGo = new GameObject("Charge Orb") { layer = EnemyLayer };
            chargeGo.transform.SetParent(muzzle, false);
            chargeGo.AddComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Sphere.fbx");
            var chargeRenderer = chargeGo.AddComponent<MeshRenderer>();
            chargeRenderer.sharedMaterial = UnlitMaterial("Rifleman Orb", new Color(4f, 1.1f, 0.25f));
            chargeRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            chargeGo.SetActive(false);
            charge = chargeGo.transform;

            var flashGo = new GameObject("Muzzle Flash");
            flashGo.transform.SetParent(muzzle, false);
            flash = flashGo.AddComponent<Light>();
            flash.type = LightType.Point;
            flash.color = new Color(1f, 0.5f, 0.2f);
            flash.range = 4f;
            flash.intensity = 6f;
            flash.shadows = LightShadows.None;
            flash.enabled = false;
            return mount;
        }

        // ---------- Utilities ----------

        private static Vector3 Abs(this Vector3 v) => new(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));

        private static T Ensure<T>(GameObject go) where T : Component => go.GetComponent<T>() ?? go.AddComponent<T>();

        private static void SetLayer(GameObject go, int layer)
        {
            foreach (var t in go.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = layer;
        }

        private static void SetRef(Object target, string field, Object value)
        {
            var so = new SerializedObject(target);
            var prop = so.FindProperty(field);
            if (prop == null) {
                Debug.LogError($"Field {field} not found on {target.GetType().Name}");
                return;
            }
            prop.objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetInt(Object target, string field, int value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(field).intValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}

