using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    // Method to load a new scene
    public void LoadScene(string sceneName)
    {
        if (sceneName == "WorldGenerator")
        {
            Cursor.visible = false;
        }
        else
        {
            Cursor.visible = true;
        }
        SceneManager.LoadScene(sceneName);
    }
}
