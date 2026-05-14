using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VFX : MonoBehaviour
{
    // Start is called before the first frame update
    public int id;
    void OnParticleSystemStopped()
    {
        // Khi Particle chạy xong, tự đưa mình về Pool
        PoolingVFX.instance.ReturnToPool(id, this);
    }
}
