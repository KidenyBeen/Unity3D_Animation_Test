using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class CameraMove : MonoBehaviour
{
    public Transform targetTransform;
    public EllenAnimationCtr ellenAnimationCtr;
    public Vector3 offset;
    // Start is called before the first frame update
    void Start()
    {
         //
    }

    // Update is called once per frame
    void Update()
    {

        //Quaternion quaternion = Quaternion.identity;
        //quaternion.eulerAngles = new Vector3(ellenAnimationCtr.cameraContrlRotation.x, targetTransform.rotation.y, 0.0f);
        //Debug.Log(ellenAnimationCtr.cameraContrlRotation.eulerAngles);
      
            transform.rotation = ellenAnimationCtr.cameraContrlRotation;
            Vector3 returnOffset = offset;
            Ray ray = new Ray(targetTransform.position, transform.TransformDirection(offset).normalized);    //카메라가 바라보고있는 z 축 방향
            RaycastHit hit;
            //if (Physics.Raycast(ray, out hit, offset.magnitude , -1))
            //{
            //    returnOffset = hit.point;
            //}
            if (ellenAnimationCtr.gunSet)
            {
                returnOffset = returnOffset / 2;
                transform.position = targetTransform.position + new Vector3(0.0f, 0.5f, 0.0f) + transform.TransformDirection(returnOffset);
            }
            else
                transform.position = targetTransform.position + transform.TransformDirection(returnOffset);
            //transform.position = Vector3.Lerp(transform.position,targetTransform.position + offset,Time.deltaTime * 10.0f);
        


    }
}
