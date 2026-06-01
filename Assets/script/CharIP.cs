using TMPro;
using UnityEngine;

public class CharIP : MonoBehaviour
{
    private TMP_InputField inputField;

    void Awake()
    {
        // 🔹 Lấy chính InputField trên GameObject này
        inputField = GetComponent<TMP_InputField>();
    }

    void Start()
    {
        inputField.characterLimit = 1;
        inputField.onValueChanged.AddListener(FilterChar);
    }

    void FilterChar(string value)
    {
        if (value.Length > 0)
        {
            char c = value[0];
            if (c < '1' || c > '4')
            {
                inputField.text = "";
            }
            else
            {
                inputField.text = c.ToString();
            }
        }
    }
}
