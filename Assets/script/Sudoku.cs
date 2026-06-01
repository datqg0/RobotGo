using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SudokuManager : MonoBehaviour
{
    public GameObject inputPrefab;
    public Transform gridParent;
    public TMP_Text winText;
    public Material winMaterial;  // vật liệu cho chữ khi thắng

    private TMP_InputField[,] inputs = new TMP_InputField[4, 4];
    private int[,] puzzle = new int[4, 4]
    {
        {1, 0, 0, 4},
        {0, 4, 2, 0},
        {0, 3, 1, 0},
        {2, 0, 0, 3}
    };

    private int[,] solution = new int[4, 4]
    {
        {1, 2, 3, 4},
        {3, 4, 2, 1},
        {4, 3, 1, 2},
        {2, 1, 4, 3}
    };

    void Start()
    {
        CreateGrid();
    }

    void CreateGrid()
    {
        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                GameObject obj = Instantiate(inputPrefab, gridParent);
                TMP_InputField input = obj.GetComponent<TMP_InputField>();
                inputs[i, j] = input;

                if (puzzle[i, j] != 0)
                {
                    input.text = puzzle[i, j].ToString();
                    input.interactable = false;
                    input.GetComponent<Image>().color = new Color(0.9f, 0.9f, 0.9f);
                    input.textComponent.fontSharedMaterial = winMaterial;
                }
                else
                {
                    input.text = "";
                    input.interactable = true;
                    input.onValueChanged.AddListener(delegate { CheckWin(); });
                }
            }
        }
    }

    void CheckWin()
    {
        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                string text = inputs[i, j].text;
                if (string.IsNullOrEmpty(text)) return;
                if (!int.TryParse(text, out int val)) return;
                if (val != solution[i, j]) return;
            }
        }
        enable.second = true;
        winText.text = "COMPLETE!";
        if (winMaterial != null)
        {
            winText.fontSharedMaterial = winMaterial;

            // Đổi vật liệu của tất cả chữ trong InputField
            foreach (TMP_InputField input in inputs)
            {
                if (input.textComponent != null)
                {
                    input.interactable = false;
                    input.textComponent.fontSharedMaterial = winMaterial;
                }
            }
        }
    }
}
