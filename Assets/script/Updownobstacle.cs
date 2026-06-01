using System.Collections;
using UnityEngine;

public class Updownobstacle : MonoBehaviour
{
    public float xOffset = 0f;
    public float yOffset = 2f;
    public float zOffset = 0f;
    private float SaveSpeed = 0f;
    public float speed = 2f;

    [Tooltip("Thời gian dừng lại tại điểm A và B (giây)")]
    public float waitTime = 0.5f;

    private Vector3 startPos;
    private Vector3 posA;
    private Vector3 posB;

    private Vector3 targetPos;
    private Vector3 previousPos;

    private bool isWaiting = false;

    // Delta dịch chuyển mỗi frame - ThirdPersonController sẽ đọc giá trị này
    public Vector3 DeltaPosition { get; private set; }

    void Start()
    {
        startPos = transform.position;
        previousPos = transform.position;

        Vector3 offset = new Vector3(
            xOffset > 0 ? xOffset : 0,
            yOffset > 0 ? yOffset : 0,
            zOffset > 0 ? zOffset : 0
        );

        posA = startPos + offset;
        posB = startPos - offset;

        targetPos = posA;
        SaveSpeed = speed;
    }

    void Update()
    {
        previousPos = transform.position;

        if (!isWaiting)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPos,
                speed * Time.deltaTime
            );

            if (Vector3.Distance(transform.position, targetPos) < 0.01f)
            {
                StartCoroutine(WaitAtTarget());
            }
        }

        // Tính delta dịch chuyển thực tế mỗi frame
        DeltaPosition = transform.position - previousPos;
    }

    IEnumerator WaitAtTarget()
    {
        isWaiting = true;
        yield return new WaitForSeconds(waitTime);
        targetPos = (targetPos == posA) ? posB : posA;
        isWaiting = false;
    }


    //kiem tra collider
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Debug.Log("On Trigger Enter");
            //ThirdPersonController.isgo = false;
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Debug.Log("On Trigger Exit");
            //ThirdPersonController.isgo = true;
        }
    }
}