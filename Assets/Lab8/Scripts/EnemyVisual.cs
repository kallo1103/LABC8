using UnityEngine;

/// <summary>
/// Adds visual movement to enemy objects: rotation and bobbing.
/// Attach to enemy prefabs to make them look alive in the scene.
/// </summary>
public class EnemyVisual : MonoBehaviour
{
    [Header("Rotation")]
    public float rotateSpeed = 50f;

    [Header("Bobbing")]
    public float bobSpeed = 2f;
    public float bobHeight = 0.2f;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        // Rotate around Y axis
        transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime);

        // Bob up and down
        Vector3 pos = startPosition;
        pos.y += Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = pos;
    }
}
