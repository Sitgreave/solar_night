using System;
using UnityEngine;
using UnityEngine.UI;

namespace Minigames.Views.Buttons
{
    [RequireComponent(typeof(Button))]
    public class ObservedButton : MonoBehaviour
    {
        public event Action Clicked;
        [SerializeField] protected Button Button;

        [Header("Click Settings")]
        [SerializeField] private float _clickThresholdSeconds = 0.2f; // Минимальное время между кликами
        
        private float _lastClickTime = -999f;

        private void Awake()
        {
            Button.onClick.AddListener(OnClicked);
        }

        private void OnClicked()
        {
            var now = Time.unscaledTime;
            if (_clickThresholdSeconds > 0 && now - _lastClickTime < _clickThresholdSeconds) return;

            _lastClickTime = now;
            Clicked?.Invoke();
        }
        

        public virtual void Show() => gameObject.SetActive(true);
        public virtual void Hide() => gameObject.SetActive(false);

        public void SetActive(bool active)
        {
            if (active) Show();
            else Hide();
        }

        public void SetInteractable(bool interactable) => Button.interactable = interactable;

        public void ClearBinds()
        {
            Clicked = null;
        }

#if UNITY_EDITOR
        private void Reset()
        {
            if (!gameObject.TryGetComponent(out Button button))
            {
                button = gameObject.AddComponent<Button>();
            }

            Button = button;
        }
#endif

        private void OnDestroy()
        {
            ClearBinds();
        }
    }
}