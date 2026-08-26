using UnityEngine;

namespace SafetyVerse.Scenarios
{
    /// <summary>
    /// Attach this script to interactive safety objects (Gas detector, extinguisher, etc.).
    /// Detects user clicks/touches and notifies the scenario manager.
    /// </summary>
    public class SafetyObjectInteraction : MonoBehaviour
    {
        public string objectID;
        public GasLeakScenarioManager gasManager;
        public FireEmergencyScenarioManager fireManager;

        void OnMouseDown()
        {
            Interact();
        }

        // For AR raycasting or UI button events
        public void Interact()
        {
            Debug.Log($"Interacted with {objectID}");
            
            if (gasManager != null)
                gasManager.OnObjectSelected(objectID);
                
            if (fireManager != null)
                fireManager.OnObjectSelected(objectID);
        }
    }
}
