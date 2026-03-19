using UnityEngine;

/// <summary>
/// Thêm script này vào GameObject (như Spawner) để nó tự động có một icon/sprite 2D
/// giúp bạn dễ dàng nhìn thấy nó trong Scene view.
/// </summary>
public class ObjectMarker2D : MonoBehaviour
{
    [Tooltip("Kích thước của 2D Marker")]
    public float markerSize = 1f;
    
    [Tooltip("Màu sắc của Marker")]
    public Color markerColor = Color.green;

    void OnDrawGizmos()
    {
        // Vẽ một hình vuông 2D (chữ thập) trong Scene view để đánh dấu vị trí
        Gizmos.color = markerColor;
        
        Vector3 pos = transform.position;
        float s = markerSize * 0.5f;

        // Vẽ chữ X
        Gizmos.DrawLine(pos + new Vector3(-s, 0, -s), pos + new Vector3(s, 0, s));
        Gizmos.DrawLine(pos + new Vector3(-s, 0, s), pos + new Vector3(s, 0, -s));
        
        // Vẽ viền vuông 2D
        Gizmos.DrawLine(pos + new Vector3(-s, 0, -s), pos + new Vector3(-s, 0, s));
        Gizmos.DrawLine(pos + new Vector3(-s, 0, s), pos + new Vector3(s, 0, s));
        Gizmos.DrawLine(pos + new Vector3(s, 0, s), pos + new Vector3(s, 0, -s));
        Gizmos.DrawLine(pos + new Vector3(s, 0, -s), pos + new Vector3(-s, 0, -s));
        
        // Vẽ hình cầu wireframe để dễ nhìn từ mọi góc
        Gizmos.DrawWireSphere(pos, s);
    }

#if UNITY_EDITOR
    void Reset()
    {
        // Khi kéo script này vào, tự động thiết lập một Icon của Unity cho GameObject
        // Để nó hiện lên trực quan như một 2D Object trong Editor
        UnityEditor.EditorGUIUtility.SetIconForObject(gameObject, UnityEditor.EditorGUIUtility.IconContent("sv_label_1").image as Texture2D);
    }
#endif
}
