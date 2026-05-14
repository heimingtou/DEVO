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
    int level;
    public void Start()
    {
        level = PlayerPrefs.GetInt(keyForData.level_key);
    }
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
        if (level == 3)
        {
            PlayerPrefs.SetString(keyForData.map_key, "fire");
            Time.timeScale = 1;
            SceneManager.LoadScene("story");
        }
        else if (level > 5)
            SceneManager.LoadScene("fire");
        else
            return;
       
    }
    public void GoWood()
    {
        PlayerPrefs.SetInt("IsAfterBattle", 0);
        if (level == 1)
         { SceneManager.LoadScene("story");
            PlayerPrefs.SetString(keyForData.map_key, "Wood");
            Time.timeScale = 1;
        }
        else if (level > 5)
            SceneManager.LoadScene("Wood");
        else
            return;
           
    }
    public void GoMetal()
    {
        PlayerPrefs.SetInt("IsAfterBattle", 0);
        if (level== 2)
            {
            PlayerPrefs.SetString(keyForData.map_key, "Metal");
            Time.timeScale = 1;

            SceneManager.LoadScene("story"); }
        else if (level > 5)
            SceneManager.LoadScene("Metal");
        else
            return;
      
    }
    public void GoWater()
    {
        PlayerPrefs.SetInt("IsAfterBattle", 0);
        if (level == 4)
        {
            SceneManager.LoadScene("story");
            PlayerPrefs.SetString(keyForData.map_key, "water");
            Time.timeScale = 1;
        }
        else if (level > 5)
        {
            SceneManager.LoadScene("water");
        }
        else
            return;
            
    }
    public void GoEarth()
    {
        Time.timeScale = 1;
        PlayerPrefs.SetInt("IsAfterBattle", 0);
        if (level == 5)
        {
            SceneManager.LoadScene("story");
            PlayerPrefs.SetString(keyForData.map_key, "Earth");

        }
        else if (level > 5)
        {
            SceneManager.LoadScene("Earth");
        }
        else
            return;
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
