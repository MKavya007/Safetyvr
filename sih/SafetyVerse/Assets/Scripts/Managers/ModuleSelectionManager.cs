using UnityEngine;
using UnityEngine.SceneManagement;

namespace SafetyVerse.Managers
{
    /// <summary>
    /// Handles selecting and loading the training modules.
    /// </summary>
    public class ModuleSelectionManager : MonoBehaviour
    {
        public void LoadGasLeakModule()
        {
            SceneManager.LoadScene("GasLeakTraining");
        }

        public void LoadFireEmergencyModule()
        {
            SceneManager.LoadScene("FireTraining");
        }
        
        public void LoadMainMenu()
        {
            SceneManager.LoadScene("MainMenu");
        }
    }
}
