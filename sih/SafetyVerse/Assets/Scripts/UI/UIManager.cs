using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace SafetyVerse.UI
{
    /// <summary>
    /// Manages the common UI elements for the training scenarios.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        [Header("UI Elements")]
        public TextMeshProUGUI moduleNameText;
        public TextMeshProUGUI instructionText;
        public TextMeshProUGUI warningText;
        public GameObject quizPanel;

        public void SetModuleName(string name)
        {
            if (moduleNameText != null)
                moduleNameText.text = name;
        }

        public void ShowInstruction(string instruction)
        {
            if (instructionText != null)
            {
                instructionText.text = instruction;
                instructionText.gameObject.SetActive(true);
            }
        }

        public void ShowWarning(string warning)
        {
            if (warningText != null)
            {
                warningText.text = warning;
                warningText.gameObject.SetActive(true);
            }
        }
        
        public void HideWarning()
        {
            if (warningText != null)
                warningText.gameObject.SetActive(false);
        }

        public void ShowQuiz()
        {
            if (quizPanel != null)
                quizPanel.SetActive(true);
        }

        public void ReturnToModuleSelection()
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("ModuleSelection");
        }
        
        public void RestartCurrentModule()
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        }
    }
}
