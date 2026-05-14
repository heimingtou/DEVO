using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class PoolingVFX : MonoBehaviour
{
    // Start is called before the first frame update
    public List<VFX> pooledObject;
    public Dictionary<int, Stack<VFX>> PoolObjectDict;
    public static PoolingVFX instance;
    //public Transform poolParent;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // Giữ lại khi chuyển Scene
        }
        else
        {
            Destroy(gameObject); // Xóa bản sao thừa nếu quay lại Scene cũ
        }
    }
    void Start()
    {
        PoolObjectDict = new Dictionary<int, Stack<VFX>>();

        int id = 0;
        foreach ( VFX item in pooledObject)
        {

            Stack<VFX> list = new Stack<VFX>();
            for (int i = 0; i < 15; i++)
            {
                VFX obj = Instantiate(item);
                obj.gameObject.SetActive(false);
                obj.transform.SetParent(this.transform);
                obj.id = id;
                list.Push(obj);
            }

            PoolObjectDict[id] = list;
            id++;
        }
    }

    public VFX addVFXToPool(int id)
    {
        Stack<VFX> addPool = PoolObjectDict[id];
        VFX obj = Instantiate(pooledObject[id]);
        obj.transform.SetParent(this.transform);
        obj.gameObject.SetActive(false);
        obj.id = id;
        // GameObject obj = Instantiate(prefabPoolObject[name]);
        addPool.Push(obj);
        return obj;
    }
    public VFX getVfx(int id, Vector3 position)
    {
        Stack<VFX> VfxList= new Stack<VFX>();
        if (PoolObjectDict.ContainsKey(id))
        {
            VfxList = PoolObjectDict[id];
        }
        else
            return null;
        if (VfxList.Count <= 0)
        {
            addVFXToPool(id);
        }
       
        
        if (VfxList.Count <= 0)
        {
            addVFXToPool(id);
        }
        VFX vfx = VfxList.Pop();
        vfx.gameObject.SetActive(true);
        vfx.transform.position = position;
        return vfx;
    }
    public void ReturnToPool(int id, VFX vfx)
    {
        vfx.gameObject.SetActive(false);
        if (PoolObjectDict.ContainsKey(id))
        {
            PoolObjectDict[id].Push(vfx);
        }
    }

    // Update is called once per frame
}
