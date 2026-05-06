using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class baseBoom : MonoBehaviour
{
    public Stack<GameObject> enemiesInRange;
    public float damage;
    public float range;
    public GameObject evolute;
    public int count;
    public boosterBuy boosterUi;
    public Sprite sprite;
    // Start is called before the first frame update
    void OnTriggerEnter2D(Collider2D other)
    {
        //if (other.CompareTag("enemy"))
        Enemy enemy = other.GetComponent<Enemy>();
        if (enemy != null)
        {
            enemiesInRange.Push(other.gameObject);
            //Debug.Log("da vao");
        }
    }
    public virtual void  evolution()
    {
        while( enemiesInRange.Count > 0)
        {
            GameObject enemy= enemiesInRange.Pop();
            if (enemy != null)
            {
                Enemy script = enemy.GetComponent<Enemy>();
                script.takeDamage(damage);
            }
        }
        Instantiate(evolute,transform.position,Quaternion.identity);
        Destroy(gameObject);
    }
    private void Awake()
    {
        enemiesInRange= new Stack<GameObject>();
      //  sprite = GetComponent<SpriteRenderer>();
    }
    public virtual void Start()
    {
        Invoke("evolution", 0.1f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
