using Unity.VisualScripting;
using UnityEngine;

public class DiskController : MonoBehaviour
{
    public int size;
    public bool isHeld = false;

    private Renderer rend;
    public Color originalColor;
    public Vector3 startPosition;
    public GameObject pivot;
    Vector3 pivotpos;


    void Start()
    {
        rend = GetComponent<Renderer>();
        rend.material = new Material(rend.material); // mỗi đĩa có bản copy riêng
        originalColor = rend.material.color;
        startPosition = transform.position;
        PoleController.dispos[size - 1] = pivot.transform.position.y - transform.position.y;
    }

    public void Highlight(int active)
    {
        if (active == 1)
        {
            rend.material.EnableKeyword("_EMISSION");
            rend.material.SetColor("_EmissionColor", Color.yellow * 2f);
        }
        else if (active == 2)
        {
            rend.material.SetColor("_EmissionColor", Color.black);
            rend.material.DisableKeyword("_EMISSION");
        }
        else
        {
            rend.material.EnableKeyword("_EMISSION");
            rend.material.SetColor("_EmissionColor", Color.white);
        }
    }
    public void RememberStartPosition()
    {
        startPosition = transform.position;
        //PoleController.dispos[size - 1] = transform.position.y;
    }
}
