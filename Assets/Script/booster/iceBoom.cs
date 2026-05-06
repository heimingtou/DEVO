using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class iceBoom : baseBoom
{

    public override void evolution()
    {
        while (enemiesInRange.Count > 0)
        {
            GameObject enemy = enemiesInRange.Pop();
            if (enemy != null)
            {
                Enemy script = enemy.GetComponent<Enemy>();
                script.changeSpeed();
            }
        }
        Instantiate(evolute, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
    // Start is called before the first frame update
    public override void Start()
    {
        Invoke("evolution", 0.1f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
