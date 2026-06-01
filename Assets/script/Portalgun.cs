using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;

public class PortalShooter : MonoBehaviour
{
    public GameObject portalPrefab;
    public Transform shootPoint;
    public GameObject mirrorObject;
    public float shootSpeed = 10f;
    public float maxDistance = 50f;
    float cooldown = 0.5f;
    float timer = 0;
    public Animator _animator;
    void Start()
    {
        maxDistance = Vector3.Distance(shootPoint.position, mirrorObject.transform.position);
    }
    private void Update()
    {
        timer += Time.deltaTime;

        if (Keyboard.current.eKey.wasPressedThisFrame && timer >= cooldown && ThirdPersonController.havegun)
        {
            timer = 0;
            _animator.SetTrigger("Shoot");
        }
    }

    // Animation Event GỌI đúng frame
    public void FirePortal()
    {
        float dist = Vector3.Distance(shootPoint.position, mirrorObject.transform.position);
        float t = dist / maxDistance;
        t = t * t; // tăng độ cong
        float scale = Mathf.Lerp(1.1f, 0.5f, t);


        Vector3 spawnPos = shootPoint.position + shootPoint.forward * 0.3f;

        GameObject p = Instantiate(portalPrefab, spawnPos, Quaternion.LookRotation(shootPoint.forward));

        p.transform.localScale = Vector3.one * scale;

        Rigidbody rb = p.GetComponent<Rigidbody>();
        rb.linearVelocity = shootPoint.forward * shootSpeed;
    }
}
