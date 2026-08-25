using UnityEngine;

using TMPro;

using UnityEngine.SceneManagement;

using System.Collections;



public class GameManager : MonoBehaviour

{

    public static GameManager instance;

    public float gameSpeed = 5f;



    [SerializeField] private float speedIncrease = 0.15f;

    [SerializeField] private TextMeshProUGUI scoreText;

    [SerializeField] private TextMeshProUGUI highScoreText;



    private float score = 0;

    private float highScore = 0;

    private float initialHighScore = 0;



    [SerializeField] private GameObject winMessageObj;

    [SerializeField] private GameObject fireworksEffect;

    private bool hasBeatenHighScoreThisRun = false;



    [SerializeField] private GameObject staminaBarObj;

    private int stamina = 3;

    private bool isDashing = false;

    private GameObject[] heartCells;



    [SerializeField] private GameObject mainMenuPanel;

    [SerializeField] private GameObject scoreTextObject;

    [SerializeField] private GameObject gameStartMess;

    [SerializeField] private GameObject gameOverMess;



    [SerializeField] private UnityEngine.Rendering.Universal.Light2D globalLight;

    [SerializeField] private Color dayColor = Color.white;

    [SerializeField] private Color nightColor = new Color(0.12f, 0.15f, 0.25f);



    private Transform cameraTransform;

    private Vector3 originalCameraPos;

    private bool isNightTime = false;



    private bool isGamePlaying = false;

    private bool isGameOver = false;



    private void Awake()

    {

        if (instance == null) instance = this;

    }



    void Start()

    {

        highScore = PlayerPrefs.GetFloat("HighScore", 0);

        initialHighScore = highScore;



        if (highScoreText != null)

        {

            highScoreText.text = "High Score: " + Mathf.FloorToInt(highScore);

        }



        if (staminaBarObj != null)

        {

            heartCells = new GameObject[staminaBarObj.transform.childCount];

            for (int i = 0; i < staminaBarObj.transform.childCount; i++)

            {

                heartCells[i] = staminaBarObj.transform.GetChild(i).gameObject;

            }

        }



        if (Camera.main != null)

        {

            cameraTransform = Camera.main.transform;

            originalCameraPos = cameraTransform.localPosition;

        }



        SetupWaitingState();

    }



    void Update()

    {

        HandleStartGameInput();



        if (Input.GetKeyDown(KeyCode.Delete))

        {

            PlayerPrefs.DeleteKey("HighScore");

            highScore = 0;

            initialHighScore = 0;

            highScoreText.text = "High Score: 0";

        }



        if (isGamePlaying)

        {

            UpdateGameSpeed();

            UpdateScore();

            if (Input.GetKeyDown(KeyCode.UpArrow))

            {

                score += 100f;

            }



            if (Input.GetKeyDown(KeyCode.LeftShift) && !isDashing && stamina > 0)

            {

                StartCoroutine(DashRoutine());

            }

        }

    }



    public float GetGameSpeed()

    {

        return isGamePlaying ? gameSpeed : 0f;

    }



    private void UpdateGameSpeed()

    {

        gameSpeed += Time.deltaTime * speedIncrease;

    }



    private void UpdateScore()

    {

        score += Time.deltaTime * 10;

        scoreText.text = "Score: " + Mathf.FloorToInt(score);



        UpdateDayNightCycle();



        if (score > highScore)

        {

            highScore = score;

            highScoreText.text = "High Score: " + Mathf.FloorToInt(highScore);



            if (!hasBeatenHighScoreThisRun && initialHighScore > 0)

            {

                hasBeatenHighScoreThisRun = true;

                StartCoroutine(CelebrationRoutine());

            }

        }

    }



    private void UpdateDayNightCycle()

    {

        if (globalLight == null) return;



        // TỪ 0 ĐẾN 799 ĐIỂM: Game hoàn toàn sáng rõ

        if (score < 800f)

        {

            globalLight.color = dayColor;

            isNightTime = false;

        }

        // TỪ 800 ĐẾN 899 ĐIỂM: Trời sập tối dần cực nhanh (trong vòng 100 điểm)

        else if (score >= 800f && score < 900f)

        {

            float t = Mathf.Clamp01((score - 800f) / 100f);

            globalLight.color = Color.Lerp(dayColor, nightColor, t);

            isNightTime = false;

        }

        // TỪ 900 ĐIỂM TRỞ LÊN: Trời tối hẳn hoàn toàn

        else if (score >= 900f)

        {

            globalLight.color = nightColor;

            isNightTime = true;

        }

    }



    // --- CẬP NHẬT: HÀM GỌI RUNG MÀN HÌNH TỪ 600 ĐIỂM ---

    public void TriggerCameraShake(float duration, float magnitude)

    {

        // Chốt chặn điều kiện mới: Đạt từ 600 điểm trở lên là được phép rung

        if (score >= 600f && cameraTransform != null)

        {

            StartCoroutine(ShakeCameraRoutine(duration, magnitude));

        }

    }



    private IEnumerator ShakeCameraRoutine(float duration, float magnitude)

    {

        float elapsed = 0f;



        while (elapsed < duration)

        {

            float x = Random.Range(-1f, 1f) * magnitude;

            float y = Random.Range(-1f, 1f) * magnitude;



            cameraTransform.localPosition = new Vector3(originalCameraPos.x + x, originalCameraPos.y + y, originalCameraPos.z);

            elapsed += Time.deltaTime;



            yield return null;

        }



        cameraTransform.localPosition = originalCameraPos;

    }



    private IEnumerator CelebrationRoutine()

    {

        if (winMessageObj != null) winMessageObj.SetActive(true);

        if (fireworksEffect != null) fireworksEffect.SetActive(true);



        yield return new WaitForSeconds(5f);



        if (winMessageObj != null) winMessageObj.SetActive(false);

        if (fireworksEffect != null) fireworksEffect.SetActive(false);

    }



    private void SetupWaitingState()

    {

        isGamePlaying = false;

        isGameOver = false;

        hasBeatenHighScoreThisRun = false;

        isNightTime = false;



        Time.timeScale = 0;

        scoreTextObject.SetActive(false);

        gameStartMess.SetActive(true);

        gameOverMess.SetActive(false);



        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);



        if (winMessageObj != null) winMessageObj.SetActive(false);

        if (fireworksEffect != null) fireworksEffect.SetActive(false);



        stamina = 3;

        isDashing = false;

        UpdateStaminaUI();



        if (globalLight != null) globalLight.color = dayColor;

        if (cameraTransform != null) cameraTransform.localPosition = originalCameraPos;

    }



    private void HandleStartGameInput()

    {

        if (isGameOver && Input.GetKeyDown(KeyCode.Return))

        {

            SceneManager.LoadScene(SceneManager.GetActiveScene().name);

            return;

        }



        if (!isGamePlaying && !isGameOver && Input.GetKeyDown(KeyCode.Return))

        {

            StartTheGame();

        }

    }



    public void ClickStartGame()

    {

        if (!isGamePlaying && !isGameOver)

        {

            StartTheGame();

        }

    }



    private void StartTheGame()

    {

        isGamePlaying = true;

        Time.timeScale = 1;

        gameStartMess.SetActive(false);

        scoreTextObject.SetActive(true);



        if (mainMenuPanel != null)

        {

            mainMenuPanel.SetActive(false);

        }

    }



    private void UpdateStaminaUI()

    {

        if (heartCells == null) return;



        for (int i = 0; i < heartCells.Length; i++)

        {

            heartCells[i].SetActive(i < stamina);

        }

    }



    private IEnumerator DashRoutine()

    {

        isDashing = true;

        stamina--;

        UpdateStaminaUI();



        TriggerCameraShake(0.15f, 0.1f);



        float originalSpeed = gameSpeed;

        gameSpeed *= 2f;



        yield return new WaitForSeconds(0.2f);



        gameSpeed = originalSpeed;

        isDashing = false;

    }



    public void RewardStamina()

    {

        if (stamina < 3)

        {

            stamina++;

            UpdateStaminaUI();

        }

    }



    public void GameOver()

    {

        if (isDashing) return;



        isGamePlaying = false;

        isGameOver = true;

        Time.timeScale = 0;

        scoreTextObject.SetActive(false);



        if (winMessageObj != null) winMessageObj.SetActive(false);

        if (fireworksEffect != null) fireworksEffect.SetActive(false);



        gameOverMess.SetActive(true);



        PlayerPrefs.SetFloat("HighScore", highScore);

        PlayerPrefs.Save();

    }
    public void RestartGame()
    {
        // Load lại scene hiện tại để bắt đầu lại từ đầu
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}