using UnityEngine;

[CreateAssetMenu(fileName = "NewNPC", menuName = "Game/NPC Data")]
public class NPCData : ScriptableObject
{
    public string npcName;

    [TextArea(3, 10)]
    public string[] dialogues;

    public AudioClip robotVoice;

    public RuntimeAnimatorController animatorController;

    public float typingSpeed = 0.05f;
}