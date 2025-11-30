using Minigames.Views.Buttons;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LeaveMarket : MonoBehaviour
{
    [SerializeField] private ObservedButton _button;

    private void Awake()
    {
        _button.Clicked += Leave;
    }

    private void Leave()
    {
        SceneManager.LoadScene("Day_0");
    }
}