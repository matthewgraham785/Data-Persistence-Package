using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainManager : MonoBehaviour
{
    public Brick BrickPrefab;
    public int LineCount = 6;
    public Rigidbody Ball;

    public Text ScoreText;
    [SerializeField] private Text bestScoreText;
    public GameObject GameOverText;

    private const string HighScoreKey = "BrickBreaker.HighScore";
    private const string HighScoreNameKey = "BrickBreaker.HighScoreName";

    private bool m_Started;
    private bool m_GameOver;
    private int m_Points;
    private int m_HighScore;
    private string m_HighScoreName;

    private InputAction m_LaunchAction;

    void Awake()
    {
        m_LaunchAction = new InputAction("Launch", InputActionType.Button, "<Keyboard>/space");
    }

    void OnEnable()
    {
        m_LaunchAction.Enable();
    }

    void OnDisable()
    {
        m_LaunchAction.Disable();
    }

    void Start()
    {
        m_HighScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        m_HighScoreName = PlayerPrefs.GetString(HighScoreNameKey, "");
        UpdateScoreDisplay();

        const float step = 0.6f;
        int perLine = Mathf.FloorToInt(4.0f / step);

        int[] pointCountArray = { 1, 1, 2, 2, 5, 5 };
        for (int i = 0; i < LineCount; ++i)
        {
            for (int x = 0; x < perLine; ++x)
            {
                Vector3 position = new Vector3(-1.5f + step * x, 2.5f + i * 0.3f, 0);
                Brick brick = Instantiate(BrickPrefab, position, Quaternion.identity);
                brick.PointValue = pointCountArray[i];
                brick.onDestroyed.AddListener(AddPoint);
            }
        }
    }

    private void Update()
    {
        if (!m_Started)
        {
            if (m_LaunchAction.WasPressedThisFrame())
            {
                m_Started = true;
                float randomDirection = Random.Range(-1.0f, 1.0f);
                Vector3 forceDir = new Vector3(randomDirection, 1, 0);
                forceDir.Normalize();

                Ball.transform.SetParent(null);
                Ball.AddForce(forceDir * 2.0f, ForceMode.VelocityChange);
            }
        }
        else if (m_GameOver)
        {
            if (m_LaunchAction.WasPressedThisFrame())
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }
    }

    void AddPoint(int point)
    {
        m_Points += point;

        if (m_Points > m_HighScore)
        {
            m_HighScore = m_Points;
            m_HighScoreName = StartMenuController.PlayerName;

            PlayerPrefs.SetInt(HighScoreKey, m_HighScore);
            PlayerPrefs.SetString(HighScoreNameKey, m_HighScoreName);
            PlayerPrefs.Save();
        }

        UpdateScoreDisplay();
    }

   private void UpdateScoreDisplay()
    {
        ScoreText.text = $"{StartMenuController.PlayerName} - Score: {m_Points}";

        bestScoreText.text = string.IsNullOrEmpty(m_HighScoreName)
            ? "Best Score: None yet"
            : $"Best Score: {m_HighScoreName} - {m_HighScore}";
    }

    public void GameOver()
    {
        m_GameOver = true;
        GameOverText.SetActive(true);
    }
}