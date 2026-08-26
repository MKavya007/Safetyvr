using System.Collections.Generic;
using UnityEngine;
namespace SafetyVerse.Managers
{
    /// <summary>
    /// Tracks the user's score globally across scenes.
    /// </summary>
    public class ScoreManager : MonoBehaviour
    {
        public static ScoreManager Instance { get; private set; }

        public int LastQuizScore { get; private set; }
        public int TotalQuestions { get; private set; }

        private void Awake()
        {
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

        public void SetScore(int score, int total)
        {
            LastQuizScore = score;
            TotalQuestions = total;
        }

        public bool HasPassed()
        {
            // Pass condition: 70% or more
            float percentage = (float)LastQuizScore / TotalQuestions;
            return percentage >= 0.7f;
        }
    }
}
