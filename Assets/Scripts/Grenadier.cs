using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Grenadier : MonoBehaviour
{
    Animator animator;
    NavMeshAgent agent;
    GameObject player;

    bool walkset;
    public float hp;
    public Vector3 spawnTransform;
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        player = GameObject.FindWithTag("Player");

        walkset = false;
        hp = 1000;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 playerxzPosition = new Vector3(player.transform.position.x, 0.0f, player.transform.position.z);  //높이에 비례한게 아닌 xz평면에서의 거리만 비교하기 위해서.
        Vector3 xzPosition = new Vector3(transform.position.x, 0.0f, transform.position.z);

        if (Vector3.Distance(playerxzPosition, xzPosition) < 20.0f) // 탐지 거리에 들어온 경우 뛰어서 따라가기
        {
            agent.SetDestination(playerxzPosition);
            agent.speed = 0.5f;
            agent.angularSpeed = 120;
            walkset = true;

        }
        else    //탐지거리를 벗어난 경우 원래 위치로 걸어서 이동하기
        {
            Debug.Log(spawnTransform);
            agent.SetDestination(spawnTransform);
            agent.angularSpeed = 120;


            walkset = true;
        }

        if (agent.remainingDistance <= agent.stoppingDistance)  //완전히 제한 거리까지 접근한 경우.
        {
         
            walkset = false;
           
        }

        //if (close && !isAtack)
        //{
        //    animator.SetTrigger("CloseTrigger");
        //    attackCoroutine = StartCoroutine("AttackCoroutine");
        //    Debug.Log("코루틴 실행하고있어");
        //}

        //if (!close && attackCoroutine != null)
        //{
        //    StopCoroutine(attackCoroutine);
        //    isAtack = false;
        //    Debug.Log("코루틴을 껐어");
        //}


        if (hp <= 0.0f) //체력이 다하면 죽어야지 암 그렇고 말고.
        {
            Destroy(gameObject);
        }
        animator.SetBool("WalkSet", walkset);
        //animator.SetBool("RunSet", runset);
        //animator.SetBool("Close", close);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.CompareTag("Player"))
        {
            Debug.Log("플레이어랑 충돌했어");
        }

        if (other.transform.CompareTag("Bullet"))
        {
            switch (Random.Range(1, 5))
            {
                case 1:
                    animator.SetTrigger("Hit1");
                    break;
                case 2:
                    animator.SetTrigger("Hit2");
                    break;
                case 3:
                    animator.SetTrigger("Hit3");
                    break;
                case 4:
                    animator.SetTrigger("Hit4");
                    break;
            }
            Rigidbody rigidbody = GetComponent<Rigidbody>();
            Vector3 forceVector = (transform.position - other.transform.position);
            forceVector.Normalize();
            rigidbody.AddForce(forceVector * 10.0f);
            hp -= 10;
        }
    }
}
