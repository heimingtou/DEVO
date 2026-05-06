using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class booster1 : baseBoom
{
    // Start is called before the first frame update
    public override void Start()
    {
        Invoke("evolution", 0.1f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public override void evolution()
    {
        while (enemiesInRange.Count > 0)
        {
            GameObject enemy = enemiesInRange.Pop();
            if (enemy != null)
            {
                Enemy script = enemy.GetComponent<Enemy>();
                script.die();
            }
        }
        Instantiate(evolute, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
