using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class SimpleQuizManager : MonoBehaviour
{
    [Header("UI Components")]
    public GameObject quizPanel;
    public TextMeshProUGUI questionText;
    public Button buttonA;
    public Button buttonB;
    public TextMeshProUGUI resultText;
    public Button closeButton;

    [Header("Timer Settings")]
    public TextMeshProUGUI timerText;
    public float timeLimit = 10f;

    // Internal State
    private List<QuizQuestion> currentQuestions = new List<QuizQuestion>();
    private int currentQuestionIndex = 0;
    private int currentScore = 0;
    private bool isQuizActive = false;
    private bool isFrench = false; // Tracks current language

    // Timer Variables
    private float timeRemaining;
    private bool isTimerRunning = false;

    // --- BILINGUAL QUESTION CLASS ---
    private class QuizQuestion
    {
        public string questionEn;
        public string questionFr;
        public string optionAEn;
        public string optionAFr;
        public string optionBEn;
        public string optionBFr;
        public string correctAnswer; // Logic is same for both

        public QuizQuestion(string qEn, string qFr, string aEn, string aFr, string bEn, string bFr, string correct)
        {
            questionEn = qEn; questionFr = qFr;
            optionAEn = aEn; optionAFr = aFr;
            optionBEn = bEn; optionBFr = bFr;
            correctAnswer = correct;
        }
    }

    void Start()
    {
        buttonA.onClick.AddListener(() => OnAnswerSelected("A"));
        buttonB.onClick.AddListener(() => OnAnswerSelected("B"));
        closeButton.onClick.AddListener(CloseQuiz);
        quizPanel.SetActive(false);
    }

    void Update()
    {
        if (isTimerRunning)
        {
            timeRemaining -= Time.deltaTime;
            if (timerText != null) timerText.text = Mathf.Ceil(timeRemaining).ToString();

            if (timeRemaining <= 0) HandleTimeout();
        }
    }

    // --- CALLED BY MAIN SCRIPT ---
    public void SetLanguage(bool frenchMode)
    {
        isFrench = frenchMode;
    }

    public void OpenQuiz(string artworkID)
    {
        currentScore = 0;
        currentQuestionIndex = 0;
        currentQuestions.Clear();
        quizPanel.SetActive(true);
        resultText.text = "";
        isQuizActive = true;

        LoadQuestionsForArtwork(artworkID);
        ShowCurrentQuestion();
    }

    public void CloseQuiz()
    {
        isTimerRunning = false;
        quizPanel.SetActive(false);
        isQuizActive = false;
    }

    // --- DATA LOADING (BILINGUAL) ---
    private void LoadQuestionsForArtwork(string id)
    {
        switch (id)
        {
            case "paint1": // Lion
                currentQuestions.Add(new QuizQuestion(
                    "What does this Lion represent?", "Que représente ce lion ?",
                    "Strength & Nobility", "Force & Noblesse",
                    "Sleep & Laziness", "Sommeil & Paresse", "A"));

                currentQuestions.Add(new QuizQuestion(
                    "Where is this mosaic from?", "D'où vient cette mosaïque ?",
                    "Carthage", "Carthage",
                    "Rome", "Rome", "A"));
                break;

            case "paint2": // Woman
                currentQuestions.Add(new QuizQuestion(
                    "What culture is shown here?", "Quelle culture est montrée ici ?",
                    "Amazigh (Berber)", "Amazigh (Berbère)",
                    "Viking", "Viking", "A"));
                currentQuestions.Add(new QuizQuestion(
                    "What is she wearing?", "Que porte-t-elle ?",
                    "Traditional Jewelry", "Bijoux traditionnels",
                    "Modern Watch", "Montre moderne", "A"));

                currentQuestions.Add(new QuizQuestion(
                    "What is the mood of this painting?", "Quelle est l'ambiance ?",
                    "Proud & Traditional", "Fier & Traditionnel",
                    "Sad & Lonely", "Triste & Solitaire", "A"));
                break;

            case "paint3": // Flowers
                currentQuestions.Add(new QuizQuestion(
                    "Which village is famous for these colors?", "Quel village est célèbre pour ces couleurs ?",
                    "Sidi Bou Said", "Sidi Bou Saïd",
                    "Sahara", "Sahara", "A"));
                currentQuestions.Add(new QuizQuestion(
                    "What are the dominant colors?", "Quelles sont les couleurs dominantes ?",
                    "Blue & White", "Bleu & Blanc",
                    "Red & Green", "Rouge & Vert", "A"));

                currentQuestions.Add(new QuizQuestion(
                    "What flowers are these?", "Quelles sont ces fleurs ?",
                    "Bougainvillea", "Bougainvilliers",
                    "Roses", "Roses", "A"));
                break;

            case "paint4": // Craftsman
                currentQuestions.Add(new QuizQuestion(
                    "What material is he shaping?", "Que façonne l'artisan ?",
                    "Olive Wood", "Bois d'olivier",
                    "Plastic", "Plastique", "A"));
                currentQuestions.Add(new QuizQuestion(
                    "Which city is famous for this art?", "Quelle ville est célèbre pour cet art ?",
                    "Kairouan", "Kairouan",
                    "Tunis", "Tunis", "A"));

                currentQuestions.Add(new QuizQuestion(
                    "Is this a traditional craft?", "Est-ce un artisanat traditionnel ?",
                    "Yes, very old", "Oui, très ancien",
                    "No, it is new", "Non, c'est nouveau", "A"));
                break;

            default:
                currentQuestions.Add(new QuizQuestion("Do you like art?", "Aimez-vous l'art ?", "Yes", "Oui", "No", "Non", "A"));
                currentQuestions.Add(new QuizQuestion("Are you having fun?", "Vous amusez-vous ?", "Yes", "Oui", "No", "Non", "A"));

                break;
        }
    }

    private void ShowCurrentQuestion()
    {
        if (currentQuestionIndex < currentQuestions.Count)
        {
            buttonA.interactable = true;
            buttonB.interactable = true;
            buttonA.gameObject.SetActive(true);
            buttonB.gameObject.SetActive(true);
            resultText.text = "";

            QuizQuestion q = currentQuestions[currentQuestionIndex];

            // PICK LANGUAGE
            questionText.text = isFrench ? q.questionFr : q.questionEn;
            buttonA.GetComponentInChildren<TextMeshProUGUI>().text = isFrench ? q.optionAFr : q.optionAEn;
            buttonB.GetComponentInChildren<TextMeshProUGUI>().text = isFrench ? q.optionBFr : q.optionBEn;

            timeRemaining = timeLimit;
            isTimerRunning = true;
            if (timerText != null) timerText.gameObject.SetActive(true);
        }
        else
        {
            ShowFinalScore();
        }
    }

    private void OnAnswerSelected(string choice)
    {
        if (!isQuizActive || !isTimerRunning) return;
        isTimerRunning = false;
        buttonA.interactable = false;
        buttonB.interactable = false;

        if (choice == currentQuestions[currentQuestionIndex].correctAnswer)
        {
            currentScore++;
            resultText.text = isFrench ? "Correct !" : "Correct!";
            resultText.color = Color.green;
        }
        else
        {
            resultText.text = isFrench ? "Faux !" : "Wrong!";
            resultText.color = Color.red;
        }

        StartCoroutine(WaitAndNextQuestion());
    }

    private void HandleTimeout()
    {
        isTimerRunning = false;
        buttonA.interactable = false;
        buttonB.interactable = false;

        resultText.text = isFrench ? "Temps écoulé !" : "Time's Up!";
        resultText.color = Color.red;

        StartCoroutine(WaitAndNextQuestion());
    }

    private IEnumerator WaitAndNextQuestion()
    {
        yield return new WaitForSeconds(1.5f);
        currentQuestionIndex++;
        ShowCurrentQuestion();
    }

    private void ShowFinalScore()
    {
        buttonA.gameObject.SetActive(false);
        buttonB.gameObject.SetActive(false);
        if (timerText != null) timerText.gameObject.SetActive(false);

        questionText.text = isFrench ? "Quiz Terminé !" : "Quiz Finished!";

        string feedback = "";
        if (currentScore == currentQuestions.Count) feedback = isFrench ? "Parfait !" : "Perfect!";
        else if (currentScore > 0) feedback = isFrench ? "Bien joué !" : "Good Job!";
        else feedback = isFrench ? "Essayez encore !" : "Try Again!";

        resultText.text = $"{feedback}\nScore: {currentScore} / {currentQuestions.Count}";
        resultText.color = Color.white;
    }
}
