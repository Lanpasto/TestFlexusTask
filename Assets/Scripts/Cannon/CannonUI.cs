    using UnityEngine;
    using TMPro;

    namespace Cannon
    {
        public class CannonSettingsKeyboardUI : MonoBehaviour
        {
            [Header("UI")]
            [SerializeField] private TMP_Text settingsText;

            [Header("Cannon Reference")]
            [SerializeField] private CannonSetup cannonSetup;

            [Header("Settings")]
            [SerializeField] private float changeStepPercent = 50f;

            private readonly float _maxForceValue = 5f;
            private readonly float _minForceValue = 0f;

            private readonly float _maxSpeedValue = 5f;
            private readonly float _minSpeedValue = 1f;

            void Update()
            {
                if (cannonSetup == null || settingsText == null) return;

                float delta = changeStepPercent * Time.deltaTime;
                
                if (Input.GetKey(KeyCode.Equals) || Input.GetKey(KeyCode.KeypadPlus))
                    cannonSetup.fireForceMultiplier = Mathf.Min(
                        cannonSetup.fireForceMultiplier + _maxForceValue * (delta / 100f),
                        _maxForceValue);

                if (Input.GetKey(KeyCode.Minus) || Input.GetKey(KeyCode.KeypadMinus))
                    cannonSetup.fireForceMultiplier = Mathf.Max(
                        cannonSetup.fireForceMultiplier - _maxForceValue * (delta / 100f),
                        _minForceValue);

                if (Input.GetKey(KeyCode.RightBracket)) 
                    cannonSetup.ProjectileSpeed = Mathf.Min(
                        cannonSetup.ProjectileSpeed + _maxSpeedValue * (delta / 100f),
                        _maxSpeedValue);

                if (Input.GetKey(KeyCode.LeftBracket)) 
                    cannonSetup.ProjectileSpeed = Mathf.Max(
                        cannonSetup.ProjectileSpeed - _maxSpeedValue * (delta / 100f),
                        _minSpeedValue);

                UpdateSettingsText();
            }

            private void UpdateSettingsText()
            {
                float forcePercent = (cannonSetup.fireForceMultiplier / _maxForceValue) * 100f;
                float speedPercent = (cannonSetup.ProjectileSpeed / _maxSpeedValue) * 100f;

                settingsText.text =
                    $"Force: {Mathf.RoundToInt(forcePercent)}%\n" +
                    $"Speed: {Mathf.RoundToInt(speedPercent)}%";
            }
        }
    }
