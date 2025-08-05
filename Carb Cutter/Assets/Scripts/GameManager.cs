using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;
using Newtonsoft.Json.Bson;

public class GameManager : MonoBehaviour
{
    public TMP_Text scoreText;
    public TMP_Text multiplierText;
    public Image fadeImage;
    public GameObject backGround;
    public GameObject tutorialScreen;
    public GameObject loseScreen;
    //public GameObject gameUI;
    public Material[] bgMaterials;

    public TextMeshProUGUI newHighScore;
    public TextMeshProUGUI highScore;
    public TextMeshProUGUI scoreUI;
    public TextMeshProUGUI multiplier;

    private int score;
    private int m_Multpilier = 1;
    private int pointValue = 1;

    private Blade blade;
    private Spawner spawner;




    private void Awake()
    {
        blade = FindObjectOfType<Blade>();
        spawner = FindObjectOfType<Spawner>();
        loseScreen.SetActive(false);
        scoreUI.enabled = false;
        multiplier.enabled = false;
        tutorialScreen.SetActive(true);

    }



    private void Start()
    {


        backGround.GetComponent<MeshRenderer>().material = bgMaterials[PlayerPrefs.GetInt("Background", 0)];
        blade.enabled = false;
        spawner.enabled = false;



    }

    private void Update()
    {
        MultipleScore();
    }

    public void ButtonRetryGame()
    {
        StartCoroutine(RetryGame());
    }

    private void NewGame()
    {
        Time.timeScale = 1f;

        scoreUI.enabled = true;
        multiplier.enabled = true;

        score = 0;
        scoreText.text = score.ToString();

        blade.enabled = true;
        spawner.enabled = true;
    }

    public void StartGame()
    {
        NewGame();
        tutorialScreen.SetActive(false);

    }

    private void ClearScene()
    {
        Fruit[] fruits = FindObjectsOfType<Fruit>();

        foreach (Fruit fruit in fruits)
        {
            Destroy(fruit.gameObject);
        }

        Bomb[] bombs = FindObjectsOfType<Bomb>();
        foreach (Bomb bomb in bombs)
        {
            Destroy(bomb.gameObject);
        }
    }


    public void IncreasedScore()
    {
        score += pointValue * m_Multpilier;
        scoreText.text = score.ToString();
        CheckHighScore();
    }

    private void MultipleScore()
    {
        if (score < 10)
        {
            m_Multpilier = 1;
            multiplierText.text = "";

        }
        else if (score >= 10 && score < 20)
        {
            m_Multpilier = 2;
            multiplierText.text = m_Multpilier.ToString() + "x";

        }
        else if (score >= 20 && score < 30)
        {
            m_Multpilier = 3;
            multiplierText.text = m_Multpilier.ToString() + "x";
        }
        else if (score >= 30 && score < 40)
        {
            m_Multpilier = 4;
            multiplierText.text = m_Multpilier.ToString() + "x";
        }
        else if (score >= 40)
        {
            m_Multpilier = 5;
            multiplierText.text = m_Multpilier.ToString() + "x";
        }
    }

    private void CheckHighScore()
    {
        if (score > PlayerPrefs.GetInt("HighScore", 0))
        {
            PlayerPrefs.SetInt("HighScore", score);
        }
    }

    private void NewHighScore()
    {
        if (score < PlayerPrefs.GetInt("HighScore", 0))
        {
            newHighScore.enabled = false;
        }
        else
        {
            newHighScore.enabled = true;
        }
    }

    private void UpdateHighScore()
    {
        highScore.text = $"Bread Sliced:" +score;
    }

    public void Explode()
    {
        blade.enabled = false;
        spawner.enabled = false;
        StartCoroutine(ExplodeSequence());
    }

    private IEnumerator ExplodeSequence()
    {
        float elasped = 0f;
        float duration = 0.5f;

        while (elasped < duration)
        {
            float t = Mathf.Clamp01(elasped / duration);
            fadeImage.color = Color.Lerp(Color.clear, Color.grey, t);


            Time.timeScale = 1f - t;
            elasped += Time.unscaledDeltaTime;

            yield return null;
        }



        yield return new WaitForSecondsRealtime(1f);

        NewHighScore();
        UpdateHighScore();

        loseScreen.SetActive(true);
        scoreUI.enabled = false;
        multiplier.enabled = false;
        ClearScene();
    }

    private IEnumerator RetryGame()
    {
        loseScreen.SetActive(false);


        float elasped = 0f;
        float duration = 0.5f;

        elasped = 0f;

        while (elasped < duration)
        {
            float t = Mathf.Clamp01(elasped / duration);
            fadeImage.color = Color.Lerp(Color.white, Color.clear, t);

            Time.timeScale = 1f - t;
            elasped += Time.unscaledDeltaTime;

            yield return null;
        }

        NewGame();
    }

    public void ExitGame()
    {
        int previousSceneIndex = SceneManager.GetActiveScene().buildIndex - 1;
        if (SceneManager.sceneCountInBuildSettings > previousSceneIndex)
        {
            SceneManager.LoadScene(previousSceneIndex);
        }
    }

}
