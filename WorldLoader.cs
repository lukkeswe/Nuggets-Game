using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class WorldLoader : MonoBehaviour
{
    public GameObject loadingScreen;
    public Slider progressBar;
    public TMP_Text loadingText;

    private IEnumerator Start()
    {
        loadingScreen.SetActive(true);

        yield return null;

        yield return GenerateWorld();

        loadingScreen.SetActive(false);
    }

    private IEnumerator GenerateWorld()
    {
        loadingText.text = "Generating terrain...";
        progressBar.value = 0.0f;

        GenerateTerrain();

        progressBar.value = 0.25f;
        yield return null;

        loadingText.text = "Generating vegetation...";

        GenerateVegetation();

        progressBar.value = 0.50f;
        yield return null;

        loadingText.text = "Generating items...";

        GenerateItems();

        progressBar.value = 0.75f;
        yield return null;

        loadingText.text = "Generating trees...";

        GenerateTrees();

        progressBar.value = 1.0f;
        yield return null;
    }

    private void GenerateTerrain()
    {
        // Your terrain generation
    }

    private void GenerateVegetation()
    {
        // Your vegetation generation
    }

    private void GenerateItems()
    {
        // Your item generation
    }

    private void GenerateTrees()
    {
        // Your tree generation
    }
}