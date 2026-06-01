using System;
using StarterAssets;
using UnityEngine;
using UnityEngine.ProBuilder;
using UnityEngine.UI; // nhớ import để dùng Image

public class Buttonmenu : MonoBehaviour
{
    public GameObject Playbutton;
    public GameObject Pausebutton;
    public GameObject Restartbutton;
    public Image backgroundImage;
    public GameObject cua1, cua2;
    void Start()
    {
        ThirdPersonController.isgo = false;
        Pausebutton.SetActive(false);
        Restartbutton.SetActive(false);
    }

    public void Play()
    {
        ThirdPersonController.isgo = true;
        Playbutton.SetActive(false);
        Pausebutton.SetActive(true);
        backgroundImage.enabled = false;
        Restartbutton.SetActive(false); 
    }

    public void Resume()
    {
        ThirdPersonController.isgo = !ThirdPersonController.isgo;
        Playbutton.SetActive(true);
        Pausebutton.SetActive(false);
        backgroundImage.enabled = true;
        Restartbutton.SetActive(true);
    }
    public void Restart ()
    {
        enable.Restart();
        cua1.GetComponent<BoxCollider>().isTrigger=true;
        cua2.GetComponent<BoxCollider>().isTrigger = true;
        Restartbutton.SetActive(false);
        ThirdPersonController.isgo = true;
        Playbutton.SetActive(false);
        Pausebutton.SetActive(true);
        backgroundImage.enabled = false; 
    }
}
