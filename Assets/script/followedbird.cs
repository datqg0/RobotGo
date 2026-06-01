using UnityEngine;

public class BirdCompanion : MonoBehaviour
{
    public Transform target; 
    public float followDistance = 4f;    
    public float heightOffset = 2f;       // Cao hơn player
    public float followSmooth = 5f;       // Mức mượt khi theo sau

    public float orbitRadius = 2f;        // Bán kính bay vòng quanh player
    public float orbitSpeed = 50f;        // Tốc độ quay (độ/giây)
    public float orbitHeight = 2.5f;      // Độ cao khi bay vòng quanh

    public bool enableBob = true;
    public float bobAmplitude = 0.3f;
    public float bobFrequency = 2f;

    public float rotationSmooth = 5f;

    // Nội bộ
    private Vector3 velocity;
    private Vector3 lastTargetPos;
    private Vector3 targetVelocity;
    private float orbitAngle;

    void Start()
    {
        if (!target)
            Debug.LogWarning("BirdCompanion: Chưa gán target!");
        lastTargetPos = target ? target.position : Vector3.zero;
    }

    void LateUpdate()
    {
        if (!target) return;

        // Tính vận tốc player
        targetVelocity = (target.position - lastTargetPos) / Time.deltaTime;
        lastTargetPos = target.position;
        float playerSpeed = targetVelocity.magnitude;

        Vector3 desiredPos;

        // Nếu player đứng yên → bay vòng quanh
        if (playerSpeed < 0.1f)
        {
            orbitAngle += orbitSpeed * Time.deltaTime;
            float rad = orbitAngle * Mathf.Deg2Rad;

            Vector3 orbitOffset = new Vector3(Mathf.Cos(rad), 0, Mathf.Sin(rad)) * orbitRadius;
            desiredPos = target.position + orbitOffset + Vector3.up * orbitHeight;
        }
        else // Nếu player đang di chuyển → follow phía sau
        {
            Vector3 followOffset = -target.forward * followDistance + Vector3.up * heightOffset;
            desiredPos = target.position + followOffset;
        }

        // Hiệu ứng bay lượn (bob)
        if (enableBob)
            desiredPos.y += Mathf.Sin(Time.time * bobFrequency) * bobAmplitude;

        // Di chuyển mượt
        transform.position = Vector3.SmoothDamp(transform.position, desiredPos, ref velocity, 1f / followSmooth);

        // Xoay hướng
        Vector3 lookDir = (target.position - transform.position);
        lookDir.y = 0;
        if (lookDir.sqrMagnitude > 0.01f)
        {
            Quaternion targetRot = Quaternion.LookRotation(-lookDir.normalized);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * rotationSmooth);
        }
    }
}
