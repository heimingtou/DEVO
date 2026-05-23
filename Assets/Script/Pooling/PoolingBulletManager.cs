using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoolingBulletManager : MonoBehaviour
{
    // Start is called before the first frame update
    public List<bullet> pooledObject;
    public Dictionary<int, Stack<bullet>> PoolObjectDict;
    public static PoolingBulletManager instance;
    //public Transform poolParent;
    private void Awake()
    {
        instance = this; // gan object gameManger vao instance
    }
    void Start()
    {
        PoolObjectDict = new Dictionary<int, Stack<bullet>>();
        
        int id = 0;
        foreach (bullet item in pooledObject)
        {

            Stack<bullet> list = new Stack<bullet>();
            for (int i = 0; i < 15; i++)
            {
                bullet obj = Instantiate(item);
                obj.id = id;
                obj.transform.SetParent(this.transform);
                obj.gameObject.SetActive(false);
                list.Push(obj);
            }

            PoolObjectDict[id] = list;
            id++;
        }
    }
    public bullet AddBulletToPool(int id)
    {
        Stack<bullet> addPool = PoolObjectDict[id];
        bullet obj = Instantiate(pooledObject[id]);
        obj.transform.SetParent(this.transform);
        obj.gameObject.SetActive(false);
        obj.id = id;
        // GameObject obj = Instantiate(prefabPoolObject[name]);
       
        addPool.Push(obj);
        return obj;
    }
    public bullet GetBullet(int id)
    {
        Stack<bullet> enemyToSpawn = new Stack<bullet>();
        // kiem tra co ton tai bullet name truyen vao hay khong 
        if (PoolObjectDict.ContainsKey(id))
        {
            enemyToSpawn = PoolObjectDict[id];
        }
        else
            return null;
        if (enemyToSpawn.Count <= 0)
        {
            //Debug.Log("tao them");
            AddBulletToPool(id);
        }
        bullet enemy = enemyToSpawn.Pop();
        enemy.gameObject.SetActive(true);
        enemy.isActive = true;
       // Debug.Log("co san ");
        return enemy;
        //return null;
    }
    public void ReturnBullet(bullet enemy)
    {
        Stack<bullet> enemyToSpawn = PoolObjectDict[enemy.id];
        enemy.gameObject.SetActive(false);
        enemy.isActive=false;
        enemyToSpawn.Push(enemy);

    }
    // Update is called once per frame
  
}
