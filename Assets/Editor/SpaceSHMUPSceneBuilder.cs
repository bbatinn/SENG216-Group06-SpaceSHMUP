#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Builds the complete Space SHMUP (Chapters 31 & 32) scene, materials, textures, prefabs,
/// physics layers/collision matrix, HUD, and build settings.
/// </summary>
public static class SpaceSHMUPSceneBuilder
{
    private const int LAYER_HERO = 8;
    private const int LAYER_PROJ_HERO = 9;
    private const int LAYER_ENEMY = 10;
    private const int LAYER_PROJ_ENEMY = 11;
    private const int LAYER_POWERUP = 12;

    [MenuItem("Space SHMUP/Build Complete Project")]
    public static void BuildAll()
    {
        EnsureFolders();
        SetupLayersAndPhysics();

        // Create textures & materials
        Texture2D shieldTex = CreateShieldTexture("Assets/Textures/ShieldTex.png");
        Texture2D starfieldTex = CreateStarfieldTexture("Assets/Textures/StarfieldTex.png");

        Material matHero = CreateLitMaterial("Assets/Materials/Mat_Hero.mat", new Color(0.92f, 0.95f, 1.0f), 0.35f, 0.7f);
        Material matHeroCockpit = CreateLitMaterial("Assets/Materials/Mat_HeroCockpit.mat", new Color(0.15f, 0.65f, 1.0f), 0.2f, 0.85f);
        Material matHeroWing = CreateLitMaterial("Assets/Materials/Mat_HeroWing.mat", new Color(0.25f, 0.35f, 0.55f), 0.4f, 0.6f);
        Material matShield = CreateTransparentUnlitMaterial("Assets/Materials/Mat_Shield.mat", new Color(0.2f, 0.7f, 1.0f, 0.38f), shieldTex);
        matShield.SetTextureScale("_BaseMap", new Vector2(0.2f, 1f));
        EditorUtility.SetDirty(matShield);

        Material matStarfield = CreateUnlitMaterial("Assets/Materials/Mat_Starfield.mat", Color.white, starfieldTex);
        Material matProjHero = CreateUnlitMaterial("Assets/Materials/Mat_ProjectileHero.mat", new Color(1f, 0.95f, 0.3f), null);
        Material matPowerUp = CreateTransparentUnlitMaterial("Assets/Materials/Mat_PowerUp.mat", new Color(0.3f, 1f, 0.4f, 0.85f), null);
        Material matCollar = CreateLitMaterial("Assets/Materials/Mat_WeaponCollar.mat", Color.white, 0.2f, 0.6f);

        Material matEnemy0 = CreateLitMaterial("Assets/Materials/Mat_Enemy0.mat", new Color(0.9f, 0.22f, 0.22f), 0.3f, 0.65f);
        Material matEnemy1 = CreateLitMaterial("Assets/Materials/Mat_Enemy1.mat", new Color(0.2f, 0.85f, 0.35f), 0.3f, 0.65f);
        Material matEnemy2 = CreateLitMaterial("Assets/Materials/Mat_Enemy2.mat", new Color(0.68f, 0.25f, 0.95f), 0.35f, 0.7f);
        Material matEnemy3 = CreateLitMaterial("Assets/Materials/Mat_Enemy3.mat", new Color(1.0f, 0.58f, 0.12f), 0.35f, 0.7f);
        Material matEnemy4Core = CreateLitMaterial("Assets/Materials/Mat_Enemy4Core.mat", new Color(0.95f, 0.15f, 0.45f), 0.45f, 0.75f);
        Material matEnemy4Shield = CreateLitMaterial("Assets/Materials/Mat_Enemy4Shield.mat", new Color(0.25f, 0.85f, 0.95f), 0.3f, 0.8f);

        // Create Prefabs
        GameObject prefabProjHero = CreateProjectileHeroPrefab(matProjHero);
        GameObject prefabPowerUp = CreatePowerUpPrefab(matPowerUp);
        GameObject prefabEnemy0 = CreateEnemy0Prefab(matEnemy0);
        GameObject prefabEnemy1 = CreateEnemy1Prefab(matEnemy1);
        GameObject prefabEnemy2 = CreateEnemy2Prefab(matEnemy2);
        GameObject prefabEnemy3 = CreateEnemy3Prefab(matEnemy3);
        GameObject prefabEnemy4 = CreateEnemy4Prefab(matEnemy4Core, matEnemy4Shield);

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

        // Directional Light
        GameObject lightGO = new GameObject("Directional Light");
        Light light = lightGO.AddComponent<Light>();
        light.type = LightType.Directional;
        light.color = Color.white;
        light.intensity = 1.35f;
        lightGO.transform.rotation = Quaternion.Euler(25f, -20f, 0f);

        // Hero Ship
        GameObject heroGO = CreateHeroInScene(matHero, matHeroCockpit, matHeroWing, matShield, matCollar, prefabProjHero);

        // Parallax Starfield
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
        Debug.Log("SpaceSHMUPSceneBuilder: Successfully built _Scene_0, prefabs, materials, layers, and HUD!");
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

        // Enable only the textbook interactions (Ch. 31 & 32)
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
        if (mat.HasProperty("_Surface")) mat.SetFloat("_Surface", 1f); // Transparent
        if (mat.HasProperty("_Blend")) mat.SetFloat("_Blend", 0f);     // Alpha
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

        // 5 horizontal cells (0..4 shield levels)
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
                    // Concentric energy rings corresponding to shield level (1..4)
                    float ringFreq = cell * 3.5f;
                    float ring = Mathf.Abs(Mathf.Sin(dist * Mathf.PI * ringFreq));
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
        TextureImporter ti = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (ti != null)
        {
            ti.alphaIsTransparency = true;
            ti.wrapMode = TextureWrapMode.Repeat;
            ti.SaveAndReimport();
        }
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
            float brightness = 0.45f + (float)rng.NextDouble() * 0.55f;
            Color starCol = new Color(brightness * 0.9f, brightness * 0.95f, brightness, 1f);
            int r = (rng.NextDouble() > 0.85) ? 2 : 1;

            for (int dy = -r; dy <= r; dy++)
            {
                for (int dx = -r; dx <= r; dx++)
                {
                    if (dx * dx + dy * dy <= r * r)
                    {
                        int px = (sx + dx + size) % size;
                        int py = (sy + dy + size) % size;
                        pixels[py * size + px] = starCol;
                    }
                }
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        File.WriteAllBytes(assetPath, tex.EncodeToPNG());
        AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
        TextureImporter ti = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (ti != null)
        {
            ti.wrapMode = TextureWrapMode.Repeat;
            ti.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
    }

    private static GameObject CreateProjectileHeroPrefab(Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = "ProjectileHero";
        go.transform.localScale = new Vector3(0.35f, 1.2f, 0.35f);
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
        bcCol.size = new Vector3(2f, 2f, 2f);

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

    private static GameObject CreateEnemy0Prefab(Material mat)
    {
        GameObject go = new GameObject("Enemy_0");

        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
        body.name = "Body";
        body.transform.SetParent(go.transform, false);
        body.transform.localScale = new Vector3(2.4f, 2.4f, 1.2f);
        body.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
        body.GetComponent<Renderer>().sharedMaterial = mat;

        GameObject nose = GameObject.CreatePrimitive(PrimitiveType.Cube);
        nose.name = "Nose";
        nose.transform.SetParent(go.transform, false);
        nose.transform.localPosition = new Vector3(0f, -1.3f, 0f);
        nose.transform.localScale = new Vector3(1.1f, 1.1f, 1.0f);
        nose.GetComponent<Renderer>().sharedMaterial = mat;

        AddEnemyPhysicsAndBounds(go, 2.5f);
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

    private static GameObject CreateEnemy1Prefab(Material mat)
    {
        GameObject go = new GameObject("Enemy_1");

        GameObject fuselage = GameObject.CreatePrimitive(PrimitiveType.Cube);
        fuselage.name = "Fuselage";
        fuselage.transform.SetParent(go.transform, false);
        fuselage.transform.localScale = new Vector3(1.6f, 3.2f, 1.2f);
        fuselage.GetComponent<Renderer>().sharedMaterial = mat;

        GameObject wings = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wings.name = "Wings";
        wings.transform.SetParent(go.transform, false);
        wings.transform.localPosition = new Vector3(0f, 0.3f, 0f);
        wings.transform.localScale = new Vector3(4.2f, 1.1f, 0.8f);
        wings.GetComponent<Renderer>().sharedMaterial = mat;

        AddEnemyPhysicsAndBounds(go, 2.5f);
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

    private static GameObject CreateEnemy2Prefab(Material mat)
    {
        GameObject go = new GameObject("Enemy_2");

        GameObject core = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        core.name = "Core";
        core.transform.SetParent(go.transform, false);
        core.transform.localScale = new Vector3(2.8f, 2.8f, 1.6f);
        core.GetComponent<Renderer>().sharedMaterial = mat;

        GameObject fin = GameObject.CreatePrimitive(PrimitiveType.Cube);
        fin.name = "Fin";
        fin.transform.SetParent(go.transform, false);
        fin.transform.localScale = new Vector3(4.6f, 0.8f, 0.8f);
        fin.GetComponent<Renderer>().sharedMaterial = mat;

        AddEnemyPhysicsAndBounds(go, 2.8f);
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

    private static GameObject CreateEnemy3Prefab(Material mat)
    {
        GameObject go = new GameObject("Enemy_3");

        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        body.name = "Body";
        body.transform.SetParent(go.transform, false);
        body.transform.localScale = new Vector3(2.8f, 1.5f, 1.5f);
        body.GetComponent<Renderer>().sharedMaterial = mat;

        GameObject podL = GameObject.CreatePrimitive(PrimitiveType.Cube);
        podL.name = "PodLeft";
        podL.transform.SetParent(go.transform, false);
        podL.transform.localPosition = new Vector3(-2.1f, 0f, 0f);
        podL.transform.localScale = new Vector3(1.1f, 2.4f, 1.0f);
        podL.GetComponent<Renderer>().sharedMaterial = mat;

        GameObject podR = GameObject.CreatePrimitive(PrimitiveType.Cube);
        podR.name = "PodRight";
        podR.transform.SetParent(go.transform, false);
        podR.transform.localPosition = new Vector3(2.1f, 0f, 0f);
        podR.transform.localScale = new Vector3(1.1f, 2.4f, 1.0f);
        podR.GetComponent<Renderer>().sharedMaterial = mat;

        AddEnemyPhysicsAndBounds(go, 3.0f);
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

    private static GameObject CreateEnemy4Prefab(Material matCore, Material matShield)
    {
        GameObject go = new GameObject("Enemy_4");

        // Core hull (root EnemyShield)
        GameObject hull = GameObject.CreatePrimitive(PrimitiveType.Cube);
        hull.name = "Hull";
        hull.transform.SetParent(go.transform, false);
        hull.transform.localScale = new Vector3(3.2f, 3.2f, 1.8f);
        hull.GetComponent<Renderer>().sharedMaterial = matCore;

        // Outer destructible EnemyShield parts (protecting the root EnemyShield)
        CreateEnemy4ShieldPart(go.transform, "Shield_Left", new Vector3(-2.5f, 0f, 0f), new Vector3(1.5f, 2.6f, 1.4f), matShield, 4f);
        CreateEnemy4ShieldPart(go.transform, "Shield_Right", new Vector3(2.5f, 0f, 0f), new Vector3(1.5f, 2.6f, 1.4f), matShield, 4f);
        CreateEnemy4ShieldPart(go.transform, "Shield_Front", new Vector3(0f, -2.2f, 0f), new Vector3(3.4f, 1.2f, 1.4f), matShield, 5f);

        AddEnemyPhysicsAndBounds(go, 4.0f);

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
        Material matHero,
        Material matCockpit,
        Material matWing,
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
        triggerCol.radius = 2.4f;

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

        // Visual Ship Hull (classic Space SHMUP silhouette)
        GameObject fuselage = GameObject.CreatePrimitive(PrimitiveType.Cube);
        fuselage.name = "Fuselage";
        fuselage.transform.SetParent(heroGO.transform, false);
        fuselage.transform.localScale = new Vector3(1.2f, 3.6f, 1.0f);
        Object.DestroyImmediate(fuselage.GetComponent<Collider>());
        fuselage.GetComponent<Renderer>().sharedMaterial = matHero;

        GameObject wing = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wing.name = "Wing";
        wing.transform.SetParent(heroGO.transform, false);
        wing.transform.localPosition = new Vector3(0f, -0.4f, 0f);
        wing.transform.localScale = new Vector3(4.4f, 1.2f, 0.5f);
        Object.DestroyImmediate(wing.GetComponent<Collider>());
        wing.GetComponent<Renderer>().sharedMaterial = matWing;

        GameObject cockpit = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        cockpit.name = "Cockpit";
        cockpit.transform.SetParent(heroGO.transform, false);
        cockpit.transform.localPosition = new Vector3(0f, 0.4f, -0.45f);
        cockpit.transform.localScale = new Vector3(0.9f, 1.5f, 0.7f);
        Object.DestroyImmediate(cockpit.GetComponent<Collider>());
        cockpit.GetComponent<Renderer>().sharedMaterial = matCockpit;

        // Shield Sphere
        GameObject shieldGO = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        shieldGO.name = "Shield";
        shieldGO.transform.SetParent(heroGO.transform, false);
        shieldGO.transform.localScale = new Vector3(6.2f, 6.2f, 6.2f);
        Object.DestroyImmediate(shieldGO.GetComponent<Collider>());
        shieldGO.GetComponent<Renderer>().sharedMaterial = matShield;
        shieldGO.AddComponent<Shield>();

        // 5 Weapon Slots (Chapter 32)
        Vector3[] slotOffsets = new Vector3[]
        {
            new Vector3(0f, 1.8f, 0f),
            new Vector3(-1.3f, 0.5f, 0f),
            new Vector3(1.3f, 0.5f, 0f),
            new Vector3(-2.1f, -0.1f, 0f),
            new Vector3(2.1f, -0.1f, 0f)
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
            collar.transform.localScale = new Vector3(0.45f, 0.7f, 0.45f);
            Object.DestroyImmediate(collar.GetComponent<Collider>());
            collar.GetComponent<Renderer>().sharedMaterial = matCollar;

            GameObject shotPt = new GameObject("ShotPoint");
            shotPt.transform.SetParent(wGO.transform, false);
            shotPt.transform.localPosition = new Vector3(0f, 0.6f, 0f);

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

        // Top-left Score & High Score
        Text scoreText = CreateUIText(canvasGO.transform, "ScoreText", builtinFont, 28, TextAnchor.UpperLeft,
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -20f), new Vector2(400f, 90f),
            new Color(0.95f, 0.98f, 1f));
        scoreText.text = "SCORE: 0\nHIGH:  0";

        // Top-right Shield & Weapon
        Text statusText = CreateUIText(canvasGO.transform, "StatusText", builtinFont, 26, TextAnchor.UpperRight,
            new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-24f, -20f), new Vector2(460f, 90f),
            new Color(0.55f, 0.9f, 1f));
        statusText.text = "SHIELD: [■□□□] (1/4)\nWEAPON: BLASTER x1";

        // Bottom Controls hint
        Text hintText = CreateUIText(canvasGO.transform, "ControlsHint", builtinFont, 20, TextAnchor.LowerCenter,
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 16f), new Vector2(880f, 40f),
            new Color(0.75f, 0.8f, 0.9f, 0.8f));
        hintText.text = "WASD / Arrows: Move   |   Space / Left Click: Fire   |   R: Restart   |   Esc: Quit";

        // Center Game Over label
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
