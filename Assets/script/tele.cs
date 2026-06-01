using UnityEngine;

public class PortalTeleporter : MonoBehaviour
{
    public float pushDistance = 2f;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        // portal nhỏ quá thì bỏ qua
        if (transform.localScale.x <=1f)
            return;

        // vector hướng portal đang nhìn ra
        Vector3 outDir = transform.forward;

        CharacterController cc = other.GetComponent<CharacterController>();
        if (!cc) return;

        // disable để set vị trí thủ công
        cc.enabled = false;

        // set vị trí ra ngoài mặt tường
        other.transform.position = transform.position - outDir * pushDistance * 2;

        // bật lại controller
        cc.enabled = true;
    }
}
