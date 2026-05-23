using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NextWave : MonoBehaviour
{
    public Image nextWave;
    public TMP_Text text;
    public static NextWave instance;
    public void Awake()
    {
        instance = this;
    }
    // Start is called before the first frame update
    public void ChangeWave(string textWave)
    {
        Color temp=nextWave.color;
        temp.a=0.5f;
        nextWave.color=temp;
        text.text = textWave;
    }
    public void NextWaves(string textWave)
    {
        Color temp = nextWave.color;
        temp.a = 1f;
        nextWave.color = temp;
        text.text = textWave;
    }
}
