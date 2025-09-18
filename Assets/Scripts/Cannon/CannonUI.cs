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

            private float maxForceValue = 20f;
            private float minForceValue = 0f;

            private float maxSpeedValue = 50f;
            private float minSpeedValue = 1f;

            void Update()
            {
                if (cannonSetup == null || settingsText == null) return;

                float delta = changeStepPercent * Time.deltaTime;
                
                if (Input.GetKey(KeyCode.Equals) || Input.GetKey(KeyCode.KeypadPlus))
                    cannonSetup.fireForceMultiplier = Mathf.Min(
                        cannonSetup.fireForceMultiplier + maxForceValue * (delta / 100f),
                        maxForceValue);

                if (Input.GetKey(KeyCode.Minus) || Input.GetKey(KeyCode.KeypadMinus))
                    cannonSetup.fireForceMultiplier = Mathf.Max(
                        cannonSetup.fireForceMultiplier - maxForceValue * (delta / 100f),
                        minForceValue);

                if (Input.GetKey(KeyCode.RightBracket)) 
                    cannonSetup.ProjectileSpeed = Mathf.Min(
                        cannonSetup.ProjectileSpeed + maxSpeedValue * (delta / 100f),
                        maxSpeedValue);

                if (Input.GetKey(KeyCode.LeftBracket)) 
                    cannonSetup.ProjectileSpeed = Mathf.Max(
                        cannonSetup.ProjectileSpeed - maxSpeedValue * (delta / 100f),
                        minSpeedValue);

                UpdateSettingsText();
            }

            void UpdateSettingsText()
            {
                float forcePercent = (cannonSetup.fireForceMultiplier / maxForceValue) * 100f;
                float speedPercent = (cannonSetup.ProjectileSpeed / maxSpeedValue) * 100f;

                settingsText.text =
                    $"Force: {Mathf.RoundToInt(forcePercent)}%\n" +
                    $"Speed: {Mathf.RoundToInt(speedPercent)}%";
            }
        }
    }
