using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class speedBullet : bullet
{
    public override void OnTriggerEnter2D(Collider2D other)
    {
        // khong thuc hien
    }
    public override void Update()
    {
        if (target != null && target.gameObject.activeInHierarchy)
        {
            Shoot();
        }
        else
        {
            //bullet bullet = gameObject.GetComponent<bullet>();
            target = null;
        }
    
    }
 
    public override void Shoot()
    {
        //Debug.Log("ban dan");
        Enemy enemy = target.GetComponent<Enemy>();
        enemy.takeDamage(damage);
    }
}
