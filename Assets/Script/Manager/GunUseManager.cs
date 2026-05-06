using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunUseManager : MonoBehaviour
{
    public List<GameObject> listGunUse;
    public static GunUseManager instance;
    public void Awake()
    {

        if (instance == null)
        {

            instance = this;
           // DontDestroyOnLoad(gameObject);
            if (listGunUse == null)
            {
                listGunUse = new List<GameObject>();
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }
    // Start is called before the first frame update
   
}
