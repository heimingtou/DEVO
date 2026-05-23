using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class towerBuy : MonoBehaviour
{
    public Image towerImg;
    public Image element;
    public TMP_Text Price;
    public bool isChose;
    public GameObject shopButton;
    public Image unlock;
    public Color green;
    public Color white;
    public Image frameImg;
    public bool isChangeColor=false;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    // thong tin tren button mua hang
    public void addIfShop(GameObject tower)
    {
        SpriteRenderer sr= tower.GetComponent<SpriteRenderer>();
        tower towerGun= tower.GetComponent<tower>();
        towerImg.sprite = sr.sprite;
        element.sprite = elementManager.instance.getSpriteElement(towerGun.data.element);
        Price.text = towerGun.data.cost.ToString();
    }
    public void changeLock(towerGun script)
    {
        if(!script.isUnclock)
        unlock.gameObject.SetActive(true);
        else unlock.gameObject.SetActive(false);
    }
    public void changeImange()
    {
        if(!isChangeColor)
        frameImg.color = green;
        StartCoroutine(RunForOneSecond());
    }
    IEnumerator RunForOneSecond()
    {
        isChangeColor = true;
        float timer = 0f;
        while (timer < 1f)
        {
            timer += Time.deltaTime;
            yield return null; // Chờ đến frame tiếp theo
        }
        frameImg.color = white;
        isChangeColor = false;
       // Debug.Log("Đã hết 1 giây, dừng chạy!");
    }
}
