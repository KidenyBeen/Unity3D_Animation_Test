using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunSettings : MonoBehaviour
{
    public Transform shootposition;
    public GameObject bullets;
    public ParticleSystem Pa;
    GameObject player;
    EllenAnimationCtr ellenAnimationCtr;

    public float shootPower;
    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.Find("Ellen");
        ellenAnimationCtr = player.GetComponent<EllenAnimationCtr>();
    }

    public void Fire()
    {
        GameObject instantiateBullets = GameObject.Instantiate(bullets, shootposition.position,shootposition.rotation);
        Rigidbody rigidbody = instantiateBullets.GetComponent<Rigidbody>();
        rigidbody.velocity = shootposition.transform.right * shootPower;
        Destroy(instantiateBullets, 3.0f);

        Pa.Play();
        Debug.Log("총알을 발사했어");


    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
