using UnityEngine;
using TMPro;
using System.Collections;
public class NPC : MonoBehaviour
{
    public TextMeshProUGUI dialogueText;
    public NPCData data;
    public AudioSource robotSound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void StartDialogue (string sentence)
    {
        StopAllCoroutines();
        StartCoroutine(TypeSentence(sentence));

    }
    IEnumerator TypeSentence (string sentence)
    {
        robotSound.clip = data.robotVoice;
        dialogueText .text= "";
        robotSound.Play();
        foreach (char letter in sentence.ToCharArray())
        {
            dialogueText.text +=letter;
            yield return new WaitForSeconds(data.typingSpeed);
        }
        robotSound.Stop();
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
