using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager instance;
    public void Awake()
    {
       
            instance = this;
    }
    public void saveGif(int gif, string key_gif)
    {
        PlayerPrefs.SetInt(key_gif, gif);
    }
    public void CointToBuy(int coint)
    {
        int totalCoint = PlayerPrefs.GetInt(keyForData.Cost_key);
        totalCoint -= coint;
        PlayerPrefs.SetInt(keyForData.Cost_key, totalCoint);
    }
    public void LevelOfUser(int Level)
    {
        PlayerPrefs.SetInt(keyForData.level_key,Level);
    }
    // Start is called before the first frame update
    //public void saveWood(int wood)
    //{
    //    PlayerPrefs.SetInt(keyForData.Wood_key, wood);
    //    PlayerPrefs.Save();

    //}
    //public void saveStone(int stone)
    //{
    //    PlayerPrefs.SetInt(keyForData.Stone_key, stone);
    //    PlayerPrefs.Save();
    //}
}
