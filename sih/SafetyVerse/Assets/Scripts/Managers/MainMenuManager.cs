using UnityEngine;
using UnityEngine.SceneManagement;

namespace SafetyVerse.Managers
{
    /// <summary>
    /// Handles the main menu navigation.
    /// </summary>
    public class MainMenuManager : MonoBehaviour
    {
        // Called by the 'Start Training' button
        public void StartTraining()
        {
            // Load the Module Selection scene
            SceneManager.LoadScene("ModuleSelection");
        }

        // Called by the 'Exit' button
        public void ExitApplication()
        {
            Debug.Log("Exiting Application...");
            Application.Quit();
        }
    }
}
