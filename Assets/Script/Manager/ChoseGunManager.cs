using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class ChoseGunManager : MonoBehaviour
{
    public Transform shopContent;
    public GameObject buttonPrefab;
    public GameObject buttonUpdate;
    public List<GameObject> ListGun;
    public Transform listContent;
    public TMP_Text countGun;
    public TMP_Text gem;
    public TMP_Text type;
    public TMP_Text pinkGem;
    public TMP_Text totalPin;
    public UnityEngine.Sprite background5;
    public UnityEngine.Sprite background0;
    public UnityEngine.UI.Image background;

    int count = 0;
    public List<RawImage> ListLockImg;
    // Start is called before the first frame update
    void Start()
    {
        PlayerPrefs.SetInt(keyForData.level_key, 8);
        
        SpawnGunShop();
        TextCount();
        //PlayerPrefs.SetInt(keyForData.gem_key, 9000);
        pinkGem.text = PlayerPrefs.GetInt(keyForData.gem_key).ToString();
        totalPin.text=PlayerPrefs.GetInt(keyForData.pin_key).ToString();
        int i = PlayerPrefs.GetInt(keyForData.level_key);
        if (i > 5)
        {
            background.sprite = background5;
            return;
        }
        else
        {
            background.sprite = background0;
        }
        Debug.Log(i);
        for (int j=0; j<ListLockImg.Count;j++)
        {
            ListLockImg[j].gameObject.SetActive(true);
        }
        ListLockImg[i-1].gameObject.SetActive(false);
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void SpawnGunShop()
    {
        int i = 0;
        int level= PlayerPrefs.GetInt(keyForData.level_key);
        if (level > 5)
        {
            level = 5;
        }
        foreach (GameObject tower in GunUseManager.instance.listGunUse)
        {
            GameObject shop = Instantiate(buttonPrefab, shopContent);
            towerBuy towerBuy = shop.GetComponent<towerBuy>();
            towerGun towerToGun= tower.GetComponent<towerGun>();
            if (i <= level * 2 - 1)
            {
                towerToGun.isUnclock = true;
            }
            if (towerBuy != null)
            {
                towerBuy.addIfShop(tower);
                towerBuy.changeLock(towerToGun);
            }
            
            UnityEngine.UI.Button btn = shop.GetComponent<UnityEngine.UI.Button>();
            btn.onClick.RemoveAllListeners();
            GameObject tempTower = tower; // Biến tạm để tránh lỗi closure
            btn.onClick.AddListener(() => ChoseGun(tempTower,towerBuy));
            i++;
        }
    }
    public void TextCount()
    {
        countGun.text = $"{count}/5";
    }
    public void ChoseGun(GameObject tower, towerBuy script)
    {
        towerGun towerScript = tower.GetComponent<towerGun>();
        TowerInfPopup.instance.SetPopup(towerScript);
        setButton(towerScript,script);
        script.changeImange();
        Debug.Log(towerScript.isUnclock);
        if (script.isChose || !towerScript.isUnclock )
        {
            
            return;
        }
        if (count >= 5)
        {
            return;
        }
       
        script.isChose = true;
        SoundManager.PlaySound(SoundManager.Sound.buyTower);
        ChoseGunUse.instance.GunToUse.Add(tower);
        count++;
        TextCount();
        GameObject shop = Instantiate(buttonPrefab, listContent);
        towerBuy towerBuy = shop.GetComponent<towerBuy>();
        script.shopButton=shop;
        if (towerBuy != null)
        {
            towerBuy.addIfShop(tower);
        }
        UnityEngine.UI.Button btn = shop.GetComponent<UnityEngine.UI.Button>();
        btn.onClick.RemoveAllListeners();
        GameObject tempTower = tower;
        btn.onClick.AddListener(() => RemoveGun(tempTower, script));
    }
    public void RemoveGun(GameObject tower, towerBuy script)
    {
        count--;
        TextCount();
        script.isChose = false;
        ChoseGunUse.instance.GunToUse.Remove(tower);
        Destroy(script.shopButton);
        SoundManager.PlaySound(SoundManager.Sound.ClickClose);
    }
    public void ChangeScence()
    {
        SoundManager.PlaySound(SoundManager.Sound.ClickClose);
        SceneManager.LoadScene("battle");
    }
    public void setButton(towerGun script, towerBuy scriptBuy)
    {
        if (script.isUnclock)
        {
            type.text = "Update";
            gem.text = script.data.cointUpdate.ToString();

        }
        else
        {
            type.text = "";
            gem.text = "";
        }
        
        UnityEngine.UI.Button btn = buttonUpdate.GetComponent<UnityEngine.UI.Button>();
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(() => Unlock(script,scriptBuy) );
    }
    public void Unlock(towerGun script,towerBuy scriptBuy)
    {
        int gem = PlayerPrefs.GetInt(keyForData.gem_key);
        if(script.data.cointUpdate<=gem)
        {
            gem -= (int)script.data.cointUpdate;
            SaveManager.instance.saveGif(gem,keyForData.gem_key);
            pinkGem.text = PlayerPrefs.GetInt(keyForData.gem_key).ToString();
            if (script.isUnclock)
            {
                script.data.Damage += (int)(script.data.Damage * 0.1);
                script.data.MaxHp += (int)(script.data.MaxHp * 0.5);
            }
            script.isUnclock = true;
            scriptBuy.changeLock(script);
            setButton(script, scriptBuy);
            TowerInfPopup.instance.SetPopup(script);
        }
    }
}
