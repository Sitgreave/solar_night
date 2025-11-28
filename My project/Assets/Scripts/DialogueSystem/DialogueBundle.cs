using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "New Dialogue Bundle", menuName = "Dialogue Bundle")]
public class DialogueBundle : ScriptableObject
{
    [SerializeField] private List<DialogueSequence> _dialogueList;

    public DialogueSequence GetDialogue(string id)
    {
        return _dialogueList.First(d => d.Id == id);
    }
}