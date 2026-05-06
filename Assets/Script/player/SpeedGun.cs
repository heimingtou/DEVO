using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpeedGun : towerGun
{
    // Start is called before the first frame update
    public GameObject speed;

    // Update is called once per frame
    public override void Update()
    {
        enemiesInRange.RemoveAll(e => e == null);
        if (enemiesInRange.Count > 0)
        {
            targetshoot = enemiesInRange[0].transform;
            LockOnTarget();
            shoot();
            speed.SetActive(true);
        }
        else
        {
            speed.SetActive(false);
        }
        time += Time.deltaTime;
    }
  
}
