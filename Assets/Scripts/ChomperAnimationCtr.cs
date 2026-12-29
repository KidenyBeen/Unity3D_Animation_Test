using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

public class ChomperAnimationCtr : MonoBehaviour
{

    Animator animator;
    NavMeshAgent agent;
    GameObject player;
    GameObject spawnCtr;
    EnemySpawnCtr enemySpawnCtr;
    public float hp;
    public Vector3 spawnTransform;
    public GameObject bloodParticle; //피 튀기는거
    bool walkset, runset, close;

    public float fAtackDelayTime;
    bool isAtack;
    bool isClosing; //플레이어에게 접근 중일때 true, 아닌 경우 false

    public bool isDmageOn;

    private Coroutine attackCoroutine;
    private IEnumerator AttackCoroutine()
    {
        isAtack = true;

        yield return new WaitForSeconds(fAtackDelayTime);
        animator.SetTrigger("Attack");
        //isAtack = false;
        //yield return new WaitForSeconds(0.5f);
        //attackCoroutine = null;
    }

    public void AttackBegin()
    {
        //agent.isStopped = true;
        isDmageOn = true;
    }

    public void AttackEnd()
    {
        agent.isStopped = false;
        isAtack = false;
        //Collider[] Collider = GetComponentsInChildren<Collider>();
        //foreach (Collider col in Collider)
        //{
        //    col.isTrigger = false;
        //}
        isDmageOn = false;
    }
    public void AttackIdle()
    {
        agent.isStopped = true;
        //Collider[] Collider = GetComponentsInChildren<Collider>();
        //Debug.Log(Collider.Length);
        //foreach (Collider col in Collider)
        //{
        //    col.isTrigger = true;
        //}
    }
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        player = GameObject.FindWithTag("Player");
        
        spawnCtr = GameObject.FindWithTag("SpawnCtr");
        if (spawnCtr != null)
        {
            enemySpawnCtr = spawnCtr.GetComponent<EnemySpawnCtr>();
        }
        spawnTransform = transform.position;
        hp = 100;

        walkset = false;
        runset = false;
        close = false;
        isClosing = false;

        isAtack = false;
        isDmageOn = false;
        fAtackDelayTime = 1.0f;
        
        Transform[] chi = GetComponentsInChildren<Transform>();
        foreach (Transform col in chi)
        {
            col.tag = "Enemy";
        }

    }

    // Update is called once per frame
    void Update()
    {
        Vector3 playerxzPosition =new Vector3 (player.transform.position.x,0.0f, player.transform.position.z);  //높이에 비례한게 아닌 xz평면에서의 거리만 비교하기 위해서.
        Vector3 xzPosition = new Vector3(transform.position.x, 0.0f, transform.position.z);

        if (Vector3.Distance(playerxzPosition, xzPosition) < 20.0f) // 탐지 거리에 들어온 경우 뛰어서 따라가기
        {
            agent.SetDestination(playerxzPosition);
            agent.speed = 3.5f;
            agent.angularSpeed = 120;
            runset = true;
            close = false;
            isClosing = true;

        }
        else    //탐지거리를 벗어난 경우 원래 위치로 걸어서 이동하기
        {
            //Debug.Log(spawnTransform);
            agent.SetDestination(spawnTransform);
            agent.speed = 1.5f;
            agent.angularSpeed = 120;
            runset = false;
            walkset = true;
            close = false;
            isClosing = false;
        }

        if (agent.remainingDistance <= agent.stoppingDistance)  //완전히 제한 거리까지 접근한 경우.
        {
            runset = false;
            walkset = false;
            if (isClosing) //플레이어에게 접근 중일 때만.
                close = true;
        }

        if (close && !isAtack)
        {
            animator.SetTrigger("CloseTrigger");
            attackCoroutine = StartCoroutine("AttackCoroutine");
            //Debug.Log("코루틴 실행하고있어");
        }

        if (!close && attackCoroutine != null)
        {
            StopCoroutine(attackCoroutine);
            isAtack = false;
            //Debug.Log("코루틴을 껐어");
        }


        if (hp <= 0.0f) //체력이 다하면 죽어야지 암 그렇고 말고.
        {
            Destroy(gameObject);
        }
        animator.SetBool("WalkSet", walkset);
        animator.SetBool("RunSet", runset);
        animator.SetBool("Close", close);

  
    }
    private void OnDestroy()
    {
        if(enemySpawnCtr != null)
            enemySpawnCtr.killCount += 1;
    }
    private void OnCollisionEnter(Collision collision)
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.CompareTag("Player"))
        {
            //Debug.Log("플레이어랑 충돌했어");
        }

        if (other.transform.CompareTag("Bullet"))
        {
            Quaternion quaternion = Quaternion.identity;
            Vector3 normalDir = (other.transform.position - transform.position).normalized;
            quaternion = Quaternion.LookRotation(normalDir);

            GameObject bloodObject = GameObject.Instantiate(bloodParticle, other.transform.position, quaternion);
            ParticleSystem pa = bloodObject.GetComponent<ParticleSystem>();

            pa.Play();

            Destroy(bloodObject, 5.0f);
            

            switch (Random.Range(1,5))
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
