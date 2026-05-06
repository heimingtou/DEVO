using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

public class ChoseGunUse : MonoBehaviour
{
    public List<GameObject> GunToUse;
    // Start is called before the first frame update
    public static ChoseGunUse instance;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            GunToUse = new List<GameObject>();
        }
        else
        {
            Destroy(gameObject);
        }
        instance.GunToUse.Clear();
    }
    
}
