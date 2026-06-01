using UnityEngine;

public class RotateY : MonoBehaviour
{
    float rotationSpeed = 0.5f; // Tốc độ quay (độ mỗi giây)

    void Update()
    {
        transform.Rotate(0, rotationSpeed * Time.deltaTime, 0);
    }
}
