using UnityEngine;
using UnityEngine.InputSystem;
using System.Linq;
using StarterAssets;

public class flyroom : MonoBehaviour
{
    float lim = 12;
    int dr = 0;
    bool isstop = false;
    void Start()
    {

    }
    void Update()
    {
        if (isstop == true)
        {

        }
        else
        {
            if (lim <= -1)
            {
                lim = 12;
                if (dr == -1)
                {
                    lim = 5;
                    dr = 0;
                }
                else if (dr == 0)
                {
                    dr = 1;
                    lim = 12;
                }
                else
                {
                    dr = -1;
                    lim = 12;
                }
            }
            transform.position += new Vector3(0, 0.05f * dr, 0);
            lim -= 0.05f;
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(other.tag);
        if (other.CompareTag("Player"))
        {
            isstop = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        Debug.Log(other.tag);
        if (other.CompareTag("Player"))
        {
            isstop = false;
        }
    }
}
