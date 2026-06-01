using UnityEngine;

public class SkyboxBlender : MonoBehaviour
{
    public Material dayMaterial;   // light 2
    public Material nightMaterial; // teest
    [Range(0,1)] public float blend = 0f;

    private Material runtimeMat;

    void Start()
    {
        // Clone material để không ghi đè lên material gốc
        runtimeMat = new Material(dayMaterial);
        GetComponent<MeshRenderer>().material = runtimeMat;
    }

    void Update()
    {
        blend = Mathf.PingPong(Time.time * 0.1f, 1f); // tự động qua lại
        runtimeMat.Lerp(dayMaterial, nightMaterial, blend);
    }
}
