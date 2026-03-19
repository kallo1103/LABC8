using UnityEngine;

/// <summary>
/// Attach this to an empty GameObject in each Lab scene.
/// It creates visible 3D objects at Start() so you can see them in the Game view.
/// Set the labType field in the Inspector to match the current scene.
/// </summary>
public class LabSceneSetup : MonoBehaviour
{
    public enum LabType
    {
        Lab1_CreatingPrefab,
        Lab2_PrefabInstance,
        Lab3_PrefabUpdate,
        Lab4_NestedPrefabs,
        Lab5_PrefabVariants,
        Lab6_InstantiateByScript,
        MiniProject_EnemySpawner
    }

    [Header("Scene Configuration")]
    public LabType labType;

    void Start()
    {
        switch (labType)
        {
            case LabType.Lab1_CreatingPrefab:
                SetupLab1();
                break;
            case LabType.Lab2_PrefabInstance:
                SetupLab2();
                break;
            case LabType.Lab3_PrefabUpdate:
                SetupLab3();
                break;
            case LabType.Lab4_NestedPrefabs:
                SetupLab4();
                break;
            case LabType.Lab5_PrefabVariants:
                SetupLab5();
                break;
            case LabType.Lab6_InstantiateByScript:
                SetupLab6();
                break;
            case LabType.MiniProject_EnemySpawner:
                SetupMiniProject();
                break;
        }
    }

    // ====== LAB 1: Creating Prefab ======
    // Show the original Enemy + some reference objects
    void SetupLab1()
    {
        // Decorative pillars
        CreateCylinder("Pillar_Left", new Vector3(-3, 0.75f, 2), new Vector3(0.4f, 0.75f, 0.4f), new Color(0.4f, 0.4f, 0.6f));
        CreateCylinder("Pillar_Right", new Vector3(3, 0.75f, 2), new Vector3(0.4f, 0.75f, 0.4f), new Color(0.4f, 0.4f, 0.6f));
        // Reference sphere
        CreateSphere("RefSphere", new Vector3(0, 0.5f, 3), Vector3.one * 0.6f, new Color(0.2f, 0.8f, 0.4f));
        // Label
        CreateLabel("Lab 1: Creating Prefab", new Vector3(0, 4f, 0));
    }

    // ====== LAB 2: Prefab Instances ======
    // Show multiple instances with different transforms
    void SetupLab2()
    {
        // Arrow markers showing positions
        CreateCube("Marker_A", new Vector3(-4, 0.1f, -3), new Vector3(0.5f, 0.1f, 0.5f), Color.green);
        CreateCube("Marker_B", new Vector3(-2, 0.1f, -3), new Vector3(0.5f, 0.1f, 0.5f), Color.blue);
        CreateCube("Marker_C", new Vector3(0, 0.1f, -3), new Vector3(0.5f, 0.1f, 0.5f), Color.yellow);
        CreateCube("Marker_D", new Vector3(2, 0.1f, -3), new Vector3(0.5f, 0.1f, 0.5f), Color.cyan);
        CreateCube("Marker_E", new Vector3(4, 0.1f, -3), new Vector3(0.5f, 0.1f, 0.5f), Color.magenta);
        CreateLabel("Lab 2: Prefab Instances (5 copies)", new Vector3(0, 4f, 0));
    }

    // ====== LAB 3: Prefab Update ======
    // Show how changing prefab updates all instances
    void SetupLab3()
    {
        // Visualization: fence/boundary
        CreateCube("Fence_Front", new Vector3(0, 0.25f, -3), new Vector3(8f, 0.5f, 0.1f), new Color(0.6f, 0.4f, 0.2f));
        CreateCube("Fence_Back", new Vector3(0, 0.25f, 3), new Vector3(8f, 0.5f, 0.1f), new Color(0.6f, 0.4f, 0.2f));
        CreateSphere("UpdateIndicator", new Vector3(4, 1.5f, 0), Vector3.one * 0.5f, Color.yellow);
        CreateLabel("Lab 3: Prefab Update", new Vector3(0, 4f, 0));
    }

    // ====== LAB 4: Nested Prefabs ======
    // Player (capsule) with Gun (cylinder) - already in scene as prefab
    void SetupLab4()
    {
        // Building structure around player
        CreateCube("Wall_Left", new Vector3(-4, 1f, 0), new Vector3(0.3f, 2f, 6f), new Color(0.5f, 0.5f, 0.55f));
        CreateCube("Wall_Right", new Vector3(4, 1f, 0), new Vector3(0.3f, 2f, 6f), new Color(0.5f, 0.5f, 0.55f));
        // Target dummy
        CreateCapsule("TargetDummy", new Vector3(0, 1f, 4), Vector3.one * 0.8f, new Color(1f, 0.3f, 0.3f));
        CreateLabel("Lab 4: Nested Prefabs (Player + Gun)", new Vector3(0, 4f, 0));
    }

    // ====== LAB 5: Prefab Variants ======
    // EnemyFast (small yellow) and EnemyStrong (big dark red)
    void SetupLab5()
    {
        // Display pedestals
        CreateCylinder("Pedestal_Fast", new Vector3(-2, 0.15f, 0), new Vector3(1.2f, 0.15f, 1.2f), new Color(0.7f, 0.7f, 0.7f));
        CreateCylinder("Pedestal_Strong", new Vector3(2, 0.15f, 0), new Vector3(1.5f, 0.15f, 1.5f), new Color(0.6f, 0.6f, 0.6f));
        // Speed indicator arrows for Fast
        CreateCube("SpeedArrow1", new Vector3(-3.5f, 0.5f, 0), new Vector3(0.8f, 0.1f, 0.3f), Color.yellow);
        CreateCube("SpeedArrow2", new Vector3(-3.5f, 0.8f, 0), new Vector3(0.8f, 0.1f, 0.3f), Color.yellow);
        // Strength indicator blocks for Strong
        CreateCube("StrengthBlock1", new Vector3(3.5f, 0.3f, 0), new Vector3(0.4f, 0.6f, 0.4f), new Color(0.5f, 0f, 0f));
        CreateCube("StrengthBlock2", new Vector3(4.2f, 0.3f, 0), new Vector3(0.4f, 0.6f, 0.4f), new Color(0.5f, 0f, 0f));
        CreateLabel("Lab 5: Prefab Variants (Fast vs Strong)", new Vector3(0, 4f, 0));
    }

    // ====== LAB 6: Instantiate By Script ======
    void SetupLab6()
    {
        // Spawn zone boundary visualization
        CreateCube("SpawnZone_Border_N", new Vector3(0, 0.1f, 3), new Vector3(6f, 0.2f, 0.1f), Color.green);
        CreateCube("SpawnZone_Border_S", new Vector3(0, 0.1f, -3), new Vector3(6f, 0.2f, 0.1f), Color.green);
        CreateCube("SpawnZone_Border_E", new Vector3(3, 0.1f, 0), new Vector3(0.1f, 0.2f, 6f), Color.green);
        CreateCube("SpawnZone_Border_W", new Vector3(-3, 0.1f, 0), new Vector3(0.1f, 0.2f, 6f), Color.green);
        // Corner markers
        CreateSphere("Corner_NE", new Vector3(3, 0.3f, 3), Vector3.one * 0.3f, Color.red);
        CreateSphere("Corner_NW", new Vector3(-3, 0.3f, 3), Vector3.one * 0.3f, Color.red);
        CreateSphere("Corner_SE", new Vector3(3, 0.3f, -3), Vector3.one * 0.3f, Color.red);
        CreateSphere("Corner_SW", new Vector3(-3, 0.3f, -3), Vector3.one * 0.3f, Color.red);
    }

    // ====== MINI PROJECT ======
    void SetupMiniProject()
    {
        // Spawn zone circle markers
        for (int i = 0; i < 12; i++)
        {
            float angle = i * 30f * Mathf.Deg2Rad;
            float x = Mathf.Cos(angle) * 5f;
            float z = Mathf.Sin(angle) * 5f;
            CreateCube("ZoneMarker_" + i, new Vector3(x, 0.1f, z), new Vector3(0.3f, 0.2f, 0.3f), 
                new Color(1f, 0.5f, 0f));
        }
        // Center spawn indicator
        CreateCylinder("SpawnCenter", new Vector3(0, 0.05f, 0), new Vector3(1f, 0.05f, 1f), new Color(1f, 0f, 0f, 0.5f));
        // Watchtower decorations
        CreateCube("Tower1_Base", new Vector3(-7, 0.75f, -7), new Vector3(1f, 1.5f, 1f), new Color(0.4f, 0.35f, 0.3f));
        CreateCube("Tower1_Top", new Vector3(-7, 2f, -7), new Vector3(1.3f, 0.3f, 1.3f), new Color(0.5f, 0.4f, 0.35f));
        CreateCube("Tower2_Base", new Vector3(7, 0.75f, 7), new Vector3(1f, 1.5f, 1f), new Color(0.4f, 0.35f, 0.3f));
        CreateCube("Tower2_Top", new Vector3(7, 2f, 7), new Vector3(1.3f, 0.3f, 1.3f), new Color(0.5f, 0.4f, 0.35f));
    }

    // ====== HELPER METHODS ======

    GameObject CreateCube(string name, Vector3 pos, Vector3 scale, Color color)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = name;
        obj.transform.position = pos;
        obj.transform.localScale = scale;
        SetColor(obj, color);
        return obj;
    }

    GameObject CreateSphere(string name, Vector3 pos, Vector3 scale, Color color)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        obj.name = name;
        obj.transform.position = pos;
        obj.transform.localScale = scale;
        SetColor(obj, color);
        return obj;
    }

    GameObject CreateCylinder(string name, Vector3 pos, Vector3 scale, Color color)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        obj.name = name;
        obj.transform.position = pos;
        obj.transform.localScale = scale;
        SetColor(obj, color);
        return obj;
    }

    GameObject CreateCapsule(string name, Vector3 pos, Vector3 scale, Color color)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        obj.name = name;
        obj.transform.position = pos;
        obj.transform.localScale = scale;
        SetColor(obj, color);
        return obj;
    }

    void SetColor(GameObject obj, Color color)
    {
        Renderer rend = obj.GetComponent<Renderer>();
        if (rend != null)
        {
            rend.material = new Material(Shader.Find("Standard"));
            rend.material.color = color;
        }
    }

    void CreateLabel(string text, Vector3 pos)
    {
        GameObject labelObj = new GameObject("Label_" + text);
        labelObj.transform.position = pos;
        TextMesh tm = labelObj.AddComponent<TextMesh>();
        tm.text = text;
        tm.characterSize = 0.3f;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.alignment = TextAlignment.Center;
        tm.color = Color.white;
        tm.fontSize = 48;
    }
}
