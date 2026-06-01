using UnityEngine;

public class PlaneMoveDown : MonoBehaviour
{
    public float moveDownAmount = 0.5f; 
    public float speed = 2f;

    private Vector3 targetPos;
    private bool isTriggered = false;

    void Start()
    {
        targetPos = transform.position;
    }

    void Update()
    {
        if (isTriggered)
        {
            transform.position = Vector3.Lerp(
                transform.position,
                targetPos,
                speed * Time.deltaTime
            );
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            targetPos = transform.position - new Vector3(0, moveDownAmount, 0);
            isTriggered = true;
        }
    }
}