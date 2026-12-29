using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cotest : MonoBehaviour
{
    // Start is called before the first frame update
    IEnumerator Do(float fParameter)
    {
        print("Start DO" + Time.time);
        while (true)
        {
            print("Do Loop");
            yield return null;
        }
        print("Done Do Loop" + Time.time);
    }

    IEnumerator Start()
    {
        print("Starting" + Time.time);
        StartCoroutine("Do", 0.0f);
        yield return new WaitForSeconds(1.0f);
        StopCoroutine("Do");
        print("Done" + Time.time);
    }
    // Update is called once per frame
    void Update()
    {
        print("Update");
    }
}
