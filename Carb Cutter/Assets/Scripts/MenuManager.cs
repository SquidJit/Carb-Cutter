using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{


public void StartGame()
{
    int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
    if (SceneManager.sceneCountInBuildSettings > nextSceneIndex)
    {
        SceneManager.LoadScene(nextSceneIndex);
    }
}

public void OpenCustomize()
    {
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 2;
        if (SceneManager.sceneCountInBuildSettings > nextSceneIndex)
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
    }

    public void CloseCustomize()
    {
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex - 2;
        if (SceneManager.sceneCountInBuildSettings > nextSceneIndex)
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
    }

    public void ExitGame()
    {
        Application.Quit();
    }

}

