using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class testGet : MonoBehaviour
{
    // Start is called before the first frame update

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("충돌했어");
    }
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("충돌했어 트리거");
    }
}
