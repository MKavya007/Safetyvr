using UnityEngine;
using TMPro;
using SafetyVerse.Managers;

namespace SafetyVerse.Quiz
{
    /// <summary>
    /// Simple quiz manager for the 5-question assessment.
    /// </summary>
    public class QuizManager : MonoBehaviour
    {
        public TextMeshProUGUI questionText;
        public TextMeshProUGUI resultText;
        public GameObject[] answerButtons; // Attach UI Buttons here
        
        private int currentQuestionIndex = 0;
        private int score = 0;
        private int totalQuestions = 5;

        // Dummy data for prototype
        private string[] questions = {
            "What is the first thing to do during a gas leak?",
            "Which tool checks gas levels?",
            "Should you use water on electrical fires?",
            "Where do you aim a fire extinguisher?",
            "What should you follow during an evacuation?"
        };

        private int[] correctAnswers = { 0, 1, 1, 0, 0 }; // Indices of correct buttons

        void OnEnable()
        {
            currentQuestionIndex = 0;
            score = 0;
            ShowQuestion();
        }

        void ShowQuestion()
        {
            if (currentQuestionIndex < totalQuestions)
            {
                questionText.text = questions[currentQuestionIndex];
                // Note: In a real app, populate answerButtons with dynamic text based on the question
            }
            else
            {
                ShowResults();
            }
        }

        public void OnAnswerSelected(int buttonIndex)
        {
            if (buttonIndex == correctAnswers[currentQuestionIndex])
            {
                score++;
                Debug.Log("Correct!");
            }
            else
            {
                Debug.Log("Incorrect!");
            }

            currentQuestionIndex++;
            ShowQuestion();
        }

        void ShowResults()
        {
            ScoreManager.Instance?.SetScore(score, totalQuestions);
            
            bool passed = score >= (totalQuestions * 0.7f);
            
            resultText.text = $"Score: {score}/{totalQuestions}\nStatus: {(passed ? "Passed" : "Failed")}\n";
            resultText.text += passed ? "Congratulations! Training Completed." : "Please repeat the training module.";
            
            // Hide answer buttons
            foreach (var btn in answerButtons)
            {
                btn.SetActive(false);
            }
        }
    }
}
