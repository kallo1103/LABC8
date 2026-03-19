using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public class Lab8Generator : ScriptableObject
{
    private const string BasePath = "Assets/Lab8";
    private const string PrefabsPath = BasePath + "/Prefabs";
    private const string ScenesPath = BasePath + "/Scenes";
    private const string ScriptsPath = BasePath + "/Scripts";

    [MenuItem("Labs/Chương 8: Generate Lab 8 (Prefabs)")]
    public static void GenerateAllLabs()
    {
        // Define folders
        CreateFolderIfNotExists("Assets", "Lab8");
        CreateFolderIfNotExists(BasePath, "Prefabs");
        CreateFolderIfNotExists(BasePath, "Scenes");
        CreateFolderIfNotExists(BasePath, "Scripts");
        CreateFolderIfNotExists(BasePath, "Materials");

        CreateMaterials();
        
        GameObject enemyPrefab = CreateEnemyPrefab();
        
        CreateLab1Scene(enemyPrefab);
        CreateLab2Scene(enemyPrefab);
        CreateLab3Scene(enemyPrefab);
        
        CreateLab4NestedPrefabs();
        
        (GameObject basePrefab, GameObject fastVariant, GameObject strongVariant) = CreateLab5PrefabVariants();
        CreateLab5Scene(fastVariant, strongVariant);

        CreateLab6Scene(enemyPrefab);
        CreateMiniProjectScene(fastVariant, strongVariant);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("<b>Lab 8 Generated Successfully!</b> Check the Assets/Lab8/Scenes folder.");
    }

    private static void CreateFolderIfNotExists(string parent, string newFolder)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + newFolder))
        {
            AssetDatabase.CreateFolder(parent, newFolder);
        }
    }

    private static void CreateMaterials()
    {
        CreateMaterial("EnemyMat", Color.red);
        CreateMaterial("EnemyFastMat", Color.yellow);
        CreateMaterial("EnemyStrongMat", new Color(0.5f, 0, 0)); // Dark red
        CreateMaterial("PlayerMat", Color.cyan);
        CreateMaterial("GunMat", Color.black);
        CreateMaterial("GroundMat", new Color(0.3f, 0.3f, 0.3f));
    }

    private static void CreateMaterial(string name, Color color)
    {
        string path = $"{BasePath}/Materials/{name}.mat";
        if (AssetDatabase.LoadAssetAtPath<Material>(path) == null)
        {
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = color;
            mat.SetFloat("_Metallic", 0.1f);
            mat.SetFloat("_Glossiness", 0.5f);
            AssetDatabase.CreateAsset(mat, path);
        }
    }

    private static Material GetMaterial(string name)
    {
        return AssetDatabase.LoadAssetAtPath<Material>($"{BasePath}/Materials/{name}.mat");
    }

    private static GameObject CreateGround()
    {
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.position = new Vector3(0, -0.5f, 0);
        ground.transform.localScale = new Vector3(5, 1, 5);
        ground.GetComponent<MeshRenderer>().sharedMaterial = GetMaterial("GroundMat");
        return ground;
    }

    private static void SetupCamera()
    {
        GameObject cam = GameObject.Find("Main Camera");
        if (cam != null)
        {
            cam.transform.position = new Vector3(0, 5, -8);
            cam.transform.LookAt(Vector3.zero);
        }
    }

    // Lab 1
    private static GameObject CreateEnemyPrefab()
    {
        string path = $"{PrefabsPath}/Enemy.prefab";
        GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (existing != null) return existing;

        GameObject temp = GameObject.CreatePrimitive(PrimitiveType.Cube);
        temp.name = "Enemy";
        temp.GetComponent<MeshRenderer>().sharedMaterial = GetMaterial("EnemyMat");
        
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(temp, path);
        DestroyImmediate(temp);
        return prefab;
    }

    private static Scene CreateNewScene(string sceneName)
    {
        string scenePath = $"{ScenesPath}/{sceneName}.unity";
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        SetupCamera();
        CreateGround();
        return scene;
    }

    private static void CreateLab1Scene(GameObject enemyPrefab)
    {
        Scene scene = CreateNewScene("Lab1_CreatingPrefab");
        if (enemyPrefab != null)
        {
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(enemyPrefab);
            instance.transform.position = new Vector3(0, 0.5f, 0);
        }
        EditorSceneManager.SaveScene(scene, $"{ScenesPath}/Lab1_CreatingPrefab.unity");
    }

    // Lab 2
    private static void CreateLab2Scene(GameObject enemyPrefab)
    {
        Scene scene = CreateNewScene("Lab2_PrefabInstance");
        if (enemyPrefab != null)
        {
            for (int i = 0; i < 5; i++)
            {
                GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(enemyPrefab);
                instance.transform.position = new Vector3(i * 2 - 4, 0.5f, Random.Range(-2f, 2f));
                float scale = Random.Range(0.5f, 1.5f);
                instance.transform.localScale = new Vector3(scale, scale, scale);
                instance.name = $"Enemy_Instance_{i + 1}";
            }
        }
        EditorSceneManager.SaveScene(scene, $"{ScenesPath}/Lab2_PrefabInstance.unity");
    }

    // Lab 3
    private static void CreateLab3Scene(GameObject enemyPrefab)
    {
        Scene scene = CreateNewScene("Lab3_PrefabUpdate");
        if (enemyPrefab != null)
        {
            for (int i = 0; i < 3; i++)
            {
                GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(enemyPrefab);
                instance.transform.position = new Vector3(i * 2 - 2, 0.5f, 0);
            }
        }
        EditorSceneManager.SaveScene(scene, $"{ScenesPath}/Lab3_PrefabUpdate.unity");
    }

    // Lab 4: Nested Prefabs
    private static void CreateLab4NestedPrefabs()
    {
        string gunPath = $"{PrefabsPath}/Gun.prefab";
        GameObject gunTemp = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        gunTemp.name = "Gun";
        gunTemp.transform.localScale = new Vector3(0.2f, 0.5f, 0.2f);
        gunTemp.GetComponent<MeshRenderer>().sharedMaterial = GetMaterial("GunMat");
        GameObject gunPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(gunPath);
        if (gunPrefab == null)
        {
            gunPrefab = PrefabUtility.SaveAsPrefabAsset(gunTemp, gunPath);
        }
        DestroyImmediate(gunTemp);

        string playerPath = $"{PrefabsPath}/Player.prefab";
        GameObject playerTemp = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        playerTemp.name = "Player";
        playerTemp.GetComponent<MeshRenderer>().sharedMaterial = GetMaterial("PlayerMat");

        GameObject gunInstance = (GameObject)PrefabUtility.InstantiatePrefab(gunPrefab);
        gunInstance.transform.SetParent(playerTemp.transform);
        gunInstance.transform.localPosition = new Vector3(0.5f, 0, 0.5f);
        gunInstance.transform.localRotation = Quaternion.Euler(90, 0, 0);

        GameObject playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(playerPath);
        if (playerPrefab == null)
        {
            playerPrefab = PrefabUtility.SaveAsPrefabAsset(playerTemp, playerPath);
        }
        DestroyImmediate(playerTemp);

        Scene scene = CreateNewScene("Lab4_NestedPrefabs");
        GameObject pInstance = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
        pInstance.transform.position = new Vector3(0, 0.5f, 0);
        EditorSceneManager.SaveScene(scene, $"{ScenesPath}/Lab4_NestedPrefabs.unity");
    }

    // Lab 5: Prefab Variants
    private static (GameObject, GameObject, GameObject) CreateLab5PrefabVariants()
    {
        string basePath = $"{PrefabsPath}/EnemyBase.prefab";
        string fastPath = $"{PrefabsPath}/EnemyFast.prefab";
        string strongPath = $"{PrefabsPath}/EnemyStrong.prefab";

        GameObject baseTemp = GameObject.CreatePrimitive(PrimitiveType.Cube);
        baseTemp.name = "EnemyBase";
        GameObject basePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(basePath);
        if (basePrefab == null)
        {
            basePrefab = PrefabUtility.SaveAsPrefabAsset(baseTemp, basePath);
        }
        DestroyImmediate(baseTemp);

        GameObject fastPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(fastPath);
        if (fastPrefab == null)
        {
            GameObject fastInstance = (GameObject)PrefabUtility.InstantiatePrefab(basePrefab);
            fastInstance.name = "EnemyFast";
            fastInstance.GetComponent<MeshRenderer>().sharedMaterial = GetMaterial("EnemyFastMat");
            fastInstance.transform.localScale = new Vector3(0.8f, 1.2f, 0.8f);
            fastPrefab = PrefabUtility.SaveAsPrefabAsset(fastInstance, fastPath);
            DestroyImmediate(fastInstance);
        }

        GameObject strongPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(strongPath);
        if (strongPrefab == null)
        {
            GameObject strongInstance = (GameObject)PrefabUtility.InstantiatePrefab(basePrefab);
            strongInstance.name = "EnemyStrong";
            strongInstance.GetComponent<MeshRenderer>().sharedMaterial = GetMaterial("EnemyStrongMat");
            strongInstance.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
            strongPrefab = PrefabUtility.SaveAsPrefabAsset(strongInstance, strongPath);
            DestroyImmediate(strongInstance);
        }

        return (basePrefab, fastPrefab, strongPrefab);
    }

    private static void CreateLab5Scene(GameObject fastVariant, GameObject strongVariant)
    {
        Scene scene = CreateNewScene("Lab5_PrefabVariants");
        if (fastVariant != null)
        {
            GameObject inst1 = (GameObject)PrefabUtility.InstantiatePrefab(fastVariant);
            inst1.transform.position = new Vector3(-2, 0.6f, 0); // Fast scale is 1.2
        }
        if (strongVariant != null)
        {
            GameObject inst2 = (GameObject)PrefabUtility.InstantiatePrefab(strongVariant);
            inst2.transform.position = new Vector3(2, 0.75f, 0); // Strong scale is 1.5
        }
        EditorSceneManager.SaveScene(scene, $"{ScenesPath}/Lab5_PrefabVariants.unity");
    }

    // Lab 6: Instantiate via Script
    private static void CreateLab6Scene(GameObject enemyPrefab)
    {
        Scene scene = CreateNewScene("Lab6_InstantiateByScript");
        
        GameObject spawnerObj = new GameObject("EnemySpawner");
        spawnerObj.transform.position = new Vector3(0, 0.5f, 0);

        EnemySpawner spawner = spawnerObj.AddComponent<EnemySpawner>();
        if (spawner != null)
        {
            spawner.enemyPrefab = enemyPrefab;
        }

        GameObject infoText = new GameObject("Info");
        TextMesh tm = infoText.AddComponent<TextMesh>();
        tm.text = "Press SPACE to spawn Enemies";
        tm.characterSize = 0.5f;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.color = Color.white;
        infoText.transform.position = new Vector3(0, 3, 0);

        EditorSceneManager.SaveScene(scene, $"{ScenesPath}/Lab6_InstantiateByScript.unity");
    }

    // Mini Project
    private static void CreateMiniProjectScene(GameObject fastPrefab, GameObject strongPrefab)
    {
        Scene scene = CreateNewScene("MiniProject_EnemySpawnerSystem");

        GameObject spawnerObj = new GameObject("AdvancedEnemySpawner");
        spawnerObj.transform.position = new Vector3(0, 0.5f, 0);

        AdvancedEnemySpawner spawner = spawnerObj.AddComponent<AdvancedEnemySpawner>();
        if (spawner != null)
        {
            spawner.enemyPrefabs = new System.Collections.Generic.List<GameObject> { fastPrefab, strongPrefab };
            spawner.spawnInterval = 2f;
            spawner.spawnRadius = 5f;
        }

        GameObject infoText = new GameObject("Info");
        TextMesh tm = infoText.AddComponent<TextMesh>();
        tm.text = "Enemies spawn automatically every 2 seconds!";
        tm.characterSize = 0.5f;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.color = Color.white;
        infoText.transform.position = new Vector3(0, 3, 0);

        EditorSceneManager.SaveScene(scene, $"{ScenesPath}/MiniProject_EnemySpawnerSystem.unity");
    }
}
