using TMPro;
using UnityEngine;

public class enable : MonoBehaviour
{

    public static bool first = false;

    public static bool second = false;
    
    public static bool third =false;

    public static bool four = false;
    public static bool iswin = false;
    public GameObject buc;
    public Material Winmat;
    Renderer rend;
    void Start()
    {
        iswin = false;
        first = false;
        third = false;
        second = false;
        four = false;
    }
    void Update()
    {
         if(first&&second&&third&&four)
        {
            iswin = true;
            buc.GetComponent<Renderer>().material.color = Color.green;   
        }
    }
    public static void Restart ()
    {
         iswin = false;
        first = false;
        third = false;
        second = false;
        four = false;
    }
}
