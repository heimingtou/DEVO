using FluffyUnderware.Curvy.Controllers;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class poolManager : MonoBehaviour
{
    // Start is called before the first frame update


    [System.Serializable]
    public class PoolItem
    {
        public string name;
        public GameObject prefabEnemy;
        public int amount;
    }
    public List<EnemyContaint> pooledObject;
    public Dictionary<int, Stack<EnemyContaint>> PoolObjectDict;
    public Dictionary<int, GameObject> prefabPoolObject;
    public static poolManager instance;
    public Transform poolParent;
    private void Awake()
    {
        instance = this; // gan object gameManger vao instance
    }
    void Start()
    {
        PoolObjectDict = new Dictionary<int, Stack<EnemyContaint>>();
        prefabPoolObject = new Dictionary<int, GameObject>();
        int id=0;
        foreach (EnemyContaint item in pooledObject)
        {

            Stack<EnemyContaint> list = new Stack<EnemyContaint>();
            for (int i = 0; i < 15; i++)
            {
                EnemyContaint obj = Instantiate(item,poolParent);
                obj.id = id;
                obj.transform.SetParent(this.transform);
                obj.gameObject.SetActive(false);
                list.Push(obj);
            }
           
            PoolObjectDict[id] = list;
            id++;
        }
    }
    public EnemyContaint addEnemyToPool(int id) 
    {
        Stack<EnemyContaint> addPool = PoolObjectDict[id];
        EnemyContaint obj = Instantiate(pooledObject[id],poolParent.position,Quaternion.identity);
        obj.transform.SetParent(this.transform);
        obj.gameObject.SetActive(false);
        obj.id = id;
       // GameObject obj = Instantiate(prefabPoolObject[name]);
        
        addPool.Push(obj);
        return obj;
    }
    public EnemyContaint GetEnemy(int id)
    {
        Stack<EnemyContaint> enemyToSpawn= new Stack<EnemyContaint>();
        // kiem tra co ton tai bullet name truyen vao hay khong 
        if (PoolObjectDict.ContainsKey(id))
        {
            enemyToSpawn = PoolObjectDict[id];
        }
        else
            return null;
        if (enemyToSpawn.Count<=0)
        {
           // Debug.Log("tao them");
            addEnemyToPool(id);
        }
        EnemyContaint enemy = enemyToSpawn.Pop();
        enemy.gameObject.SetActive(true);
        //Debug.Log("co san ");
        return enemy;
        //return null;
    }
    public void ReturnEnemy(EnemyContaint enemy)
    {
        Stack<EnemyContaint> enemyToSpawn = PoolObjectDict[enemy.id];
        SplineController controller = enemy.GetComponent<SplineController>();
        if (controller != null)
        {
            controller.Stop();
            controller.RelativePosition = 0;
        }
        enemy.gameObject.SetActive(false);
        enemy.transform.position = poolParent.position;
        enemyToSpawn.Push(enemy);

    }
    // Update is called once per frame
   
}
