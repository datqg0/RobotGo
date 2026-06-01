using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerPickUp : MonoBehaviour
{
    private Camera cam;
    private DiskController selectedDisk;
    private PoleController originPole;
    private float liftHeight = 1.5f; // chiều cao nhấc đĩa lên
    private bool isDragging = false;

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            TrySelectDisk();
        }

        if (isDragging && selectedDisk != null)
        {
            DragDisk();
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame && isDragging)
        {
            TryDropDisk();
        }
    }

    void TrySelectDisk()
    {
        Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
        Debug.DrawRay(ray.origin, ray.direction * 30f, Color.red, 1f);
        if (Physics.Raycast(ray, out RaycastHit hit, 30f))
        {
            var disk = hit.collider.GetComponent<DiskController>();
            if (disk != null && !disk.isHeld)
            {
                PoleController parentPole = FindPoleOfDisk(disk);
                if (parentPole != null && parentPole.PeekTop() == disk)
                {
                    selectedDisk = disk;
                    originPole = parentPole;
                    originPole.RemoveDisk(disk);
                    disk.isHeld = true;
                    disk.RememberStartPosition();
                    disk.Highlight(1);
                    isDragging = true;
                }
                else if(parentPole == null) {
                    Debug.Log("null");
                }
             }
        }
    }

    void DragDisk()
    {
        Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());

        // Mặt phẳng song song với Y–Z, đi qua đĩa gốc (thay vì qua 0)
        Plane plane = new Plane(Vector3.right, originPole.transform.position);

        if (plane.Raycast(ray, out float enter))
        {
            Vector3 hitPoint = ray.GetPoint(enter);
            selectedDisk.transform.position = new Vector3(
                originPole.transform.position.x,
                hitPoint.y,
                hitPoint.z
            );
        }
    }


    void TryDropDisk()
    {
        isDragging = false;

        Collider[] hits = Physics.OverlapSphere(selectedDisk.transform.position, 0.5f);
        foreach (var hit in hits)
        {
            var pole = hit.GetComponentInParent<PoleController>();
            if (pole != null && pole.CanPlace(selectedDisk))
            {
                Debug.Log("Disk dropped on pole: " + pole.name);
                pole.AddDisk(selectedDisk);
                selectedDisk = null;
                return;
            }
        }

        // Không hợp lệ → trả về cột cũ
        originPole.AddDisk(selectedDisk);
        selectedDisk = null;
    }


    PoleController FindPoleOfDisk(DiskController disk)
    {
        foreach (var pole in FindObjectsOfType<PoleController>())
        {
            if (pole.disks.Contains(disk))
                return pole;
        }
        return null;
    }
}
