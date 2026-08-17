using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cannon : towerGun
{
    // Start is called before the first frame update
    public float timeShoot=0;
    public float countShoot = 1;


    public override void Awake()
    {
        base.Awake();
        Ndamge = data.Damage +(int) (data.Damage * 0.2f);
        Nrange = data.Range + 0.2f;

    }
    public override void shoot()
    {
        if (time <= countdown)
        {
            Debug.Log("ban");
            Debug.Log("count down " + countdown);
            //GameObject bulletVirtual = Instantiate(bullet, gun.transform.position, Quaternion.identity);
            timeShoot += Time.deltaTime;
            if(timeShoot>=countShoot)
           { bullet targetBullet = PoolingBulletManager.instance.GetBullet(idBullet);
            targetBullet.transform.position = gun.transform.position;
            targetBullet.target = targetshoot;
            targetBullet.damage = currentDamage;
            targetBullet.element = element;
            timeShoot = 0;
            }
        }
        else if(time>2f)
        {
            time = 0;
        }
    }
    public override void UpdateLevel()
    {
        currentLevel++;
        currentRange += 0.1f;
        currentDamage += (int)(data.Damage * 0.2f);
        currentCost *=2;
        Ndamge = currentDamage + (int)(data.Damage * 0.2f);
        Nrange = currentRange + 0.1f;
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
        countShoot = countdown / (currentLevel + 1);
    }
}
