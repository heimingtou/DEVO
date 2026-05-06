using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class tutorialManager : MonoBehaviour
{
    public Sprite[] img;
    int i = 0;
    public Image imgTutorial;
    
    // Start is called before the first frame update
    void Start()
    {
        
    }
    void ChangeImg()
    {
        imgTutorial.sprite = img[i];
    }
    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void CloseTutorial()
    {
        i = 0;
        ChangeImg();
        gameObject.SetActive(false);
        
    }

    public void UpIndex()
    {
        if (i == img.Length - 1)
        {
            i = 0;
        }
        else
            i++;
        ChangeImg();
    }
    public void DownIndex()
    {
        if (i == 0)
        {
            i = img.Length - 1;
        }
        else
            i--;
        ChangeImg();
    }
}
