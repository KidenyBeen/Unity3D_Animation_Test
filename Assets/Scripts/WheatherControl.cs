using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WheatherControl : MonoBehaviour
{
    public GameObject rainObject;
    public GameObject snowObject;

    ParticleSystem rainParticle;
    ParticleSystem snowPartcle;

    int layerMask;

    public GameObject dustObject;
    // Start is called before the first frame update
    void Start()
    {
        rainObject = GameObject.Find("rain");
        snowObject = GameObject.Find("snow");

        if (rainObject != null)
        {
            rainParticle = rainObject.GetComponent<ParticleSystem>();
            rainParticle.Stop();
        }
        if (snowObject != null)
        {
            snowPartcle = snowObject.GetComponent<ParticleSystem>();
            snowPartcle.Stop();
        }



        layerMask = LayerMask.GetMask("Terrain");
    }

    // Update is called once per frame
    void Update()
    {
        if (rainObject!=null && snowObject != null)
        {
            Ray ray = new Ray(transform.position, -transform.up);    //카메라가 바라보고있는 z 축 방향
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, 20f, layerMask))
            {
                Debug.Log("Terrain과 충돌 중이야");
                if (hit.transform.CompareTag("Forest") || hit.transform.CompareTag("Mountain") || hit.transform.CompareTag("Palin"))
                {
                    if (transform.position.y >= 158.0f) //높은 산 정상은 눈이 내린다.
                    {
                        rainParticle.Stop();
                        snowPartcle.Play();
                        snowObject.transform.position = transform.position + new Vector3(0.0f, 10.0f, 0.0f);
                    }
                    else //그 밑으로는 눈이 내리지 않는다.
                    {
                        rainParticle.Play();
                        snowPartcle.Stop();
                        rainObject.transform.position = transform.position + new Vector3(0.0f, 10.0f, 0.0f);
                    }
                }
                else if (hit.transform.CompareTag("Desert"))
                {
                    rainParticle.Stop();
                    snowPartcle.Stop();
                }

            }


        }
    }
    
}
