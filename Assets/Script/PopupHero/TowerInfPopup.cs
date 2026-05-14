using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TowerInfPopup : MonoBehaviour
{
    public TMP_Text damage;
    public TMP_Text NDamage;
    public TMP_Text range;
    public TMP_Text hp;
    public TMP_Text NHp;
    public TMP_Text speed;
    public static TowerInfPopup instance;
    public void Awake()
    {
        instance = this;
    }

    // Start is called before the first frame update
   public void SetPopup(towerGun tower)
    {
        
        damage.text =   tower.data.Damage.ToString();
        range.text = Mathf.RoundToInt(tower.data.Range * tower.transform.localScale.x).ToString();
        hp.text     =   tower.data.MaxHp.ToString();
        speed.text  =   tower.data.countDown.ToString();
        if(tower.isUnclock)
       { NDamage.text = $"+ {(int)(tower.data.Damage * 0.1)}";
            NHp.text = $"+ {(int)(tower.data.MaxHp * 0.5)}";
        }
        else{
            NDamage.text = "";
            NHp.text = "";
        }

    }
    
}
