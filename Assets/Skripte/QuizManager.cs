    using UnityEngine;
    using UnityEngine.UI;
    using System.Collections.Generic;
    using TMPro;
using System.Collections;

[System.Serializable]
    public class QuizQuestion
    {
        public string question;
        public string[] answers;
        public int correctAnswerIndex;
    }

    public class QuizManager : MonoBehaviour
    {
        [Header("UI")]
        public GameObject quizCanvas;
        public TMP_Text questionText;
        public Button[] answerButtons;
        public Button nextButton;
        public TMP_Text resultText;
        [Header("Audio")]
        public AudioSource quizMusic;

        private List<QuizQuestion> questions = new List<QuizQuestion>();
        private int currentQuestion = 0;
        private int score = 0;
        private bool answered = false;

        Color correctColor = new Color(0.2f, 0.8f, 0.2f);
        Color wrongColor   = new Color(0.9f, 0.2f, 0.2f);
        Color defaultColor = new Color(
            56f / 255f,
            16f / 255f,
            64f / 255f,
            168f / 255f
        );

        void Start()
        {
            quizCanvas.SetActive(false);
            nextButton.interactable = false;
            resultText.gameObject.SetActive(false);

            LoadQuestions();
        }

        void LoadQuestions()
        {
            questions.Add(new QuizQuestion {
                question = "What part of the dog rose was historically believed to cure a rabid dog bite?",
                answers = new string[] { "Flower", "Root", "Leaf", "Fruit" },
                correctAnswerIndex = 1
            });

            questions.Add(new QuizQuestion {
                question = "Which vitamin is exceptionally abundant in rose hips?",
                answers = new string[] { "Vitamin A", "Vitamin B", "Vitamin C", "Vitamin D" },
                correctAnswerIndex = 2
            });

            questions.Add(new QuizQuestion {
                question = "The wild dog rose provides food for birds and small mammals.",
                answers = new string[] { "True", "False" },
                correctAnswerIndex = 0
            });

            questions.Add(new QuizQuestion {
                question = "Which of the following is NOT a traditional product made from rose hips?",
                answers = new string[] { "Tea", "Syrup", "Jam", "Bread" },
                correctAnswerIndex = 3
            });

            questions.Add(new QuizQuestion {
                question = "The wild dog rose typically blooms in:",
                answers = new string[] { "Winter", "Late spring", "Autumn", "Early winter" },
                correctAnswerIndex = 1
            });

            ShowQuestion();
        }

        void ShowQuestion()
        {
            answered = false;
            nextButton.interactable = false;

            QuizQuestion q = questions[currentQuestion];
            questionText.text = q.question;

            for (int i = 0; i < answerButtons.Length; i++)
            {
                Image img = answerButtons[i].GetComponent<Image>();
                img.color = defaultColor;
                answerButtons[i].interactable = true;

                if (i < q.answers.Length)
                {
                    answerButtons[i].gameObject.SetActive(true);
                    answerButtons[i].GetComponentInChildren<TMP_Text>().text = q.answers[i];

                    int index = i;
                    answerButtons[i].onClick.RemoveAllListeners();
                    answerButtons[i].onClick.AddListener(() => SelectAnswer(index));
                }
                else
                {
                    answerButtons[i].gameObject.SetActive(false);
                }
            }
        }

        void SelectAnswer(int index)
        {
            if (answered) return;

            answered = true;
            nextButton.interactable = true;

            int correctIndex = questions[currentQuestion].correctAnswerIndex;

            for (int i = 0; i < answerButtons.Length; i++)
            {
                answerButtons[i].interactable = false;
                Image img = answerButtons[i].GetComponent<Image>();

                if (i == correctIndex)
                    img.color = correctColor;
                else if (i == index)
                    img.color = wrongColor;
            }

            if (index == correctIndex)
                score++;
        }

        public void NextQuestion()
        {
            currentQuestion++;

            if (currentQuestion < questions.Count)
                ShowQuestion();
            else
                ShowResult();
        }

        void ShowResult()
        {
            questionText.gameObject.SetActive(false);

            foreach (var b in answerButtons)
                b.gameObject.SetActive(false);

            nextButton.gameObject.SetActive(false);

            resultText.gameObject.SetActive(true);

            int wrong = questions.Count - score;
            resultText.text = $"Correct answers: {score}\nWrong answers: {wrong}";
        }

        void ResetQuiz()
        {
            currentQuestion = 0;
            score = 0;
            answered = false;

            questionText.gameObject.SetActive(true);
            resultText.gameObject.SetActive(false);

            nextButton.gameObject.SetActive(true);
            nextButton.interactable = false;

            foreach (var b in answerButtons)
                b.gameObject.SetActive(true);

            ShowQuestion();
        }


        public void OpenQuiz()
        {
            quizCanvas.SetActive(true);

            if (quizMusic != null)
                StartCoroutine(FadeInMusic(1f)); // 1 sekunda fade-in, možeš mijenjati
        }

        public void CloseQuiz()
        {
            ResetQuiz();
            quizCanvas.SetActive(false);

            if (quizMusic != null && quizMusic.isPlaying)
                quizMusic.Stop();
        }

        IEnumerator FadeInMusic(float duration)
        {
            if (quizMusic == null) yield break;

            quizMusic.volume = 0f;
            quizMusic.Play();

            float targetVolume = 0.3f; // ili koliko želiš
            float t = 0f;

            while (t < duration)
            {
                t += Time.deltaTime;
                quizMusic.volume = Mathf.Lerp(0f, targetVolume, t / duration);
                yield return null;
            }

            quizMusic.volume = targetVolume; // sigurnost na kraju
        }



}
