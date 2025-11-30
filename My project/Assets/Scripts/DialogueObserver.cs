using System.Collections.Generic;
using UnityEngine;

namespace DefaultNamespace
{
    public class DialogueObserver : MonoBehaviour
    {
        [SerializeField] private DialogueController _dialogueController;
        private List<int> usedDIalogueIds = new List<int>();

        private void Start()
        {
            usedDIalogueIds.Add(1);
            usedDIalogueIds.Add(3);
            var currentDialogueId = PlayerStats.LastDialogueId;

            if (usedDIalogueIds.Contains(currentDialogueId))
            {
                _dialogueController.ShowSequence(PlayerStats.LastDialogueId);
            }
        }
    }
}