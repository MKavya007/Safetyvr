using UnityEngine;

namespace SafetyVerse.Managers
{
    public enum Language
    {
        English,
        Hindi,
        Santali
    }

    /// <summary>
    /// Simple manager for language selection.
    /// </summary>
    public class LanguageManager : MonoBehaviour
    {
        public static LanguageManager Instance { get; private set; }
        
        public Language CurrentLanguage { get; private set; } = Language.English;

        private void Awake()
        {
            // Implement Singleton pattern
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public void SetLanguage(int langIndex)
        {
            CurrentLanguage = (Language)langIndex;
            Debug.Log($"Language set to {CurrentLanguage}");
            // In a full implementation, this would trigger an event to update all localized UI text
        }
    }
}
