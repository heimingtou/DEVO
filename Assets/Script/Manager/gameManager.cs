using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Drawing;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class gameManager : MonoBehaviour
{
    tower towerToBuilding;
    
    /* UI Text*/
    public TMP_Text Text; // coin Text
    public TMP_Text TextWave;
    public TMP_Text TextHp;
    /*GameObjec*/
    public GameObject listTrippod;
    public GameObject rangeCircle;
    public Transform shopContent;    // Kéo cái 'ShopContent' (có Layout Group) vào đây
    public Transform shopBooster;   // shop Booster
    public GameObject buttonPrefab; // Kéo Prefab nút bấm tháp vào đây
    public GameObject boosterPrefab; // prefab booster
    public cursorCustom cursorCustom;

    /*Object UI*/
    public GameObject popupWin;
    public GameObject popupLose;
    public GameObject popupStop;
    public GameObject ShopBooster;
    public Sprite upTime;
    public Sprite downTime;
    public UnityEngine.UI.Image buttonDoubleTime;

    /*Object VFX*/
    public GameObject levelUp;
  //  public GameObject HpObject; // object thanh mau
    public Tripod[] tripods;
    public List<baseBoom> BoosterList;
    baseBoom boomToBuy;
    GameObject towerToBuild;
    /*chi so*/
    float localScaleHp;
    float maxDistance=3f;
    public elementType elementType;
    public float coin=200;
    public float hpPlayer;
    public float MaxHp = 100;
    

    public bool isChosingGun=false;
    // Start is called before the first frame update
    public static gameManager instance;
    public void Awake()
    {
       
        instance = this;
       

        hpPlayer = MaxHp;
        towerToBuild = null;
        //waveLevel = 10; // sau nay thay bang thong so cua man choi
        // countWave = 0;
        //Debug.Log("countWaveManager: " + LevelManager.instance.countWave);
        //Debug.Log("waveForLevelManager: " + LevelManager.instance.waveForLevel);
       
        //localScaleHp=HpObject.transform.localScale.x;
    }
    void Start ()
    {
       
        Debug.Log("bat dau");
        showWave();
        popupWin.transform.localScale = Vector3.zero;
        popupLose.transform.localScale = Vector3.zero;
        Text.text = coin.ToString();
        TextHp.text = $"{hpPlayer}/{MaxHp}";
        SpawnBoosterShop();
        SpawnGunShop();
        Debug.Log("start now");
    }

    // Update is called once per frame
    void Update()
    {
        if (EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }
        Vector3 MousePostition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Tripod nearlestTile = null;
        MousePostition.z = 0;
        if (towerToBuilding != null)
        {
            float nearlestDistance = maxDistance;
            foreach (Tripod tripod in tripods)
            {
                Vector3 diff = tripod.transform.position - MousePostition;

                // Chia sự sai lệch cho lossyScale của cha/ông nội để đưa về hệ quy chiếu 1:1
                // Giả sử tripod.transform.parent là nơi chịu ảnh hưởng scale
                diff.x /= tripod.transform.lossyScale.x;
                diff.y /= tripod.transform.lossyScale.y;

                // Tính độ dài vector sau khi đã "chống méo"
                float dis = diff.sqrMagnitude;
                tripod.rend.color = tripod.none;
                //float dis = Vector3.Distance(tripod.transform.position, MousePostition);
                if (dis <= nearlestDistance  && !tripod.occupie)
                {
                    nearlestDistance = dis;
                    nearlestTile = tripod;
                   
                } 
            }
        }
        if(nearlestTile!=null)
        {
            Debug.Log("bat duoc vi tri gan");
            cursorCustom.transform.position = nearlestTile.transform.position;
            nearlestTile.rend.color = nearlestTile.green;
        }

        /*huy thap khi muon mua nua*/
        if (Input.GetMouseButtonDown(0) && nearlestTile == null && towerToBuilding != null)
        {
            towerToBuilding = null;
            towerToBuild = null;
            isChosingGun = false;
            listTrippod.SetActive(false);
            cursorCustom.gameObject.SetActive(false); // Ẩn con trỏ tùy chỉnh
            UnityEngine.Cursor.visible = true;
            boomToBuy = null;
        }

        if (Input.GetMouseButtonDown(0) && towerToBuilding != null && nearlestTile!=null && towerToBuild!=null )
        {
            changeCost(towerToBuilding.data.cost * (-1f));
            isChosingGun = false;
            GameObject towerBuilding= Instantiate(towerToBuild.gameObject, nearlestTile.transform.position,Quaternion.identity);
            towerGun towerScript= towerBuilding.GetComponent<towerGun>();
            listTrippod.SetActive(false);
            nearlestTile.occupie = true;
            towerScript.Trippod = nearlestTile;
            towerToBuilding = null;
            cursorCustom.gameObject.SetActive(false); // Ẩn con trỏ tùy chỉnh
            UnityEngine.Cursor.visible = true;
            towerToBuild = null; 
        }
        if(Input.GetMouseButtonDown(0) && boomToBuy != null)
        {

            Instantiate(boomToBuy.gameObject, MousePostition, Quaternion.identity) ;
            boomToBuy = null; 
            cursorCustom.gameObject.SetActive(false);
            UnityEngine.Cursor.visible = true;
            isChosingGun = false;
        }
    }
    public void BuyTower( GameObject towerPrefab)
    {
        if (isChosingGun )
            return;
        tower tower=towerPrefab.GetComponent<tower>();
        if (tower.data.cost<=coin)
       {
            isChosingGun = true;
            SoundManager.PlaySound(SoundManager.Sound.buyTower);
            cursorCustom.gameObject.SetActive(true);
            listTrippod.SetActive(true);
            cursorCustom.GetComponent<SpriteRenderer>().sprite = tower.GetComponent<SpriteRenderer>().sprite;
        rangeCircle.SetActive(true);
        rangeCircle.transform.localScale = new Vector3(tower.data.Range * 2*tower.transform.localScale.x, tower.data.Range * 2 * tower.transform.localScale.x, 1);
        UnityEngine.Cursor.visible = false; // duong dan chinh xac cua cursor
        towerToBuilding = tower;
        //changeCost(tower.data.cost * (-1f));
            //Debug.Log("so tien phai tra"+ tower.data.cost);
        towerToBuild = towerPrefab;
        }
       
    }
   
    public void buyBooster(baseBoom booster)
    {
        if (isChosingGun)
            return;
        baseBoom script= booster.GetComponent<baseBoom>();
        if(booster.boosterUi.CheckCount())
       {
            isChosingGun = true;
            cursorCustom.gameObject.SetActive(true);
        cursorCustom.GetComponent<SpriteRenderer>().sprite= script.GetComponent<SpriteRenderer>().sprite;
        rangeCircle.SetActive(true);
        rangeCircle.transform.localScale= new Vector3(script.range*2,script.range*2, 1);
        UnityEngine.Cursor.visible = false;
         boomToBuy = booster;
         //script.count--;
         booster.boosterUi.changeCount();
       // boosterBuy.instance.changeCount(script.count);
        }
    }
    public void changeCost(float addCoint)
    {
       
        coin += addCoint;
        //Debug.Log(coin);
        PlayerPrefs.SetFloat(keyForData.Cost_key, coin);
        Text.text = coin.ToString();
    }
    public void SpawnGunShop()
    {
        List<GameObject> listGunUse = ChoseGunUse.instance.GunToUse;
        foreach (GameObject tower in listGunUse)
        {
            GameObject shop = Instantiate(buttonPrefab,shopContent);
            towerBuy towerBuy=shop.GetComponent<towerBuy>();
            if(towerBuy != null )
            {
                towerBuy.addIfShop(tower);
            }
            UnityEngine.UI.Button btn = shop.GetComponent<UnityEngine.UI.Button>();
            btn.onClick.RemoveAllListeners();
            GameObject tempTower = tower; // Biến tạm để tránh lỗi closure
            btn.onClick.AddListener(() => BuyTower(tempTower));
        }
    }
    public void SpawnBoosterShop()
    {
        foreach (baseBoom booster in BoosterList)
        {
            if (BoosterList.Count > 0)
            {
               //// Debug.Log("boosterList okk");
            }
            else
            {
                //Debug.Log("boosterList noneokk");
            }
                GameObject shop = Instantiate(boosterPrefab, shopBooster);
            boosterBuy boosterBuy = shop.GetComponent<boosterBuy>();
            if (boosterBuy != null)
            {
                if (booster == null)
                {
                   // Debug.Log("Null o spawn");
                }
                boosterBuy.addIfShop(booster);
                booster.boosterUi= boosterBuy;
            }
            UnityEngine.UI.Button btn = shop.GetComponent<UnityEngine.UI.Button>();
            btn.onClick.RemoveAllListeners();
            baseBoom tempTower = booster; // Biến tạm để tránh lỗi closure
            btn.onClick.AddListener(() => buyBooster(tempTower));
        }
    }
    public void  changeHp(float damage)
    {

        //float Decrease = HpObject.transform.localScale.x-(damage / (MaxHp * localScaleHp));

        //if(Decrease>=0)
        //{ HpObject.transform.localScale = new Vector3( Decrease, HpObject.transform.localScale.y, HpObject.transform.localScale.z); }
        //else
        //{
        //    HpObject.transform.localScale = Vector3.zero;
        //}
        TextHp.text = $"{hpPlayer}/{MaxHp}";
        if (hpPlayer <= 0)
            Lose();
    }
    public void showWave()
    {
       // Debug.Log("showWave");
        TextWave.text = $"{LevelManager.instance.countWave}/{LevelManager.instance.waveForLevel}";
    }
    public void Lose()
    {

        // Debug.Log("lose Game");
        popupLose.transform.DOScale(Vector3.one, 0.5f).SetUpdate(true);
        //UIPopupManager.Instance.LosePopup();
        SoundManager.PlaySound(SoundManager.Sound.Defeat);
        Time.timeScale = 0;
        //  popupLose.transform.DOKill();
    }
    public void win ()
    {
        //  Debug.Log("win Game");
         popupWin.transform.DOScale(Vector3.one, 0.5f).SetUpdate(true);
        int gem = (int)(1000 * (hpPlayer / MaxHp));
        int pin = (int)(1000 * (hpPlayer / MaxHp));
        UIPopupManager.instance.Gif();
        gem += PlayerPrefs.GetInt(keyForData.gem_key);
        SaveManager.instance.saveGif(gem,keyForData.gem_key);
        pin += PlayerPrefs.GetInt(keyForData.pin_key);
        SaveManager.instance.saveGif(pin,keyForData.pin_key);
        //popupWin.ShowGif();
        //UIPopupManager.Instance.WinPopup();
        SoundManager.PlaySound(SoundManager.Sound.Victory);
        Time.timeScale = 0;
       
    }
    public void GoBuilding()
    {
        SceneManager.LoadScene("Menu");
        Time.timeScale = 1;
    }
    public void Stop()
    {
        Time.timeScale = 0;
        popupStop.gameObject.SetActive(true);
    }
    public void ReloadScene()
    {
        // Lấy Scene đang hoạt động (Active Scene)
        Scene currentScene = SceneManager.GetActiveScene();
        Time.timeScale = 1;
        // Load lại Scene đó bằng tên hoặc bằng Index
        SceneManager.LoadScene(currentScene.name);
        
    }
    public void ContinueGame()
    {
        Time.timeScale = 1;
        buttonDoubleTime.sprite = downTime;
        popupStop.gameObject.SetActive(false);
    }
    public void closeBoosteer()
    {
        if (ShopBooster.activeInHierarchy)
        {
           ShopBooster.SetActive(false);
        }
        else
        {
            ShopBooster.SetActive(true);
        }
    }
    public void UpTime()
    {
        if(Time.timeScale==1)
        {
            Time.timeScale = 2;
            buttonDoubleTime.sprite = upTime;
        }
        else if (Time.timeScale == 2)
        {
            Time.timeScale = 1;
            buttonDoubleTime.sprite = downTime ;
        }
    }
}
