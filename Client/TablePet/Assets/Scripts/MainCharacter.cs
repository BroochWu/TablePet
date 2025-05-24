using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class MainCharacter : MonoBehaviour
{
    public Animator animator;
    //Camera mainCamera;
    Coroutine randomIdle;
    [SerializeField] private int animIdleStatesCount = 4;//有几个待机动作


    const int GRAVITY_SCALE = 3;//重力加速度
    const int IDLE_CHANGE_WAIT_MIN = 20;//随机idle等待最小值
    const int IDLE_CHANGE_WAIT_MAX = 30;//随机idle等待最大值



    float lerpValue = 0.02f;

    Vector3 followPos;//跟随的新位置
                      // Vector3 offsetPos;//相对于按下时鼠标的位置

    void Awake()
    {
       // if (!mainCamera) mainCamera = GameObject.FindWithTag("MainCamera").gameObject.GetComponent<Camera>();
        if (!animator)
        {
            animator = GetComponent<Animator>();
        }
        foreach (var i in animator.parameters)
        {
            if (i.type == AnimatorControllerParameterType.Trigger)
                animator.ResetTrigger(i.name);
        }
        //之后应该播放开场动画
        //animator.Play("idle");
    }

    void Start()
    {
        transform.GetComponent<Rigidbody2D>().gravityScale = GRAVITY_SCALE;
        randomIdle = StartCoroutine(CharacterIdle());
    }

    // void OnMouseDown()
    // {
    //     //应该是托哪拽哪，而不是把物体中心直接赋值
    //     var nowMouse = mainCamera.ScreenToWorldPoint(Input.mousePosition);
    //     var nowRole = transform.position;
    //     offsetPos = nowMouse - nowRole;
    // }

    void OnMouseDown()
    {
        StopCoroutine(randomIdle);
        animator.Play("idle");
    }

    void OnMouseDrag()
    {
        followPos = Camera.main.ScreenToWorldPoint(Input.mousePosition) /*- offsetPos*/;

        // Debug.Log($"{offsetPos},{Input.mousePosition},{followPos}");
        followPos.z = 0;
        if (lerpValue < 0.1f)
        {
            lerpValue += 0.02f;
            transform.position = math.lerp(transform.position, followPos, lerpValue);
        }
        else
        {
            transform.position = followPos;
        }
        Debug.Log(lerpValue);
        transform.GetComponent<Rigidbody2D>().gravityScale = 0;
        transform.GetComponent<BoxCollider2D>().enabled = false;
    }

    void OnMouseUp()
    {
        transform.GetComponent<Rigidbody2D>().gravityScale = GRAVITY_SCALE;
        transform.GetComponent<BoxCollider2D>().enabled = true;
        lerpValue = 0.02f;

        randomIdle = StartCoroutine(CharacterIdle());

    }

    IEnumerator CharacterIdle()
    {
        while (!Input.anyKey)
        {
            //随机a-b秒播放下一个动作
            var random = UnityEngine.Random.Range(IDLE_CHANGE_WAIT_MIN, IDLE_CHANGE_WAIT_MAX);
            yield return new WaitForSeconds(random);
            //播放第几个动作
            int randomState = UnityEngine.Random.Range(1, animIdleStatesCount);
            CheckTheIdleAnimationClip(randomState);
            yield return null;
        }
    }

    void CheckTheIdleAnimationClip(int a)
    {
        switch (a)
        {
            case 1:
                animator.SetTrigger("Proud");
                break;
            case 2:
                animator.SetTrigger("Thinking");
                break;
            case 3:
                animator.SetTrigger("Hello");
                break;
            case 4:
                animator.SetTrigger("Shy");
                break;
            default:
                animator.Play("idle");
                break;
        }
        Debug.Log("A:" + a);
        return;
    }
}
