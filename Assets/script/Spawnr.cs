using System.Collections;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class Spawnr : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Vector3 Spawnposcam;
    public Vector3 Spawnposbody;
    public Vector3 Spawnposfoot;
    public GameObject Cam;
    public GameObject Body;
    public GameObject Foot;
    public GameObject Bluepanel;
    public TextMeshProUGUI s;
    public float rebootTime = 10f;                   // Thời gian chờ

    private bool isRebooting = false;
    void Start()
    {
        Spawnposcam = Cam.transform.position;
        Spawnposbody = Body.transform.position;
        Spawnposfoot = Foot.transform.position; 
    }

    // Update is called once per frame
    void Update()
    {
        if (!isRebooting && Body.transform.position.y < -15)
        {
            StartCoroutine(Reboot());
        }
    }
    public void Aga()
    {
        //StartCoroutine(Reboot());
    }
    IEnumerator  Reboot()
    {
        isRebooting = true;
        Bluepanel.SetActive(true);
        //Cam.SetActive(false);
        Body.SetActive(false);
        Foot.SetActive(false);
        string innit = "SYSTEM FAILURE DETECTED\nREBOOTING.";
        s.text = innit;
        int nudot = 0;
        float Timer = 0;
        while (Timer < rebootTime)
        {
            s.enabled = !s.enabled;
            if (s.enabled)
            {
                nudot++;
                nudot %= 8;
                s.text += '.';
                if (nudot == 0)
                {
                    s.text = innit;
                }
            }
            yield return new WaitForSeconds(0.4f);
            Timer += 0.4f;
        }
        Bluepanel.SetActive(false);
        Cam.transform.position = Spawnposcam;
        Body.transform.position = Spawnposbody;
        Foot.transform.position = Spawnposfoot;
        //Cam.SetActive(true);
        Body.SetActive(true);
        Foot.SetActive(true);
        isRebooting = false;
    }
}
