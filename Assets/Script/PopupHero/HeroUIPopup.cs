//using Microsoft.Unity.VisualStudio.Editor;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class HeroUIPopup : MonoBehaviour
{
    public static HeroUIPopup instance;
    
    // Start is called before the first frame update
    public TMP_Text damage;
    public TMP_Text range;
    public TMP_Text level;
    public TMP_Text Ldamage;
    public TMP_Text Lrange;
    public TMP_Text Llevel;
    public TMP_Text price;
    public TMP_Text sell;
    public UnityEngine.UI.Image Icon;
    public UnityEngine.UI.Image IconElement;
    public GameObject target;
    public bool isShow=false;

    private void OnDisable()
    {
        // Lệnh này giết chết TOÀN BỘ Tween đang dính trên người con Enemy này
        transform.DOKill();
    }
    public void Awake()
    {
        instance = this;
        isShow = false;
    }
    public void SetUp( GameObject targetTower)
    {
        towerGun targetSprite = target.GetComponent<towerGun>();
        SpriteRenderer sr= targetSprite.GetComponent<SpriteRenderer>();
        Sprite element = elementManager.instance.getSpriteElement(targetSprite.data.element);
        Icon.sprite=sr.sprite;
        IconElement.sprite=element;
        damage.text = targetSprite.currentDamage.ToString();
        range.text = (Mathf.Round(targetSprite.currentRange*target.transform.localScale.x*100)/100).ToString();
        level.text = (targetSprite.currentLevel+1).ToString();
        if(targetSprite.currentLevel==targetSprite.updateRange.Count-1)
        {
            Ldamage.text ="";
            Lrange.text = "";
            Llevel.text = "";
            price.text = "";
            
        }
        else
       { Ldamage.text = targetSprite.Ndamge.ToString();
        Lrange.text = (Mathf.Round((targetSprite.Nrange)* target.transform.localScale.x*100)/100).ToString();
        Llevel.text = (targetSprite.currentLevel + 2f).ToString();
        price.text = targetSprite.currentCost.ToString();
           
        }
        sell.text = ((int)targetSprite.currentCost / 2).ToString();
        target =targetTower;
        //Debug.Log("set popup");
    }
    public void updateLevel()
    {
            towerGun targetSprite = target.GetComponent<towerGun>();
        if (targetSprite.currentLevel == targetSprite.updateRange.Count - 1)
            return;
            if (gameManager.instance.coin>=targetSprite.currentCost && targetSprite.currentLevel<targetSprite.updateRange.Count)
       {
        gameManager.instance.changeCost(targetSprite.currentCost * -1);
        targetSprite.UpdateLevel();
            SetUp(target);
            SoundManager.PlaySound(SoundManager.Sound.update);
        }
    }
    public void sellGun()
    {
        float cost = float.Parse(sell.text);
        gameManager.instance.changeCost(cost);
        towerGun towerScript = target.GetComponent<towerGun>();
        towerScript.Trippod.occupie = false;
        Destroy(target);
        closePopup();
    }
    public void closePopup()
    {
        transform.DOScale(Vector3.zero, 0.5f);
        target = null;
        isShow = false;
    }
    public void showPopup()
    {
        transform.DOScale(Vector3.one, 0.5f);
        isShow = true;

    }
    public void SetPopup(GameObject towerToClick)
    {
        tower targetSprite = towerToClick.GetComponent<tower>();
       // Debug.Log("bat tat popup");
       if(!isShow)
        {
            target = towerToClick;
            targetSprite.circleRange.SetActive(true);
            SetUp(target);
            showPopup();
        }
       else if(isShow && target!=towerToClick)
        {
            targetSprite.circleRange.SetActive(true);
            tower targetScript = target.GetComponent<tower>();
            targetScript.circleRange.SetActive(false);
            target = towerToClick;
            SetUp(target);
        }
       else if (isShow && target == towerToClick)
        {
            targetSprite.circleRange.SetActive(false);
            closePopup();
        }
    }
    private void Update()
    {
     
    }
    private void Start()
    {
        transform.localScale=new Vector3(0,0,0) ;
    }
}
