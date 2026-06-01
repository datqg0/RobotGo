using NUnit.Framework;
using UnityEngine;

public class RightDoor : MonoBehaviour
{
    public float moveDistance = 2f;   // Dịch sang bên phải
    public float scaleX = 0.2f;
    public float speed = 2f;

    private bool isOpening = false;

    private Vector3 startPos, targetPos;
    private Vector3 startScale, targetScale;

    float time = 0;
    void Start()
    {
        startPos = transform.localPosition;
        targetPos = startPos + new Vector3(moveDistance, 0, 0);

        startScale = transform.localScale;
        targetScale = new Vector3(scaleX, startScale.y, startScale.z);
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log(other.tag+ "in");
        if (other.CompareTag("Player")) isOpening = true;
    }

    void OnTriggerExit(Collider other)
    {
        Debug.Log(other.tag+ "out");
        if (other.CompareTag("Player"))
        {
            time = 0;
            isOpening = false;
        }
    }

    void Update()
    {
        time += Time.deltaTime;
        if ((isOpening == false && time >= 5) || isOpening == true)
        {
            transform.localPosition = Vector3.Lerp(transform.localPosition, isOpening ? targetPos : startPos, Time.deltaTime * speed);
            transform.localScale = Vector3.Lerp(transform.localScale, isOpening ? targetScale : startScale, Time.deltaTime * speed);
        }
    }
}
