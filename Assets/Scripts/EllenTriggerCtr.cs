using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EllenTriggerCtr : MonoBehaviour
{
    public EllenAnimationCtr ellenCtr;
    public Animator animator;
    public EllenStatus ellenStatus;
    public bool hitDelay;
    public Vector2 hitBlendXY;
    // Start is called before the first frame update
    void Start()
    {
        ellenCtr = GetComponentInChildren<EllenAnimationCtr>();
        ellenStatus = GetComponentInChildren<EllenStatus>();

        animator = GetComponentInChildren<Animator>();
        hitDelay = true;
        hitBlendXY = ellenCtr.hitBlendXY;
    }

    // Update is called once per frame
    void Update()
    {
       
    }

    private void OnTriggerStay(Collider other)
    {
        Debug.Log("부딪쳤어");
        Debug.Log(other.transform.root.tag);
        if (other.transform.root.CompareTag("Enemy"))    //피격 판정을 위해서.
        {
            Debug.Log("적이랑 충돌했어");
            ChomperAnimationCtr chomperAnimationCtr = other.transform.root.GetComponent<ChomperAnimationCtr>();
            if (chomperAnimationCtr.isDmageOn && hitDelay)
            {
                Vector3 playerToEnemy = other.transform.position - transform.position;
                hitBlendXY = new Vector2(playerToEnemy.x, playerToEnemy.z);
                hitBlendXY.Normalize();
                animator.SetFloat("HitBlendX", hitBlendXY.x);
                animator.SetFloat("HitBlendY", hitBlendXY.y);
                animator.SetTrigger("Hit");
                ellenStatus.hp -= 10;
                hitDelay = false;
            }
        }
    }
}
