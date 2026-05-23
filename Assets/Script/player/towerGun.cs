using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class towerGun : tower
{
    public Tripod Trippod;
   
    public float Nrange;
    public float Ndamge;

    public bool isUnclock;

    public override void Awake()
    {
        base.Awake();
        Nrange = data.Range + 0.2f;
        Ndamge = data.Damage + (int)(data.Damage * 0.5f);
    }

    public void OnMouseDown()
    {
        //Debug.Log("da cham vao tower");
    }
    public virtual void UpdateLevel()
    {
       
        currentLevel++;
        currentRange += 0.1f;
        currentDamage += (int)(data.Damage * 0.4f);
        currentCost *= 2;
        Nrange = currentRange + 0.1f;
        Ndamge =currentDamage+ (int)(data.Damage * 0.4f);
        circleRange.transform.localScale = new Vector3(currentRange * 2, currentRange * 2, 1);
        CircleCollider2D circle = GetComponent<CircleCollider2D>();
        circle.radius = currentRange;
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        GameObject up = Instantiate(gameManager.instance.levelUp, transform.position, Quaternion.identity);
        if (up != null)
        {
            //Debug.Log("da them vfx");
        }
        sr.sprite = updateRange[currentLevel];
    }
    
}
