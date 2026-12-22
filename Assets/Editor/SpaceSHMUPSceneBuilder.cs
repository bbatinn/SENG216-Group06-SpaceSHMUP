#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Builds the complete Space SHMUP (Chapters 31 & 32) scene, URP-upgraded textbook materials,
/// official 3D ship/weapon prefabs, physics layers/collision matrix, HUD, and build settings.
/// </summary>
public static class SpaceSHMUPSceneBuilder
{
    private const int LAYER_HERO = 8;
    private const int LAYER_PROJ_HERO = 9;
    private const int LAYER_ENEMY = 10;
    private const int LAYER_PROJ_ENEMY = 11;
    private const int LAYER_POWERUP = 12;

    private const string PB_ROOT = "Assets/Assets by Peter Burroughs";

    [MenuItem("Space SHMUP/Build Complete Project")]
    public static void BuildAll()
    {
        EnsureFolders();
        SetupLayersAndPhysics();

        // Remove duplicate starter scene if imported from starter kit
        if (File.Exists("Assets/__Scene_0.unity"))
        {
            AssetDatabase.DeleteAsset("Assets/__Scene_0.unity");
        }

        // Upgrade all imported Peter Burroughs materials to URP Lit so nothing renders pink in Unity 6 URP
        UpgradePeterBurroughsMaterialsToURP();

        // Load official textbook textures (with procedural fallback if missing)
        Texture2D shieldTex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/_Materials/Shields.psd");
        if (shieldTex == null) shieldTex = CreateShieldTexture("Assets/Textures/ShieldTex.png");

        Texture2D starfieldTex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/_Materials/Space.png");
        if (starfieldTex == null) starfieldTex = CreateStarfieldTexture("Assets/Textures/StarfieldTex.png");

        Texture2D powerUpTex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/_Materials/PowerUp.psd");

        // Create URP materials for Shield, Starfield, Projectile, PowerUp, Collar
        Material matShield = CreateTransparentUnlitMaterial("Assets/Materials/Mat_Shield.mat", new Color(0.25f, 0.8f, 1.0f, 0.55f), shieldTex);
        matShield.SetTextureScale("_BaseMap", new Vector2(0.2f, 1f));
        EditorUtility.SetDirty(matShield);

        Material matStarfield = CreateUnlitMaterial("Assets/Materials/Mat_Starfield.mat", Color.white, starfieldTex);
        Material matProjHero = CreateUnlitMaterial("Assets/Materials/Mat_ProjectileHero.mat", new Color(1f, 0.95f, 0.3f), null);
        Material matPowerUp = CreateTransparentUnlitMaterial("Assets/Materials/Mat_PowerUp.mat", new Color(0.3f, 1f, 0.4f, 0.9f), powerUpTex);
        Material matCollar = CreateLitMaterial("Assets/Materials/Mat_WeaponCollar.mat", Color.white, 0.2f, 0.6f);

        // Load official textbook weapon models
        GameObject modelBlaster = AssetDatabase.LoadAssetAtPath<GameObject>($"{PB_ROOT}/Models/weapon_Blaster.fbx");
        GameObject modelSpread = AssetDatabase.LoadAssetAtPath<GameObject>($"{PB_ROOT}/Models/weapon_SpreadShot.fbx");
        GameObject modelPhaser = AssetDatabase.LoadAssetAtPath<GameObject>($"{PB_ROOT}/Models/weapon_Phaser.fbx");

        // Create Prefabs using official textbook 3D ship models
        GameObject prefabProjHero = CreateProjectileHeroPrefab(matProjHero);
        GameObject prefabPowerUp = CreatePowerUpPrefab(matPowerUp);
        GameObject prefabEnemy0 = CreateEnemy0Prefab();
        GameObject prefabEnemy1 = CreateEnemy1Prefab();
        GameObject prefabEnemy2 = CreateEnemy2Prefab();
        GameObject prefabEnemy3 = CreateEnemy3Prefab();
        GameObject prefabEnemy4 = CreateEnemy4Prefab();

        // Build _Scene_0
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Main Camera
        GameObject camGO = new GameObject("_MainCamera");
        camGO.tag = "MainCamera";
        camGO.transform.position = new Vector3(0f, 0f, -10f);
        Camera cam = camGO.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 40f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;
        cam.nearClipPlane = 0.3f;
        cam.farClipPlane = 100f;
        camGO.AddComponent<AudioListener>();

        BoundsCheck camBounds = camGO.AddComponent<BoundsCheck>();
        camBounds.boundsType = BoundsCheck.eType.center;
        camBounds.radius = 1f;
        camBounds.keepOnScreen = false;

        camGO.AddComponent<SoundFX>();

        Main mainComp = camGO.AddComponent<Main>();
        mainComp.spawnEnemies = true;
        mainComp.prefabEnemies = new GameObject[]
        {
            prefabEnemy0, prefabEnemy1, prefabEnemy2, prefabEnemy3, prefabEnemy4
        };
        mainComp.enemySpawnPerSecond = 0.5f;
        mainComp.enemyInsetDefault = 1.5f;
        mainComp.gameRestartDelay = 2f;
        mainComp.prefabPowerUp = prefabPowerUp;
        mainComp.weaponDefinitions = new WeaponDefinition[]
        {
            new WeaponDefinition
            {
                type = eWeaponType.none,
                letter = "",
                powerUpColor = Color.gray,
                projectilePrefab = prefabProjHero,
                projectileColor = Color.white,
                damageOnHit = 0f,
                delayBetweenShots = 0f,
                velocity = 0f
            },
            new WeaponDefinition
            {
                type = eWeaponType.blaster,
                letter = "B",
                powerUpColor = new Color(0.25f, 0.85f, 1f),
                weaponModelPrefab = modelBlaster,
                projectilePrefab = prefabProjHero,
                projectileColor = new Color(1f, 0.95f, 0.3f),
                damageOnHit = 1f,
                delayBetweenShots = 0.2f,
                velocity = 50f
            },
            new WeaponDefinition
            {
                type = eWeaponType.spread,
                letter = "S",
                powerUpColor = new Color(0.35f, 1f, 0.45f),
                weaponModelPrefab = modelSpread,
                projectilePrefab = prefabProjHero,
                projectileColor = new Color(0.35f, 1f, 0.55f),
                damageOnHit = 1f,
                delayBetweenShots = 0.35f,
                velocity = 50f
            },
            new WeaponDefinition
            {
                type = eWeaponType.phaser,
                letter = "P",
                powerUpColor = new Color(0.95f, 0.35f, 1f),
                weaponModelPrefab = modelPhaser,
                projectilePrefab = prefabProjHero,
                projectileColor = new Color(1f, 0.45f, 1f),
                damageOnHit = 1.5f,
                delayBetweenShots = 0.28f,
                velocity = 45f
            },
            new WeaponDefinition
            {
                type = eWeaponType.shield,
                letter = "O",
                powerUpColor = new Color(0.25f, 0.55f, 1f),
                projectilePrefab = prefabProjHero,
                projectileColor = Color.cyan,
                damageOnHit = 0f,
                delayBetweenShots = 0f,
                velocity = 0f
            }
        };
        mainComp.powerUpFrequency = new eWeaponType[]
        {
            eWeaponType.blaster, eWeaponType.blaster,
            eWeaponType.spread,  eWeaponType.spread,
            eWeaponType.phaser,  eWeaponType.shield
        };

        // Directional Light (illuminates 3D ship models cleanly)
        GameObject lightGO = new GameObject("Directional Light");
        Light light = lightGO.AddComponent<Light>();
        light.type = LightType.Directional;
        light.color = Color.white;
        light.intensity = 1.6f;
        lightGO.transform.rotation = Quaternion.Euler(25f, -20f, 0f);

        // Hero Ship (using official heroShip.fbx)
        GameObject heroGO = CreateHeroInScene(matShield, matCollar, prefabProjHero);

        // Parallax Starfield (using official Space.png)
        CreateParallaxStarfield(heroGO.transform, matStarfield);

        // HUD Canvas
        CreateHUD();

        // Save scene & set Build Settings
        string scenePath = "Assets/_Scene_0.unity";
        EditorSceneManager.SaveScene(scene, scenePath);
        EditorBuildSettings.scenes = new EditorBuildSettingsScene[]
        {
            new EditorBuildSettingsScene(scenePath, true)
        };

        // Player settings polish for Windows standalone build
        PlayerSettings.companyName = "Cankaya_SENG216_Group06";
        PlayerSettings.productName = "SpaceSHMUP";
        PlayerSettings.defaultScreenWidth = 960;
        PlayerSettings.defaultScreenHeight = 1080;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.resizableWindow = true;

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("SpaceSHMUPSceneBuilder: Successfully built _Scene_0 with official textbook 3D models and URP materials!");
    }

    private static void UpgradePeterBurroughsMaterialsToURP()
    {
        Shader urpLit = FindURPShader(false);
        string matDir = $"{PB_ROOT}/Materials";
        if (!AssetDatabase.IsValidFolder(matDir)) return;

        string[] matGuids = AssetDatabase.FindAssets("t:Material", new[] { matDir });
        foreach (string guid in matGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null) continue;

            Texture mainTex = null;
            if (mat.HasProperty("_MainTex")) mainTex = mat.GetTexture("_MainTex");
            if (mainTex == null && mat.HasProperty("_BaseMap")) mainTex = mat.GetTexture("_BaseMap");

            // Fallback: match texture by filename if material lost reference
            if (mainTex == null)
            {
                string matName = Path.GetFileNameWithoutExtension(path);
                string texPath = $"{PB_ROOT}/Textures/{matName}_Color.png";
                mainTex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
            }

            Color baseCol = Color.white;
            if (mat.HasProperty("_Color")) baseCol = mat.GetColor("_Color");
            else if (mat.HasProperty("_BaseColor")) baseCol = mat.GetColor("_BaseColor");

            mat.shader = urpLit;
            if (mainTex != null && mat.HasProperty("_BaseMap"))
            {
                mat.SetTexture("_BaseMap", mainTex);
            }
            if (mat.HasProperty("_BaseColor"))
            {
                mat.SetColor("_BaseColor", baseCol);
            }
            if (mat.HasProperty("_Smoothness"))
            {
                mat.SetFloat("_Smoothness", 0.55f);
            }
            EditorUtility.SetDirty(mat);
        }
        AssetDatabase.SaveAssets();
    }

    private static void EnsureFolders()
    {
        string[] folders = { "Assets/Materials", "Assets/Prefabs", "Assets/Textures" };
        foreach (string f in folders)
        {
            if (!AssetDatabase.IsValidFolder(f))
            {
                string parent = Path.GetDirectoryName(f).Replace("\\", "/");
                string leaf = Path.GetFileName(f);
                AssetDatabase.CreateFolder(parent, leaf);
            }
        }
    }

    private static void SetupLayersAndPhysics()
    {
        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty layersProp = tagManager.FindProperty("layers");

        SetLayerName(layersProp, LAYER_HERO, "Hero");
        SetLayerName(layersProp, LAYER_PROJ_HERO, "ProjectileHero");
        SetLayerName(layersProp, LAYER_ENEMY, "Enemy");
        SetLayerName(layersProp, LAYER_PROJ_ENEMY, "ProjectileEnemy");
        SetLayerName(layersProp, LAYER_POWERUP, "PowerUp");

        tagManager.ApplyModifiedProperties();

        int[] gameLayers = { LAYER_HERO, LAYER_PROJ_HERO, LAYER_ENEMY, LAYER_PROJ_ENEMY, LAYER_POWERUP };
        foreach (int a in gameLayers)
        {
            foreach (int b in gameLayers)
            {
                Physics.IgnoreLayerCollision(a, b, true);
            }
        }

        Physics.IgnoreLayerCollision(LAYER_HERO, LAYER_ENEMY, false);
        Physics.IgnoreLayerCollision(LAYER_HERO, LAYER_PROJ_ENEMY, false);
        Physics.IgnoreLayerCollision(LAYER_HERO, LAYER_POWERUP, false);
        Physics.IgnoreLayerCollision(LAYER_PROJ_HERO, LAYER_ENEMY, false);
    }

    private static void SetLayerName(SerializedProperty layersProp, int index, string name)
    {
        SerializedProperty sp = layersProp.GetArrayElementAtIndex(index);
        if (sp != null) sp.stringValue = name;
    }

    private static void SetLayerRecursively(GameObject go, int layer)
    {
        go.layer = layer;
        foreach (Transform child in go.transform)
        {
            SetLayerRecursively(child.gameObject, layer);
        }
    }

    private static Shader FindURPShader(bool unlit)
    {
        string preferred = unlit ? "Universal Render Pipeline/Unlit" : "Universal Render Pipeline/Lit";
        Shader s = Shader.Find(preferred);
        if (s != null) return s;
        return Shader.Find(unlit ? "Unlit/Color" : "Standard");
    }

    private static Material CreateLitMaterial(string assetPath, Color color, float metallic, float smoothness)
    {
        Material mat = new Material(FindURPShader(false));
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
        if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
        if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);
        if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
        SaveOrOverwriteAsset(mat, assetPath);
        return AssetDatabase.LoadAssetAtPath<Material>(assetPath);
    }

    private static Material CreateUnlitMaterial(string assetPath, Color color, Texture2D tex)
    {
        Material mat = new Material(FindURPShader(true));
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
        if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
        if (tex != null)
        {
            if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", tex);
            mat.mainTexture = tex;
        }
        SaveOrOverwriteAsset(mat, assetPath);
        return AssetDatabase.LoadAssetAtPath<Material>(assetPath);
    }

    private static Material CreateTransparentUnlitMaterial(string assetPath, Color color, Texture2D tex)
    {
        Material mat = new Material(FindURPShader(true));
        if (mat.HasProperty("_Surface")) mat.SetFloat("_Surface", 1f);
        if (mat.HasProperty("_Blend")) mat.SetFloat("_Blend", 0f);
        if (mat.HasProperty("_SrcBlend")) mat.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
        if (mat.HasProperty("_DstBlend")) mat.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        if (mat.HasProperty("_ZWrite")) mat.SetFloat("_ZWrite", 0f);
        mat.SetOverrideTag("RenderType", "Transparent");
        mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;

        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
        if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
        if (tex != null)
        {
            if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", tex);
            mat.mainTexture = tex;
        }
        SaveOrOverwriteAsset(mat, assetPath);
        return AssetDatabase.LoadAssetAtPath<Material>(assetPath);
    }

    private static void SaveOrOverwriteAsset(Object obj, string assetPath)
    {
        if (File.Exists(assetPath))
        {
            AssetDatabase.DeleteAsset(assetPath);
        }
        AssetDatabase.CreateAsset(obj, assetPath);
    }

    private static Texture2D CreateShieldTexture(string assetPath)
    {
        int w = 512;
        int h = 128;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        Color[] pixels = new Color[w * h];
        int cellW = w / 5;
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                int cell = Mathf.Clamp(x / cellW, 0, 4);
                float u = ((x % cellW) / (float)cellW) * 2f - 1f;
                float v = (y / (float)h) * 2f - 1f;
                float dist = Mathf.Sqrt(u * u + v * v);
                float alpha = 0f;
                if (cell > 0 && dist <= 0.95f)
                {
                    float ring = Mathf.Abs(Mathf.Sin(dist * Mathf.PI * cell * 3.5f));
                    float edge = Mathf.Clamp01((dist - 0.55f) * 2.2f);
                    alpha = Mathf.Clamp01(edge * 0.7f + (1f - ring) * 0.25f) * (0.4f + 0.15f * cell);
                }
                pixels[y * w + x] = new Color(1f, 1f, 1f, alpha);
            }
        }
        tex.SetPixels(pixels);
        tex.Apply();
        File.WriteAllBytes(assetPath, tex.EncodeToPNG());
        AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
        return AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
    }

    private static Texture2D CreateStarfieldTexture(string assetPath)
    {
        int size = 512;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color[] pixels = new Color[size * size];
        Color bg = new Color(0.015f, 0.02f, 0.05f, 1f);
        for (int i = 0; i < pixels.Length; i++) pixels[i] = bg;
        System.Random rng = new System.Random(216);
        for (int i = 0; i < 420; i++)
        {
            int sx = rng.Next(0, size);
            int sy = rng.Next(0, size);
            float b = 0.45f + (float)rng.NextDouble() * 0.55f;
            pixels[sy * size + sx] = new Color(b * 0.9f, b * 0.95f, b, 1f);
        }
        tex.SetPixels(pixels);
        tex.Apply();
        File.WriteAllBytes(assetPath, tex.EncodeToPNG());
        AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
        return AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
    }

    private static GameObject AttachModelWithCollider(GameObject root, string modelAssetPath, Vector3 localRotEuler, float scale, bool addBoxCollider)
    {
        GameObject modelPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(modelAssetPath);
        if (modelPrefab == null)
        {
            Debug.LogWarning("Missing model asset: " + modelAssetPath);
            GameObject fallback = GameObject.CreatePrimitive(PrimitiveType.Cube);
            fallback.transform.SetParent(root.transform, false);
            return fallback;
        }

        GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(modelPrefab);
        inst.transform.SetParent(root.transform, false);
        inst.transform.localPosition = Vector3.zero;
        inst.transform.localRotation = Quaternion.Euler(localRotEuler);
        inst.transform.localScale = Vector3.one * scale;

        // Remove any colliders inside the imported FBX so we control collisions cleanly
        foreach (Collider c in inst.GetComponentsInChildren<Collider>())
        {
            Object.DestroyImmediate(c);
        }

        if (addBoxCollider)
        {
            Bounds combined = new Bounds(root.transform.position, Vector3.zero);
            bool hasBounds = false;
            foreach (Renderer r in inst.GetComponentsInChildren<Renderer>())
            {
                if (!hasBounds)
                {
                    combined = r.bounds;
                    hasBounds = true;
                }
                else
                {
                    combined.Encapsulate(r.bounds);
                }
            }
            BoxCollider bc = root.AddComponent<BoxCollider>();
            if (hasBounds)
            {
                bc.center = root.transform.InverseTransformPoint(combined.center);
                bc.size = new Vector3(
                    Mathf.Max(2f, combined.size.x),
                    Mathf.Max(2f, combined.size.y),
                    Mathf.Max(2f, combined.size.z)
                );
            }
            else
            {
                bc.size = new Vector3(3f, 3f, 2f);
            }
        }

        return inst;
    }

    private static GameObject CreateProjectileHeroPrefab(Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = "ProjectileHero";
        go.transform.localScale = new Vector3(0.35f, 1.3f, 0.35f);
        go.GetComponent<Renderer>().sharedMaterial = mat;

        Rigidbody rb = go.AddComponent<Rigidbody>();
        rb.useGravity = false;
        rb.isKinematic = false;
        rb.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotation;

        BoundsCheck bc = go.AddComponent<BoundsCheck>();
        bc.boundsType = BoundsCheck.eType.outset;
        bc.radius = 1f;
        bc.keepOnScreen = false;

        go.AddComponent<ProjectileHero>();
        SetLayerRecursively(go, LAYER_PROJ_HERO);

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, "Assets/Prefabs/ProjectileHero.prefab");
        Object.DestroyImmediate(go);
        return prefab;
    }

    private static GameObject CreatePowerUpPrefab(Material mat)
    {
        GameObject go = new GameObject("PowerUp");
        BoxCollider bcCol = go.AddComponent<BoxCollider>();
        bcCol.size = new Vector3(2.2f, 2.2f, 2.2f);

        Rigidbody rb = go.AddComponent<Rigidbody>();
        rb.useGravity = false;
        rb.isKinematic = false;
        rb.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotation;

        BoundsCheck bc = go.AddComponent<BoundsCheck>();
        bc.boundsType = BoundsCheck.eType.outset;
        bc.radius = 2f;
        bc.keepOnScreen = false;

        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = "Cube";
        cube.transform.SetParent(go.transform, false);
        cube.transform.localScale = new Vector3(2f, 2f, 2f);
        Object.DestroyImmediate(cube.GetComponent<Collider>());
        cube.GetComponent<Renderer>().sharedMaterial = mat;

        GameObject letterGO = new GameObject("Letter");
        letterGO.transform.SetParent(go.transform, false);
        letterGO.transform.localPosition = new Vector3(0f, 0f, -1.2f);
        TextMesh tm = letterGO.AddComponent<TextMesh>();
        tm.text = "B";
        tm.fontSize = 48;
        tm.characterSize = 0.25f;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.alignment = TextAlignment.Center;
        tm.color = Color.white;
        tm.fontStyle = FontStyle.Bold;

        go.AddComponent<PowerUp>();
        SetLayerRecursively(go, LAYER_POWERUP);

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, "Assets/Prefabs/PowerUp.prefab");
        Object.DestroyImmediate(go);
        return prefab;
    }

    private static void AddEnemyPhysicsAndBounds(GameObject root, float radius)
    {
        Rigidbody rb = root.AddComponent<Rigidbody>();
        rb.useGravity = false;
        rb.isKinematic = true;

        BoundsCheck bc = root.AddComponent<BoundsCheck>();
        bc.boundsType = BoundsCheck.eType.outset;
        bc.radius = radius;
        bc.keepOnScreen = false;
    }

    private static GameObject CreateEnemy0Prefab()
    {
        GameObject go = new GameObject("Enemy_0");
        AttachModelWithCollider(go, $"{PB_ROOT}/Models/enemy0.fbx", new Vector3(90f, 180f, 0f), 0.015f, true);

        AddEnemyPhysicsAndBounds(go, 3.0f);
        Enemy e = go.AddComponent<Enemy>();
        e.speed = 10f;
        e.health = 3f;
        e.score = 100;
        e.powerUpDropChance = 0.25f;
        go.AddComponent<BlinkColorOnHit>();

        SetLayerRecursively(go, LAYER_ENEMY);
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, "Assets/Prefabs/Enemy_0.prefab");
        Object.DestroyImmediate(go);
        return prefab;
    }

    private static GameObject CreateEnemy1Prefab()
    {
        GameObject go = new GameObject("Enemy_1");
        AttachModelWithCollider(go, $"{PB_ROOT}/Models/enemy1.fbx", new Vector3(90f, 180f, 0f), 0.015f, true);

        AddEnemyPhysicsAndBounds(go, 3.2f);
        Enemy_1 e = go.AddComponent<Enemy_1>();
        e.speed = 10f;
        e.health = 4f;
        e.score = 150;
        e.waveFrequency = 2f;
        e.waveWidth = 4f;
        e.waveRotY = 45f;
        e.powerUpDropChance = 0.35f;
        go.AddComponent<BlinkColorOnHit>();

        SetLayerRecursively(go, LAYER_ENEMY);
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, "Assets/Prefabs/Enemy_1.prefab");
        Object.DestroyImmediate(go);
        return prefab;
    }

    private static GameObject CreateEnemy2Prefab()
    {
        GameObject go = new GameObject("Enemy_2");
        AttachModelWithCollider(go, $"{PB_ROOT}/Models/enemy2.fbx", new Vector3(90f, 180f, 0f), 0.015f, true);

        AddEnemyPhysicsAndBounds(go, 3.2f);
        Enemy_2 e = go.AddComponent<Enemy_2>();
        e.speed = 10f;
        e.health = 5f;
        e.score = 200;
        e.lifeTime = 10f;
        e.sinEccentricity = 0.6f;
        e.powerUpDropChance = 0.45f;
        go.AddComponent<BlinkColorOnHit>();

        SetLayerRecursively(go, LAYER_ENEMY);
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, "Assets/Prefabs/Enemy_2.prefab");
        Object.DestroyImmediate(go);
        return prefab;
    }

    private static GameObject CreateEnemy3Prefab()
    {
        GameObject go = new GameObject("Enemy_3");
        AttachModelWithCollider(go, $"{PB_ROOT}/Models/enemy3.fbx", new Vector3(90f, 180f, 0f), 0.015f, true);

        AddEnemyPhysicsAndBounds(go, 3.5f);
        Enemy_3 e = go.AddComponent<Enemy_3>();
        e.speed = 10f;
        e.health = 6f;
        e.score = 250;
        e.lifeTime = 5f;
        e.midpointYRange = new Vector2(1.5f, 3f);
        e.powerUpDropChance = 0.55f;
        go.AddComponent<BlinkColorOnHit>();

        SetLayerRecursively(go, LAYER_ENEMY);
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, "Assets/Prefabs/Enemy_3.prefab");
        Object.DestroyImmediate(go);
        return prefab;
    }

    private static GameObject CreateEnemy4Prefab()
    {
        GameObject go = new GameObject("Enemy_4");
        GameObject modelInst = AttachModelWithCollider(go, $"{PB_ROOT}/Models/enemy4.fbx", new Vector3(90f, 180f, 0f), 0.02f, true);

        // Add EnemyShield on child mesh sub-parts if Enemy_4 FBX has multiple renderers,
        // or attach clean shield plates matching Chapter 32's multi-part destructible shield hierarchy
        MeshRenderer[] renderers = modelInst.GetComponentsInChildren<MeshRenderer>();
        if (renderers.Length > 1)
        {
            foreach (MeshRenderer mr in renderers)
            {
                if (mr.gameObject.GetComponent<Collider>() == null)
                {
                    mr.gameObject.AddComponent<BoxCollider>();
                }
                EnemyShield es = mr.gameObject.AddComponent<EnemyShield>();
                es.health = 4f;
            }
        }
        else
        {
            Material matShieldPart = CreateLitMaterial("Assets/Materials/Mat_Enemy4Shield.mat", new Color(0.25f, 0.85f, 0.95f), 0.3f, 0.8f);
            CreateEnemy4ShieldPart(go.transform, "Shield_Left", new Vector3(-3.0f, 0f, 0f), new Vector3(1.4f, 2.8f, 1.4f), matShieldPart, 4f);
            CreateEnemy4ShieldPart(go.transform, "Shield_Right", new Vector3(3.0f, 0f, 0f), new Vector3(1.4f, 2.8f, 1.4f), matShieldPart, 4f);
            CreateEnemy4ShieldPart(go.transform, "Shield_Front", new Vector3(0f, -2.6f, 0f), new Vector3(3.6f, 1.2f, 1.4f), matShieldPart, 5f);
        }

        AddEnemyPhysicsAndBounds(go, 4.5f);

        EnemyShield rootShield = go.AddComponent<EnemyShield>();
        rootShield.health = 6f;

        Enemy_4 e = go.AddComponent<Enemy_4>();
        e.speed = 10f;
        e.health = 10f;
        e.score = 500;
        e.duration = 4f;
        e.powerUpDropChance = 1.0f;

        SetLayerRecursively(go, LAYER_ENEMY);
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, "Assets/Prefabs/Enemy_4.prefab");
        Object.DestroyImmediate(go);
        return prefab;
    }

    private static void CreateEnemy4ShieldPart(Transform parent, string name, Vector3 localPos, Vector3 localScale, Material mat, float hp)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPos;
        part.transform.localScale = localScale;
        part.GetComponent<Renderer>().sharedMaterial = mat;

        EnemyShield es = part.AddComponent<EnemyShield>();
        es.health = hp;
    }

    private static GameObject CreateHeroInScene(
        Material matShield,
        Material matCollar,
        GameObject prefabProjHero)
    {
        GameObject heroGO = new GameObject("_Hero");
        heroGO.transform.position = Vector3.zero;

        Rigidbody rb = heroGO.AddComponent<Rigidbody>();
        rb.useGravity = false;
        rb.isKinematic = true;

        SphereCollider triggerCol = heroGO.AddComponent<SphereCollider>();
        triggerCol.isTrigger = true;
        triggerCol.radius = 2.6f;

        BoundsCheck bc = heroGO.AddComponent<BoundsCheck>();
        bc.boundsType = BoundsCheck.eType.inset;
        bc.radius = 3.5f;
        bc.keepOnScreen = true;

        Hero hero = heroGO.AddComponent<Hero>();
        hero.speed = 30f;
        hero.rollMult = -45f;
        hero.pitchMult = 30f;
        hero.projectilePrefab = prefabProjHero;
        hero.projectileSpeed = 40f;

        // Official textbook Hero ship 3D model
        AttachModelWithCollider(heroGO, $"{PB_ROOT}/Models/heroShip.fbx", new Vector3(-90f, 0f, 0f), 0.015f, false);

        // Shield Sphere with official Shields.psd texture
        GameObject shieldGO = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        shieldGO.name = "Shield";
        shieldGO.transform.SetParent(heroGO.transform, false);
        shieldGO.transform.localScale = new Vector3(7.0f, 7.0f, 7.0f);
        Object.DestroyImmediate(shieldGO.GetComponent<Collider>());
        shieldGO.GetComponent<Renderer>().sharedMaterial = matShield;
        shieldGO.AddComponent<Shield>();

        // 5 Weapon Slots (Chapter 32)
        Vector3[] slotOffsets = new Vector3[]
        {
            new Vector3(0f, 1.8f, 0f),
            new Vector3(-1.4f, 0.5f, 0f),
            new Vector3(1.4f, 0.5f, 0f),
            new Vector3(-2.3f, -0.2f, 0f),
            new Vector3(2.3f, -0.2f, 0f)
        };

        Weapon[] weapons = new Weapon[slotOffsets.Length];
        for (int i = 0; i < slotOffsets.Length; i++)
        {
            GameObject wGO = new GameObject($"Weapon_{i}");
            wGO.transform.SetParent(heroGO.transform, false);
            wGO.transform.localPosition = slotOffsets[i];

            GameObject collar = GameObject.CreatePrimitive(PrimitiveType.Cube);
            collar.name = "Collar";
            collar.transform.SetParent(wGO.transform, false);
            collar.transform.localScale = new Vector3(0.4f, 0.6f, 0.4f);
            Object.DestroyImmediate(collar.GetComponent<Collider>());
            collar.GetComponent<Renderer>().sharedMaterial = matCollar;

            GameObject shotPt = new GameObject("ShotPoint");
            shotPt.transform.SetParent(wGO.transform, false);
            shotPt.transform.localPosition = new Vector3(0f, 0.8f, 0f);

            weapons[i] = wGO.AddComponent<Weapon>();
        }
        hero.weapons = weapons;

        SetLayerRecursively(heroGO, LAYER_HERO);
        return heroGO;
    }

    private static void CreateParallaxStarfield(Transform heroTrans, Material matStarfield)
    {
        GameObject starfieldRoot = new GameObject("Starfield");
        Parallax parallax = starfieldRoot.AddComponent<Parallax>();
        parallax.playerTrans = heroTrans;
        parallax.scrollSpeed = -24f;
        parallax.motionMult = 0.25f;

        Transform[] panels = new Transform[2];
        for (int i = 0; i < 2; i++)
        {
            GameObject panel = GameObject.CreatePrimitive(PrimitiveType.Quad);
            panel.name = $"StarfieldBG_{i}";
            panel.transform.SetParent(starfieldRoot.transform, false);
            panel.transform.position = new Vector3(0f, i * 160f, 12f);
            panel.transform.localScale = new Vector3(160f, 160f, 1f);
            Object.DestroyImmediate(panel.GetComponent<Collider>());
            panel.GetComponent<Renderer>().sharedMaterial = matStarfield;
            panels[i] = panel.transform;
        }
        parallax.panels = panels;
    }

    private static void CreateHUD()
    {
        GameObject canvasGO = new GameObject("HUDCanvas");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(960f, 1080f);
        canvasGO.AddComponent<GraphicRaycaster>();

        Font builtinFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        Text scoreText = CreateUIText(canvasGO.transform, "ScoreText", builtinFont, 28, TextAnchor.UpperLeft,
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -20f), new Vector2(400f, 90f),
            new Color(0.95f, 0.98f, 1f));
        scoreText.text = "SCORE: 0\nHIGH:  0";

        Text statusText = CreateUIText(canvasGO.transform, "StatusText", builtinFont, 26, TextAnchor.UpperRight,
            new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-24f, -20f), new Vector2(460f, 90f),
            new Color(0.55f, 0.9f, 1f));
        statusText.text = "SHIELD: [■□□□] (1/4)\nWEAPON: BLASTER x1";

        Text hintText = CreateUIText(canvasGO.transform, "ControlsHint", builtinFont, 20, TextAnchor.LowerCenter,
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 16f), new Vector2(880f, 40f),
            new Color(0.75f, 0.8f, 0.9f, 0.8f));
        hintText.text = "WASD / Arrows: Move   |   Space / Left Click: Fire   |   R: Restart   |   Esc: Quit";

        Text gameOverText = CreateUIText(canvasGO.transform, "GameOverText", builtinFont, 56, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(680f, 160f),
            new Color(1f, 0.3f, 0.3f));
        gameOverText.text = "GAME OVER\n<size=28>Restarting...</size>";
        gameOverText.supportRichText = true;
        gameOverText.gameObject.SetActive(false);

        HUDController hud = canvasGO.AddComponent<HUDController>();
        hud.scoreText = scoreText;
        hud.statusText = statusText;
        hud.gameOverText = gameOverText;
    }

    private static Text CreateUIText(
        Transform parent,
        string name,
        Font font,
        int fontSize,
        TextAnchor align,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 pivot,
        Vector2 anchoredPos,
        Vector2 sizeDelta,
        Color color)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = pivot;
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = sizeDelta;

        Text txt = go.AddComponent<Text>();
        txt.font = font;
        txt.fontSize = fontSize;
        txt.alignment = align;
        txt.color = color;
        txt.fontStyle = FontStyle.Bold;

        Shadow shadow = go.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.85f);
        shadow.effectDistance = new Vector2(2f, -2f);
        return txt;
    }
}
#endif
