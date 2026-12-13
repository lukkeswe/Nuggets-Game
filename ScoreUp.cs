using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScoreUp : MonoBehaviour
{
    Text result;
    static int score = 0;
    [SerializeField] private int levelClear = 20;
    [SerializeField] private Image nuggetPrefab;
    [SerializeField] private RectTransform canvas;
    [SerializeField] private float nuggetLifetime = 1f;

    private SceneLoader loader;
    private GameManager gameManager;
    private static ScoreUp instance;

    // Start is called before the first frame update
    void Start()
    {
        score = 0;
        instance = this;

        loader = FindObjectOfType<SceneLoader>();

        GameObject obj = GameObject.Find("txtScore");
        if (obj != null)
        {
            result = obj.GetComponent<Text>();
        }

        if (gameManager == null)
        {
            gameManager = FindObjectOfType<GameManager>();
        }
    }

    public static void scoreUp()
    {
        score++;

        if (instance != null)
        {
            instance.SpawnNugget();
        }
    }

    private void SpawnNugget()
    {
        if (nuggetPrefab == null || canvas == null)
        {
            Debug.LogWarning("Nugget Prefab or Canvas is missing!");
            return;
        }

        Image nugget = Instantiate(nuggetPrefab, canvas);
        RectTransform rect = nugget.rectTransform;

        // Nugget size
        float nuggetSize = 48f; // Size of the nugget in pixels

        // Position the nugget in the upper-right corner.
        rect.anchorMin = new Vector2(1f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(1f, 1f);

        // Configure the nugget's size.
        rect.sizeDelta = new Vector2(nuggetSize, nuggetSize);

        // Stack nuggets in a row
        int index = canvas.childCount - 1; // Get the index of the newly spawned nugget
        float spacing = -48f; // Space between nuggets

        int column = index;
        int row = 0;

        rect.anchoredPosition = new Vector2(
            -200f + index * (nuggetSize + spacing),
            -100f
        );

        float rotationAngle = -15f - (index * 25f);
        rect.localEulerAngles = new Vector3(0f, 0f, rotationAngle);

        //StartCoroutine(AnimateNugget(nugget));
    }

    private IEnumerator AnimateNugget(Image nugget)
    {
        CanvasGroup group = nugget.GetComponent<CanvasGroup>();

        if (group == null)
        {
            group = nugget.gameObject.AddComponent<CanvasGroup>();
        }

        RectTransform rect = nugget.rectTransform;
        float elapsed = 0f;

        while (elapsed < nuggetLifetime)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / nuggetLifetime);

            // Pop in, then shrink and fade away.
            float scale = progress < 0.2f
                ? Mathf.Lerp(0.5f, 1.2f, progress / 0.2f)
                : Mathf.Lerp(1.2f, 0.7f, (progress - 0.2f) / 0.8f);

            rect.localScale = Vector3.one * scale;
            group.alpha = 1f - progress;

            yield return null;
        }

        Destroy(nugget.gameObject);
    }


    // Update is called once per frame
    void Update()
    {
        if (result != null)
        {
            result.text = "Score: " + score + " / " + levelClear;
        }
        
        
        if (score >= levelClear)
        {
            StartCoroutine(PlaySoundAfterDelay(1.5f));
        }
    }

    private IEnumerator PlaySoundAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        gameManager.PlayWinSound();
        StartCoroutine(LoadSceneAfterDelay("Restart", 2f));
    }

    private IEnumerator LoadSceneAfterDelay(string sceneName, float delay)
    {
        yield return new WaitForSeconds(delay);
        loader.LoadScene(sceneName);
    }
}
