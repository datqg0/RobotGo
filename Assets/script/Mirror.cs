using UnityEngine;

[ExecuteAlways]
public class Mirror : MonoBehaviour
{
    public Transform mainCamera;
    public Camera mirrorCamera;
    public Transform mirrorPlane;

    void LateUpdate()
    {
        if (!mainCamera || !mirrorCamera || !mirrorPlane) return;

        Vector3 normal = mirrorPlane.up;
        Vector3 pos = mirrorPlane.position;
        Vector3 camPos = mainCamera.position;

        // Tính vị trí phản xạ
        Vector3 reflectedPos = camPos - 2 * Vector3.Dot(camPos - pos, normal) * normal;

        mirrorCamera.transform.position = reflectedPos;

        // Tính hướng nhìn phản chiếu
        Vector3 lookDir = mainCamera.transform.forward;
        Vector3 reflectedDir = lookDir - 2 * Vector3.Dot(lookDir, normal) * normal;
        mirrorCamera.transform.rotation = Quaternion.LookRotation(reflectedDir, normal);
    }
}
