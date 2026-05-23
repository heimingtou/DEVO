using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;
//using static UnityEditor.Rendering.FilterWindow;

public class boosterBuy : MonoBehaviour
{
    public UnityEngine.UI.Image boosterImg;
    public TMP_Text count;
    public int countItem;
    //public static boosterBuy instance;
    private void Awake()
    {
       // instance = this;
    }
    // Start is called before the first frame update
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void addIfShop(baseBoom booster)
    {
        countItem = booster.count;
        if (booster == null)
        {
           
        }
        boosterImg.sprite = booster.sprite;
        count.text = booster.count.ToString();
    }
    public void changeCount()
    {
        countItem--;
        count.text = countItem.ToString() ;
    }
    public bool CheckCount()
    {
        if (countItem > 0)
        {
            return true;
        }
        else
            return false;
    }
}
