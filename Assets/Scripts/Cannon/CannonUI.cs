using UnityEngine;
using TMPro;

namespace Cannon
{
    public class CannonForceKeyboardUI : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField]private TMP_Text forceText;

        [Header("Cannon Reference")]
        [SerializeField]private CannonSetup cannonSetup;

        [Header("Settings")]
        [SerializeField]private float changeStepPercent = 50f; 
        
        private float maxForceValue = 20f;     
        private float minForceValue = 0f;      

        void Update()
        {
            if (cannonSetup == null || forceText == null) return;

            float delta = changeStepPercent * Time.deltaTime; 

            if (Input.GetKey(KeyCode.Equals) || Input.GetKey(KeyCode.KeypadPlus))
                cannonSetup.fireForceMultiplier = Mathf.Min(cannonSetup.fireForceMultiplier + maxForceValue * (delta / 100f), maxForceValue);

            if (Input.GetKey(KeyCode.Minus) || Input.GetKey(KeyCode.KeypadMinus))
                cannonSetup.fireForceMultiplier = Mathf.Max(cannonSetup.fireForceMultiplier - maxForceValue * (delta / 100f), minForceValue);

            UpdateForceText();
        }

        void UpdateForceText()
        {
            float percent = (cannonSetup.fireForceMultiplier / maxForceValue) * 100f;
            forceText.text = $"Force: {Mathf.RoundToInt(percent)}%";
        }
    }
}