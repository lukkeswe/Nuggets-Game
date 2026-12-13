using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoadingScreen : MonoBehaviour
{
    public MapManager mapManager;

    public Slider progressBar;
    public TMP_Text loadingText;
    public TMP_Text staticText;

    private void Start()
    {
        StartCoroutine(AnimationLoadingText());
    }

    void Update()
    {
        progressBar.value = mapManager.generationProgress;
        loadingText.text = mapManager.generationStatus;
    }

    private IEnumerator AnimationLoadingText()
    {
        string[] states = { "Loading", "Loading.", "Loading..", "Loading..." };

        int index = 0;

        while (true)
        {
            staticText.text = states[index];
            index++;

            if (index >= states.Length)
            {
                index = 0;
            }
            yield return new WaitForSeconds(0.5f);
        }
    }
}