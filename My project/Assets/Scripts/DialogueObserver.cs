using UnityEngine;

namespace DefaultNamespace
{
    public class DialogueObserver : MonoBehaviour
    {
        [SerializeField] private DialogueController _dialogueController;

        private void Start()
        {
            _dialogueController.ShowSequence(PlayerStats.LastDialogueId);
        }
    }
}