using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class EllenAnimationCtr : MonoBehaviour
{
    public Animator animator;
    public Vector2 walkBlendXY; //걷는거 블랜드 트리로 만들었다.
    public Vector2 runBlendXY; // 뛰는거 블랜드 트리로 만들었다.
    public Vector2 hitBlendXY; //맞는것도 여러 방향으로 존재해서 블렌드로 만들었다.

    public CharacterController parentCharacterController;   
    public EllenTriggerCtr triggerCtr;
    public EllenStatus status;
    public Transform parentTransform;
    public Quaternion cameraContrlRotation;

    
    Vector3 test = Vector3.zero;

    private Vector3 lookTargetPosition;
    private Quaternion lookTargetRotation;
    private float lookWeight; //평상시에 계속 계산중이겠지만 무기를 들거나 조준할때만 IK의 가중치가 계산될 수 있도록.

    public GameObject mainCameraTransform;

    public float rotationSpeed;
    public float walkSpeed;
    public float runSpeed;

    public bool walkOn; //걷는거 활성화여부
    public bool runOn;// 뛰는거 활성화 여부
    public bool alive; //살아있는 상태

    public bool gunSet;//총을 들고있냐 아니냐?
    public bool gunSetOn; // 총을 드는 모션을 한번 취했냐 안취했냐.
    public bool gunLayerOn;

    public GameObject gunObject;
   GunSettings gunSettings;

    float perviousMouseX;   //마우스 스크린 좌표계 기준 위치값.
    float perviousMouseY;

  


    public void Fire()
    {
        gunSettings.Fire();
        Debug.Log("쐈어");
    }
    public void GunSetOn()
    {
        gunSetOn = true;
        gunObject.SetActive(true);
    }
 
    public void GunPutAway()
    {
        gunObject.SetActive(false);
        gunSetOn = false;
        gunLayerOn = false;
    }
    public void HitSet()
    {
        triggerCtr.hitDelay = true;
    }
    // Start is called before the first frame update
    void Start()
    {
        mainCameraTransform = GameObject.FindWithTag("MainCamera");
        parentCharacterController = GetComponentInParent<CharacterController>();
        triggerCtr = GetComponentInParent<EllenTriggerCtr>();
        status = GetComponent<EllenStatus>();
        parentTransform = transform.parent;
        animator = GetComponent<Animator>();
        walkBlendXY = Vector2.zero; //
        runBlendXY = Vector2.zero;

        perviousMouseX = 0;
        perviousMouseY = 0;

        walkOn = false;
        runOn = false;
        alive = true;
        gunSet = false;
        gunSetOn = false;
        gunLayerOn = false;

        lookWeight = 0.0f;

        rotationSpeed = 10.0f;
        walkSpeed = 200.0f;
        runSpeed = 800.0f;

        cameraContrlRotation = parentTransform.rotation;    //카메라 시점 회전을 지원하기 위해서 만든 부분.

        gunSettings = gunObject.GetComponent<GunSettings>();

        //Cursor.visible = false;
        //Cursor.lockState = CursorLockMode.Locked;
    }

    

 
    // Update is called once per frame
    void Update()
    {
        if (Cursor.lockState == CursorLockMode.Locked)
        {
            //walkBlendXY.x = Input.GetAxis("Horizontal");
            //walkBlendXY.y = Input.GetAxis("Vertical");

            /////////////////////////////////////// 키보드 관련
            float targetX = Input.GetAxis("Horizontal");
            float targetY = Input.GetAxis("Vertical");

            // 이전 값과 현재 값을 비교해서 급격한 변화 방지
            walkBlendXY.x = Mathf.Lerp(walkBlendXY.x, targetX, Time.deltaTime * 5.0f); // 부드럽게 변화
            walkBlendXY.y = Mathf.Lerp(walkBlendXY.y, targetY, Time.deltaTime * 5.0f);


            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.S))   //키보드 입력이 아직 있다면 전환을 0으로 만들지 않는다.
                walkOn = true;
            else
            {
                walkOn = false;
            }

            if (walkOn && Input.GetKey(KeyCode.LeftShift))  //걷는 동작이 활성화된 상태에서 쉬프트가 눌린 경우를 가정.
                runOn = true;
            else runOn = false;

            if (Input.GetKeyDown(KeyCode.F10))  //다시 살리는거.
            {
                status.hp = 100;
                alive = true;
            }
            //if (Input.GetKeyDown(KeyCode.Escape))
            //{
            //    Debug.Log("종료버튼눌림");
            //    Application.Quit();
            //}
            ///////////////////////////////////////////////////////////////////////////


            ////////////////////////////////////////////////////////////////마우스 관련
            //float currentMouseX = (Input.mousePosition.x / Screen.width) * 2 - 1; // -1 ~1
            //float currentMouseY = (Input.mousePosition.y / Screen.width) * 2 - 1; // -1 ~1
            //float xdelta = currentMouseX - perviousMouseX;
            //float ydelta = currentMouseY - perviousMouseY;

            float xdelta = Input.GetAxis("Mouse X");
            float ydelta = Input.GetAxis("Mouse Y");

            if (Input.GetMouseButton(1))    //오른쪽 버튼
            {
                gunSet = true;

                if (walkOn)  //이 레이어는 걷는 동작중에 상체 움직임을 구현하기 위한 부분이니까.
                {
                    animator.SetLayerWeight(1, 1.0f);
                    gunLayerOn = true;
                }
                lookWeight = 1.0f;
            }
            else
            {
                gunSet = false;

                if (!gunLayerOn)
                    animator.SetLayerWeight(1, 0.0f);
                gunSetOn = false;
                lookWeight = 0.0f;
            }

            if (Input.GetMouseButtonDown(0))    //어쩌피 gunSet 활성화 상태 아니면 안 먹힘.
            {

                animator.SetTrigger("GunShoot");
            }
            //Debug.Log("마우스 움직임 감지: " + xdelta);

            parentTransform.eulerAngles += new Vector3(0.0f, xdelta, 0.0f) * rotationSpeed;    //이것만큼 돌아라.

            // cameraContrlRotation = parentTransform.rotation;

            test += new Vector3(-ydelta, xdelta, 0.0f) * rotationSpeed;
            test = new Vector3(Mathf.Clamp(test.x, -45.0f, 45.0f), test.y, 0.0f);
            cameraContrlRotation = Quaternion.Euler(test);
            //perviousMouseX = currentMouseX;
            //perviousMouseY = currentMouseY;


            /////////////////////////////////////////////////////


            //// 애니메이션 동작 관련 Set
            if (status.hp <= 0 && alive)
            {
                animator.SetTrigger("Death");
                alive = false;
            }


            
            Ray ray = new Ray(mainCameraTransform.transform.position, mainCameraTransform.transform.forward);    //카메라가 바라보고있는 z 축 방향
            RaycastHit hit;
            if (gunSet) //총기가 활성화 될때만 계산한다.
            {
                if (Physics.Raycast(ray, out hit, 20f, -1))
                {
                    lookTargetPosition = hit.point;

                }
                else //아무것도 ray 충돌하지 않으면 20정도 거리? 그정도 거리는 조절좀 해줄 예정
                {
                    lookTargetPosition = ray.origin + ray.direction * 20f;
                }
                lookTargetRotation = Quaternion.LookRotation((lookTargetPosition - transform.position).normalized);  // 이건 IK를 잘 모를때 쓰던 방식.
                Vector3 eluerVe = new Vector3(0.0f, lookTargetRotation.eulerAngles.y, 0.0f);
                //Vector3 eluerVe = new Vector3(0.0f, 0.0f, 0.0f);
                lookTargetRotation = Quaternion.Euler(lookTargetRotation.eulerAngles);
                //playerSpine.rotation = lookTargetRotation;
                //Debug.Log(lookTargetRotation.eulerAngles);
            }
            //Debug.Log(playerSpine.rotation);

            //Vector3 movingDir = new Vector3((walkBlendXY.x > 0.0f || walkBlendXY.x < 0.0f) ? 1.0f:0.0f, 0.0f, (walkBlendXY.y > 0.0f || walkBlendXY.y < 0.0f) ? 1.0f : 0.0f); //키보드 입력에 따라
            //실제 움직이는 방향 제어
            Vector3 movingDir = new Vector3(targetX, 0.0f, targetY);
            movingDir.Normalize();
            movingDir = parentTransform.TransformDirection(movingDir);

            parentCharacterController.SimpleMove(movingDir * (runOn ? gunSet ? walkSpeed : runSpeed : walkSpeed) * Time.deltaTime + new Vector3(0.0f, -9.8f, 0.0f) * Time.deltaTime * 100f);    //실제 움직이는거 제어

            animator.SetBool("WalkState", walkOn);
            animator.SetBool("RunState", runOn);
            animator.SetBool("GunSet", gunSet);
            animator.SetFloat("WalkBlendX", walkBlendXY.x);
            animator.SetFloat("WalkBlendY", walkBlendXY.y);
            animator.SetBool("GunSetOn", gunSetOn);
            animator.SetBool("Alive", alive);
            ////
        }
    }

    private void OnAnimatorMove()
    {
        
    }
    private void OnAnimatorIK(int layerIndex)
    {
        if (animator != null)
        {
        
            // LookAt 목표 설정
            animator.SetLookAtWeight(lookWeight,1.0f); // LookAt의 가중치 설정 (0 ~ 1 사이)
            animator.SetLookAtPosition(lookTargetPosition);


            //Debug.Log("실행중이긴해");
            //animator.SetIKPositionWeight(AvatarIKGoal.RightHand,lookWeight);    //무기를 오른손으로 들꺼니까.
            //animator.SetIKPosition(AvatarIKGoal.RightHand, lookTargetPosition);

            //animator.SetIKRotationWeight(AvatarIKGoal.RightHand, lookWeight);
            //animator.SetIKRotation(AvatarIKGoal.RightHand, lookTargetRotation);

            
        }

    }

    //private void OnTriggerStay(Collider other)  
    //{
    //    if (other.transform.CompareTag("Enemy"))    //피격 판정을 위해서.
    //    {
    //        Debug.Log("적이랑 충돌했어");
    //       ChomperAnimationCtr chomperAnimationCtr = other.GetComponent< ChomperAnimationCtr>();
    //        if (chomperAnimationCtr.isDmageOn && hitDelay)
    //        {
    //            Vector3 playerToEnemy = other.transform.position-transform.position;
    //            hitBlendXY = new Vector2(playerToEnemy.x, playerToEnemy.z);
    //            hitBlendXY.Normalize();
    //            animator.SetFloat("HitBlendX", hitBlendXY.x);
    //            animator.SetFloat("HitBlendY", hitBlendXY.y);
    //            animator.SetTrigger("Hit");
    //            status.hp -= 10;
    //            hitDelay = false;
    //        }
    //    }
    //}


}
