using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;

public class RaycastPickUpAnywhere : MonoBehaviour
{
    public float maxDistance = 50f;
    public GameObject realgun;
    public Animator playerAnimator; // gán Animator của nhân vật
    string pickupTriggerName = "pick"; // trigger animation
    public GameObject door1;
    public GameObject door2;
    Collider col1, col2;
    public GameObject storecrys;

    void Start()
    {
        col1 = door1.GetComponent<BoxCollider>();
        col2 = door2.GetComponent<BoxCollider>();
    }
    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Camera cam = Camera.main;
            if(cam == null) return;

            Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
            if (Physics.Raycast(ray, out RaycastHit hit, maxDistance))
            {
                // Debug xem raycast trúng object gì
                Debug.Log("Raycast hit: " + hit.collider.name);

                if (hit.collider.CompareTag("Gun2"))
                {
                    col1.isTrigger = false;
                    col2.isTrigger = false;
                    // Ẩn súng world
                    hit.collider.gameObject.SetActive(false);

                    // Bật súng nhân vật cầm
                    realgun.SetActive(true);

                    // Cập nhật trạng thái ThirdPersonController
                    ThirdPersonController.havegun = true;

                    // Trigger animation pick up
                    if (playerAnimator != null)
                        playerAnimator.SetTrigger(pickupTriggerName);
                    enable.four = true;
                    Debug.Log("four win");
                    Debug.Log("Gun picked up!");
                }
                else if (hit.collider.CompareTag("BUC"))
                {
                    if(enable.iswin)
                    {
                        Destroy(storecrys);
                    }
                }
            }
        }
    }
}
