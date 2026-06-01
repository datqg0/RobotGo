using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class NonogramManager : MonoBehaviour
{
    public GameObject cellPrefab;
    public GameObject clueTextPrefab;
    public Transform gridParent;
    public Transform rowCluesParent;
    public Transform colCluesParent;
    public TMP_Text winText;
    public Material winMaterial;

    private Image[,] cells = new Image[5, 5];
    private bool[,] isFilled = new bool[5, 5];

    private int[,] solution = new int[5, 5]
    {
        {0, 1, 1, 1, 0},
        {1, 0, 1, 1, 0},
        {1, 1, 1, 1, 0},
        {0, 1, 1, 1, 1},
        {1, 1, 1, 1, 1}
    };
    private int[,] realcolor = new int[5, 5]
    {
        {0, 1, 1, 1, 0},
        {2, 0, 2, 1, 0},
        {2, 2, 2, 1, 0},
        {0, 1, 1, 1, 2},
        {2, 1, 2, 2, 2}
    };

    void Start()
    {
        //winText.gameObject.SetActive(false);
        CreateGrid();
        CreateClues();
    }

    void CreateGrid()
    {
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                GameObject obj = Instantiate(cellPrefab, gridParent);
                Image img = obj.GetComponent<Image>();
                cells[i, j] = img;

                int x = i, y = j;
                Button btn = obj.GetComponent<Button>();
                btn.onClick.AddListener(() => ToggleCell(x, y));
            }
        }
    }

    void ToggleCell(int i, int j)
    {
        Debug.Log($"Clicked cell [{i}, {j}]");
        isFilled[i, j] = !isFilled[i, j];
        cells[i, j].color = isFilled[i, j] ? Color.black : Color.white;
        CheckWin();
    }

    void CheckWin()
    {
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                if ((isFilled[i, j] ? 1 : 0) != solution[i, j]) return;
            }
        }

        //winText.gameObject.SetActive(true);
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                if (realcolor[i, j] > 0)
                {
                    if (realcolor[i, j] == 2)
                    {
                        cells[i, j].color = Color.yellow;
                    }
                    else
                    {
                        cells[i, j].color = Color.brown;
                    }
                }
                else
                {
                    cells[i, j].color = Color.lightBlue;
                }
            }
        }
        enable.third = true;
        winText.text = "**COMPLETE!**";
        if (winMaterial != null)
        {
            winText.fontSharedMaterial = winMaterial;
        }

        foreach (Image img in cells)
        {
            img.GetComponent<Button>().interactable = false;
        }
    }

    void CreateClues()
    {
        // Hàng
        for (int i = 0; i < 5; i++)
        {
            string clue = GetClueString(GetRow(i));
            TMP_Text t = Instantiate(clueTextPrefab, rowCluesParent).GetComponent<TMP_Text>();
            t.text = clue;
        }

        // Cột
        for (int j = 0; j < 5; j++)
        {
            string clue = GetClueString(GetCol(j));
            TMP_Text t = Instantiate(clueTextPrefab, colCluesParent).GetComponent<TMP_Text>();
            t.text = clue;
        }
    }

    int[] GetRow(int i)
    {
        int[] row = new int[5];
        for (int j = 0; j < 5; j++) row[j] = solution[i, j];
        return row;
    }

    int[] GetCol(int j)
    {
        int[] col = new int[5];
        for (int i = 0; i < 5; i++) col[i] = solution[i, j];
        return col;
    }

    string GetClueString(int[] arr)
    {
        string clue = "";
        int count = 0;
        foreach (int cell in arr)
        {
            if (cell == 1) count++;
            else if (count > 0)
            {
                clue += count + ",";
                count = 0;
            }
        }
        if (count > 0) clue += count;
        return clue == "" ? "0" : clue.Trim();
    }
}
