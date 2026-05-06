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
    public void Awake()
    {
        instance = this;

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
        SceneManager.LoadScene("story");
        Time.timeScale = 1;
    }
    public void Gif()
    {
        int level = PlayerPrefs.GetInt(keyForData.level_key);
        gif1.sprite = ListGif[level - 1];
        gif2.sprite = ListGif[level];
        Debug.Log("xuat qua tang");
    }
}
