using TMPro;
using UnityEngine;

public class Crystal : MonoBehaviour
{
    public GameObject WinCanvas;
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;
        WinCanvas.SetActive(true);
        Destroy(gameObject);   
    }
}
