#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.IO;

/// <summary>
/// Script này tự động chạy trong Unity Editor để thêm một 2D Object (Cube màu trắng) 
/// vào TẤT CẢ các scenes trong thư mục Lab8 theo yêu cầu của bạn.
/// </summary>
[InitializeOnLoad]
public class AutoAddWhiteCube2D
{
    static AutoAddWhiteCube2D()
    {
        // Chờ Unity compile xong rồi chạy 1 lần
        EditorApplication.delayCall += RunOnce;
    }

    static void RunOnce()
    {
        // Chỉ chạy 1 lần duy nhất để không bị lặp lại
        if (SessionState.GetBool("WhiteCubeAdded", false)) return;
        SessionState.SetBool("WhiteCubeAdded", true);

        string sceneDir = "Assets/Lab8/Scenes";
        if (!Directory.Exists(sceneDir)) return;

        string[] scenes = Directory.GetFiles(sceneDir, "*.unity");

        // Lưu lại scene hiện tại đang mở để sau khi duyệt xong thì mở lại
        string currentScenePath = EditorSceneManager.GetActiveScene().path;

        bool changedAny = false;

        foreach (string scenePath in scenes)
        {
            // Mở scene lên
            Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            
            // Kiểm tra xem đã có chưa
            if (GameObject.Find("Cube_Trang_2D") != null) continue;

            // Tạo một GameObject mới
            GameObject cube2d = new GameObject("Cube_Trang_2D");
            
            // Biến nó thành 2D Object bằng cách thêm SpriteRenderer
            SpriteRenderer sr = cube2d.AddComponent<SpriteRenderer>();
            
            // Lấy sprite vuông màu trắng mặc định của Unity (phẳng, chuẩn 2D)
            sr.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd");
            sr.color = Color.white; // Màu trắng
            
            // Đặt kích thước và vị trí vừa phải để dễ nhìn trong scene
            cube2d.transform.position = new Vector3(0, 0.5f, -1f); 
            cube2d.transform.localScale = new Vector3(2f, 2f, 1f);

            // Lưu Scene lại
            EditorSceneManager.SaveScene(scene);
            changedAny = true;
            Debug.Log("Đã thêm thanh công Cube_Trang_2D (trắng, chuẩn 2D) vào: " + scene.name);
        }

        // Mở lại scene cũ của user
        if (!string.IsNullOrEmpty(currentScenePath))
        {
            EditorSceneManager.OpenScene(currentScenePath, OpenSceneMode.Single);
        }

        if (changedAny)
        {
            Debug.Log("<color=green>Đã hoàn tất thêm Cube màu trắng 2D vào tất cả các Lab!</color>");
        }
    }
}
#endif
