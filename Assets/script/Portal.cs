using UnityEngine;

public class PortalProjectile : MonoBehaviour
{
    public float stickOffset = 0.03f;


    private void OnCollisionEnter(Collision collision)
    {

        // ✅ chỉ cho dính vào tường hoặc mirror
        if (!collision.collider.CompareTag("Wall"))
        {
            Destroy(gameObject);
            return;
        }

        // lấy normal mặt va chạm
        Vector3 normal = collision.contacts[0].normal;
        // quay portal ra phía ngoài
        transform.rotation = Quaternion.LookRotation(normal);

        // dán sát mặt tường
        transform.position = collision.contacts[0].point + normal * stickOffset;

        // ngừng chuyển động
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;

        // trở thành trigger để player xuyên được
        GetComponent<BoxCollider>().isTrigger = true;
    }
}
