using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class testAnimationCtr : MonoBehaviour
{
    public  Animator animator;
    private bool walkSet;
    public GameObject testObject;
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        walkSet = false;
    }

    // Update is called once per frame
    void Update()
    {
        Transform tt = animator.GetBoneTransform(HumanBodyBones.Spine);
        tt.rotation = Quaternion.Euler(270.0f, 0.0f, 0.0f);

        if (Input.GetKey(KeyCode.W))
        {
            walkSet = true;
        }
        else
        {
            walkSet = false;
        }

        if (Input.GetMouseButton(1))
        {
            animator.SetLayerWeight(1,1.0f);
            //animator.SetLayerWeight(2, 1.0f);
        }
       else
        {
            animator.SetLayerWeight(1, 0.0f);
            //animator.SetLayerWeight(2, 0.0f);
        }
        animator.SetBool("walkSet",walkSet);
        
    }
    private void OnAnimatorIK(int layerIndex)
    {
        if (layerIndex == 2) 
        {
           
            Debug.Log("어 실행중이야 IK");
            animator.SetIKPositionWeight(AvatarIKGoal.RightHand,1);
            animator.SetIKPosition(AvatarIKGoal.RightHand, testObject.transform.position);

            animator.SetIKPositionWeight(AvatarIKGoal.LeftHand, 1);
            animator.SetIKPosition(AvatarIKGoal.LeftHand, testObject.transform.position);

            animator.SetIKHintPositionWeight(AvatarIKHint.LeftElbow, 1);
            animator.SetIKHintPosition(AvatarIKHint.LeftElbow, testObject.transform.position);

            animator.SetIKHintPositionWeight(AvatarIKHint.RightElbow, 1);
            animator.SetIKHintPosition(AvatarIKHint.RightElbow, testObject.transform.position);

        }
    }
}
