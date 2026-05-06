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
        
        if (booster == null)
        {
            Debug.Log("NULL");
        }
        boosterImg.sprite = booster.sprite;
        count.text = booster.count.ToString();
    }
    public void changeCount(int countBooster)
    {
        count.text = countBooster.ToString();
    }
}
