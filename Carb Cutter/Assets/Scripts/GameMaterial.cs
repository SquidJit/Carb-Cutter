using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class GameMaterial : MonoBehaviour
{
    public Material[] bgMat;
    public GameObject bg;
    private int bgNumber;
    public int unlockedNumber;
    public GameObject equipButton;
    public GameObject unlockedImage;
    public TMP_Text unlockText;
 

    public void Start()
    {
        bgNumber = 0;

        bg.GetComponent<MeshRenderer>().material = bgMat[0];

        Unlocked();
        

    }
    public void Update()
    {
        bg.GetComponent<MeshRenderer>().material = bgMat[bgNumber];
        Unlocked();

        unlockText.text = "Need" + " " + (unlockedNumber) + " " + "points to unlock this";

    }

    public void NextBackground()
    {
        if (bgNumber < 19)
        {
            bgNumber++;
            Debug.Log(bgNumber);
        }
        

    }

    public void PrevBackground() 
    {
        if (bgNumber > 0)
        {
            bgNumber--;
            Debug.Log(bgNumber);
        }
    }

    public void EquipButton()
    {
        PlayerPrefs.SetInt("Background", bgNumber);
    }

    public void Unlocked()
    {
        unlockedNumber = bgNumber * 50;

        if (PlayerPrefs.GetInt("HighScore", 0) >= unlockedNumber)
        {
            unlockedImage.SetActive(false);
            equipButton.SetActive(true);
            unlockText.enabled = false;
        }
        else
        {
            unlockedImage.SetActive(true);
            equipButton.SetActive(false);
            unlockText.enabled = true;
        }
    }

}
