using UnityEngine;
using SafetyVerse.UI;

namespace SafetyVerse.Scenarios
{
    /// <summary>
    /// Manages the step-by-step logic for the Fire Emergency module.
    /// </summary>
    public class FireEmergencyScenarioManager : MonoBehaviour
    {
        public UIManager uiManager;
        public GameObject fireVFX;
        public GameObject smokeVFX;
        public GameObject fireExtinguisherTool;
        public GameObject waterBucketTool;
        public GameObject randomTool;
        public GameObject emergencyArrows;
        public GameObject blockedRouteSign;

        private int currentStep = 0;

        void Start()
        {
            StartScenario();
        }

        public void StartScenario()
        {
            currentStep = 1;
            uiManager.SetModuleName("Fire Emergency");
            uiManager.ShowInstruction("Inspect the environment.");
            
            Invoke("TriggerFire", 3f);
        }

        void TriggerFire()
        {
            currentStep = 2;
            uiManager.ShowWarning("Fire detected near mining equipment.");
            if (fireVFX) fireVFX.SetActive(true);
            
            Invoke("ShowSafetyObjects", 3f);
        }

        void ShowSafetyObjects()
        {
            currentStep = 4;
            uiManager.ShowInstruction("Select the correct safety equipment.");
            uiManager.HideWarning();

            if (fireExtinguisherTool) fireExtinguisherTool.SetActive(true);
            if (waterBucketTool) waterBucketTool.SetActive(true);
            if (randomTool) randomTool.SetActive(true);
        }

        public void OnObjectSelected(string objectName)
        {
            if (currentStep != 4) return;

            if (objectName == "FireExtinguisher")
            {
                currentStep = 5;
                uiManager.ShowInstruction("Correct! Aim at base of fire and sweep.");
                
                if (fireVFX) fireVFX.SetActive(false); // Reduce fire
                if (smokeVFX) smokeVFX.SetActive(true); // Show smoke

                Invoke("ShowEvacuationRoute", 4f);
            }
            else if (objectName == "WaterBucket")
            {
                uiManager.ShowWarning("Electrical fire! Do not use water. Try again.");
                Invoke("HideWarning", 2f);
            }
            else
            {
                uiManager.ShowWarning("Incorrect equipment. Try again.");
                Invoke("HideWarning", 2f);
            }
        }
        
        void HideWarning()
        {
            uiManager.HideWarning();
        }

        void ShowEvacuationRoute()
        {
            currentStep = 6;
            uiManager.ShowWarning("Primary route is blocked by smoke.");
            if (blockedRouteSign) blockedRouteSign.SetActive(true);
            
            Invoke("ShowAlternateRoute", 3f);
        }
        
        void ShowAlternateRoute()
        {
            currentStep = 7;
            uiManager.ShowInstruction("Follow arrows to alternate emergency exit.");
            uiManager.HideWarning();
            if (emergencyArrows) emergencyArrows.SetActive(true);
        }

        public void OnExitReached()
        {
            currentStep = 8;
            uiManager.ShowInstruction("Fire emergency training completed.");
            Invoke("ShowAssessment", 3f);
        }

        void ShowAssessment()
        {
            uiManager.ShowQuiz();
        }
    }
}
