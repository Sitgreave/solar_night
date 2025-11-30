using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "New Dialogue Bundle", menuName = "Dialogue Bundle")]
public class DialogueBundle : ScriptableObject
{
    [SerializeField] private List<DialogueSequence> _dialogueList;

    public int DialogueCount => _dialogueList.Count;
    public DialogueSequence GetDialogueSequence(int index)
    {
        return _dialogueList.Count >= index ? _dialogueList[index] : null;
    }

    public DialogueSequence GetDialogue(string id)
    {
        return _dialogueList.First(d => d.Id == id);
    }
}