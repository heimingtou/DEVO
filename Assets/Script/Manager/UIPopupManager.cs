using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIPopupManager : MonoBehaviour
{
    public static UIPopupManager instance;
    //public GameObject popupWin;
    //public GameObject popupLose;
    public GameObject popupGif;
    //public TMP_Text gemText;
    //public TMP_Text pinText;
    public Sprite[] ListGif;
    public Image gif1;
    public Image gif2;
    int level;
    public void Awake()
    {
        instance = this;

    }
    public void Start()
    {
        level = PlayerPrefs.GetInt(keyForData.level_key);
    }
    // Start is called before the first frame update
    //public void WinPopup()
    //{
    //    popupWin.SetActive(true);

    //}
    //public void LosePopup()
    //{
    //    popupLose.SetActive(true);
    //}
    //public void GifPopup()
    //{
    //    popupGif.SetActive(true);
    //    popupWin.SetActive(false);

    //}
    public void ChangeScence()
    {
        Time.timeScale = 1;
        if (level <= 5)
            SceneManager.LoadScene("story");
        else
            SceneManager.LoadScene("ChoseGun");
        
    }
    public void Gif()
    {
       
        if (level >= 5)
        {
            gif1.gameObject.SetActive(false);
            gif2.gameObject.SetActive(false);
            return;
        }
        gif1.sprite = ListGif[level*2 - 1];
        gif2.sprite = ListGif[level*2-2];
        Debug.Log("xuat qua tang");
    }
}
