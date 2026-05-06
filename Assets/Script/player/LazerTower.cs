using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LazerTower : towerGun
{
    public GameObject lazer;
    // Start is called before the first frame update
   

    // Update is called once per frame
   public override void Update()
    {
        enemiesInRange.RemoveAll(e => e == null);
        if (enemiesInRange.Count > 0)
        {
            targetshoot = enemiesInRange[0].transform;
            LockOnTarget();
            shoot();
            lazer.SetActive(true);
        }
        else
        {
            lazer.SetActive(false);
        }
        time += Time.deltaTime;
    }
}
