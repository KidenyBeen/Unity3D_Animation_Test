using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticleTest : MonoBehaviour
{
    ParticleSystem pa;
    // Start is called before the first frame update
    void Start()
    {
        pa = GetComponent<ParticleSystem>();
        var mainModule = pa.main;
        //mainModule.loop = false;
        //mainModule.
        if (pa)
        {
            Debug.Log("파티클이 있어");
        }
      
    }

    // Update is called once per frame
    void Update()
    {
        //pa.duration = 10.0f;

    }
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("파티클 충돌 인식중");
    }
    private void OnParticleTrigger()
    {
        if (pa != null)
        {
            Debug.Log("파티클 충돌 인식중");
        }
        Debug.Log("파티클 충돌 인식중");
    }
}
