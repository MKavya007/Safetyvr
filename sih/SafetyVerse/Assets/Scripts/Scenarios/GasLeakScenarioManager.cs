using UnityEngine;
using SafetyVerse.UI;

namespace SafetyVerse.Scenarios
{
    /// <summary>
    /// Manages the step-by-step logic for the Gas Leak Emergency module.
    /// </summary>
    public class GasLeakScenarioManager : MonoBehaviour
    {
        public UIManager uiManager;
        public GameObject gasLeakVFX;
        public GameObject gasDetectorTool;
        public GameObject safetyHelmetTool;
        public GameObject randomUnsafeTool;
        public GameObject redWarningZone;
        public GameObject emergencyArrows;

        private int currentStep = 0;

        void Start()
        {
            StartScenario();
        }

        public void StartScenario()
        {
            currentStep = 1;
            uiManager.SetModuleName("Gas Leak Emergency");
            uiManager.ShowInstruction("Inspect the mine environment.");
            
            // Wait for user to tap to inspect or move around (in a full app, track movement)
            Invoke("TriggerGasLeak", 5f);
        }

        void TriggerGasLeak()
        {
            currentStep = 2;
            if (gasLeakVFX) gasLeakVFX.SetActive(true);
            
            currentStep = 3;
            uiManager.ShowWarning("Warning! Possible gas leak detected.");
            
            Invoke("ShowSafetyObjects", 3f);
        }

        void ShowSafetyObjects()
        {
            currentStep = 4;
            uiManager.ShowInstruction("Select the correct tool to check the gas.");
            uiManager.HideWarning();

            if (gasDetectorTool) gasDetectorTool.SetActive(true);
            if (safetyHelmetTool) safetyHelmetTool.SetActive(true);
            if (randomUnsafeTool) randomUnsafeTool.SetActive(true);
        }

        public void OnObjectSelected(string objectName)
        {
            if (currentStep != 4) return;

            if (objectName == "GasDetector")
            {
                currentStep = 6;
                uiManager.ShowInstruction("Correct. Check the gas level.");
                uiManager.ShowWarning("HIGH GAS LEVEL DETECTED!");
                
                // Trigger Alarm
                GetComponent<AudioSource>()?.Play();
                
                if (redWarningZone) redWarningZone.SetActive(true);

                Invoke("ShowEvacuationRoute", 4f);
            }
            else
            {
                uiManager.ShowWarning("Incorrect. Try again.");
                Invoke("HideWarning", 2f);
            }
        }
        
        void HideWarning()
        {
            uiManager.HideWarning();
        }

        void ShowEvacuationRoute()
        {
            currentStep = 7;
            uiManager.ShowInstruction("Follow arrows to emergency exit.");
            if (emergencyArrows) emergencyArrows.SetActive(true);
        }

        public void OnExitReached()
        {
            currentStep = 8;
            uiManager.ShowInstruction("Gas leak emergency training completed.");
            Invoke("ShowAssessment", 3f);
        }

        void ShowAssessment()
        {
            uiManager.ShowQuiz();
        }
    }
}
