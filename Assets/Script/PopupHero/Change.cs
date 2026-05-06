using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Change : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject popupLevel;
    public GameObject Guid;

    public GameObject tutorialPopup;
    public void OpenTutorial()
    {

        tutorialPopup.SetActive(true);
    }
    public void OpenPopup()
    {
        popupLevel.SetActive(true);
    }
    public void ClosePopup()
    {
        popupLevel.SetActive(false);
    }
    public void GoFire()
    {
        PlayerPrefs.SetInt("IsAfterBattle", 0);
        if (PlayerPrefs.GetInt(keyForData.level_key) != 3)
            return;
        SceneManager.LoadScene("story");
        PlayerPrefs.SetString(keyForData.map_key, "fire");
        Time.timeScale = 1;
    }
    public void GoWood()
    {
        PlayerPrefs.SetInt("IsAfterBattle", 0);
        if (PlayerPrefs.GetInt(keyForData.level_key) != 1)
            return;
        SceneManager.LoadScene("story");
        PlayerPrefs.SetString(keyForData.map_key, "Wood");
        Time.timeScale = 1;
    }
    public void GoMetal()
    {
        PlayerPrefs.SetInt("IsAfterBattle", 0);
        if (PlayerPrefs.GetInt(keyForData.level_key) != 2)
            return;
        SceneManager.LoadScene("story");
        PlayerPrefs.SetString(keyForData.map_key, "Metal");
        Time.timeScale = 1;
    }
    public void GoWater()
    {
        PlayerPrefs.SetInt("IsAfterBattle", 0);
        if (PlayerPrefs.GetInt(keyForData.level_key) != 4)
            return;
            SceneManager.LoadScene("story");
        PlayerPrefs.SetString(keyForData.map_key, "water");
        Time.timeScale = 1;
    }
    public void GoEarth()
    {
        PlayerPrefs.SetInt("IsAfterBattle", 0);
        if (PlayerPrefs.GetInt(keyForData.level_key) != 5)
            return;
        SceneManager.LoadScene("story");
        PlayerPrefs.SetString(keyForData.map_key, "Earth");
        Time.timeScale = 1;
    }
    public void GoMenu()
    {
        SceneManager.LoadScene("Menu");
        Time.timeScale = 1;
    }
    public void GoIntro()
    {
        if (PlayerPrefs.HasKey(keyForData.level_key))
            SceneManager.LoadScene("ChoseGun");
        else
           { SceneManager.LoadScene("Intro");
            SaveManager.instance.LevelOfUser(1);
        }
        Time.timeScale = 1;
    }
    public void GoChoseGun()
    {
        SceneManager.LoadScene("ChoseGun");
        Time.timeScale = 1;
    }
    public void OpenGuid()
    {
        Guid.SetActive(true);
    }
    public void CloseGuid()
    {
        Guid.SetActive(false);
    }
}
