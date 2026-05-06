using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class towerGun1 : towerGun
{
    //GameObject bulletVirtual;
    //private LineRenderer boltLine;      // LineRenderer của tia sét đó
    // Start is called before the first frame update
    public override void shoot()
    {
       // Debug.Log("shoot");
        for(int i = 0; i < enemiesInRange.Count; i++)
        {
            Enemy enemy= enemiesInRange[i].GetComponent<Enemy>();
            EnemyContaint enemyParent = enemiesInRange[i].GetComponentInParent<EnemyContaint>();
            enemy.ChangeSpeed(enemyParent.speed/2f);
        }
        //if (bulletVirtual == null)
        
        //if (enemiesInRange.Count == 0)
        //{
        //    bullet.SetActive(false);
        //}
        //else
            bullet.SetActive(true);

        stormBullet  targetBullet = bullet.GetComponent<stormBullet>();
        targetBullet.target = targetshoot;
        targetBullet.damage = currentDamage;
        targetBullet.element = element;
        //targetBullet.gun = gun;

    }
}
