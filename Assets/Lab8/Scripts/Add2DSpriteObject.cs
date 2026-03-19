using UnityEngine;

/// <summary>
/// Thêm class này vào Hierarchy để tự động sinh ra một 2D Object (Sprite) hiển thị vị trí
/// của Spawner hoặc điểm tham chiếu trong Scene.
/// </summary>
public class Add2DSpriteObject : MonoBehaviour
{
    [Header("2D Sprite Settings")]
    public string objectName = "2D_Marker";
    public Color spriteColor = new Color(0.2f, 0.8f, 1f, 0.8f); // Xanh nhạt bán trong suốt
    public float scale = 2f; // To để dễ nhìn

    void Start()
    {
        // 1. Tạo một GameObject mới
        GameObject spriteObj = new GameObject(objectName);
        
        // Đặt làm con của object hiện tại để dễ quản lý
        spriteObj.transform.SetParent(this.transform);
        spriteObj.transform.localPosition = Vector3.up * 1.5f; // Nổi lên trên 1 chút
        spriteObj.transform.localScale = Vector3.one * scale;

        // 2. Thêm component SpriteRenderer (để nó thành 2D Object)
        SpriteRenderer sr = spriteObj.AddComponent<SpriteRenderer>();
        
        // Tạo một 2D Sprite đơn giản (hình xoắn/vuông/cầu) trực tiếp từ code
        // Ở đây mình tạo một Texture 2D hình tròn đơn giản
        sr.sprite = CreateCircleSprite(128);
        sr.color = spriteColor;
        
        // Đảm bảo Sprite luôn đứng thẳng đối diện Camera nếu muốn (Billboard)
        spriteObj.AddComponent<Billboard2D>();
    }

    // Hàm tiện ích tạo một Sprite 2D hình tròn
    private Sprite CreateCircleSprite(int size)
    {
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color[] pixels = new Color[size * size];
        
        Vector2 center = new Vector2(size / 2f, size / 2f);
        float radius = size / 2f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                if (Vector2.Distance(center, new Vector2(x, y)) <= radius)
                {
                    pixels[y * size + x] = Color.white; // Màu trắng để spriteColor áp dụng lên
                }
                else
                {
                    pixels[y * size + x] = Color.clear; // Trong suốt ở ngoài rìa
                }
            }
        }
        
        texture.SetPixels(pixels);
        texture.Apply();

        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
    }
}

/// <summary>
/// Làm cho 2D Sprite luôn hướng mặt về phía Camera giống UI (Billboard)
/// </summary>
public class Billboard2D : MonoBehaviour
{
    void Update()
    {
        if (Camera.main != null)
        {
            transform.forward = Camera.main.transform.forward; // Quay mặt về cùng hướng với Camera
        }
    }
}
