using TMPro;
using UnityEngine;

public class Winw : MonoBehaviour
{
    private PoleController pole;
    public TMP_Text com;

    void Awake()
    {
        // 🔹 Lấy chính InputField trên GameObject này
        pole = GetComponent<PoleController>();
    }
    void Update()
    {
        if(pole.disks.Count==3)
        {
            com.text = "COMPLETE";
            Debug.Log("first win");
            enable.first = true;
        }
    }
}
