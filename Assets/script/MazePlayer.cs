using UnityEngine;

public class MazePlayer : MonoBehaviour
{
    public float moveSpeed = 5f;
    public Camera mazeCamera;
    public Camera mainCamera;

    public GameObject cube;
    private Rigidbody rb;

    public MazeActivator mazeActivator;  // kéo thả trong Inspector

    public static Vector3 originalPos;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
            rb.constraints = RigidbodyConstraints.FreezeRotation; // tránh xoay
        }
    }

    void Update()
    {
        MovePlayer();
    }

    void MovePlayer()
    {
        float v = Input.GetAxis("Horizontal"); // A/D hoặc mũi tên trái/phải
        float h = -Input.GetAxis("Vertical");   // W/S hoặc mũi tên lên/xuống

        Vector3 move = new Vector3(h, 0, v).normalized * moveSpeed * Time.deltaTime;
        rb.MovePosition(transform.position + move);
    }

   private void OnTriggerEnter(Collider other)
{
    if (other.name.StartsWith("Goal"))
    {
        int id = int.Parse(other.name.Split('_')[1]);
        Debug.Log($"🏁 Player đến đích {id}!");
            if (id == 1)
            {
                Instantiate(
                cube,
                originalPos + new Vector3(+11.3f, 0, 0), // cao hơn một chút
                Quaternion.identity
            );
            }
            else if (id == 2)
            {
                Instantiate(
                cube,
                originalPos + new Vector3(0, 0, -11.3f), // cao hơn một chút
                Quaternion.identity
                );
                }
            else
            {
                Instantiate(
                cube,
                originalPos + new Vector3(0, 0, +11.3f), // cao hơn một chút
                Quaternion.identity
                );   
            }
        // // 🔥 Chuyển camera về main
        // if (mazeCamera != null && mainCamera != null)
        // {
        //     mazeCamera.gameObject.SetActive(false);
        //     mainCamera.gameObject.SetActive(true);
        // }

        // 🧹 Xoá toàn bộ maze (cha của player)
        if (transform.parent != null)
            {
                // MazeActivator activator = transform.parent.GetComponentInParent<MazeActivator>();
                // if (activator != null)
                // {
                //     activator.DestroyMaze();
                // }
                // else
                // {
                //     Debug.LogWarning("Không tìm thấy MazeActivator trong cha!");
                // }
                mazeActivator.DestroyMaze();
                Destroy(gameObject);
        }
    }
}
}
