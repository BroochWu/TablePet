using System.Collections;
using Live2D.Cubism.Framework.LookAt;
using Live2D.Cubism.Samples.OriginalWorkflow.Demo;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class MainCharacter : MonoBehaviour

{
    public static MainCharacter Instance;
    public Animator animator;
    public LayerMask characterLayer;
    public Cursor lookTarget;


    Camera mainCam;


    float boundX;
    float boundY;
    bool canMove;

    const float PADDING = 0.3f;
    Coroutine randomIdle;//协程 - 随机idle
    Coroutine checkCanEyesTrack;//协程 - 检测是否可以眼动




    [Header("=======以下内容为私有的不可修改======")]

    [SerializeField] private int animIdleStatesCount;//有几个待机动作
    [SerializeField] const int GRAVITY_SCALE = 3;//重力加速度
    [SerializeField] const int IDLE_CHANGE_WAIT_MIN = 20;//默认随机idle等待最小值
    [SerializeField] const int IDLE_CHANGE_WAIT_MAX = 30;//默认随机idle等待最大值
    // [SerializeField] const int CANNOT_EYES_TRACK_MIN = 7;//默认眼动封锁等待最小值
    // [SerializeField] const int CANNOT_EYES_TRACK_MAX = 10;//默认眼动封锁等待最大值
    [SerializeField] const int CANNOT_EYES_TRACK_MIN = 10;//默认眼动封锁等待最小值
    [SerializeField] const int CANNOT_EYES_TRACK_MAX = 30;//默认眼动封锁等待最大值
    [SerializeField] const int EYES_TRACK_BLOCK_TIME_MIN = 3;//默认眼动封锁持续最小值
    [SerializeField] const int EYES_TRACK_BLOCK_TIME_MAX = 7;//默认眼动封锁持续最大值



    float lerpValue = 0.02f;
    Vector2 oldVelocity;
    Vector2 deltaVelocity;

    Vector3 onDragFollowPos;//拖动时跟随的新位置

    string rolePrefName = "kanari";
    public GameObject ParamAngleX, ParamAngleY, ParamEyeBallX, ParamEyeBallY;

    void Awake()
    {

        // 确保只有一个实例
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;


        mainCam = Camera.main;

        ResetAnimator();
        CheckLookTarget();


        rolePrefName = "kanari";
        ResetCubismLookParameter(rolePrefName);


    }

    void Start()
    {
        transform.GetComponent<Rigidbody2D>().gravityScale = GRAVITY_SCALE;


        animIdleStatesCount = cfg.Tables.tb.GlobalParam.Get("maincharacter_idle_count").IntValue;
        // Debug.Log("animIdleStatesCount" + animIdleStatesCount);


        ResetCoroutine();


        //之后应该播放开场动画
        animator.SetTrigger("Hello");
    }

    private void UpdateScreenBounds()
    {
        if (mainCam == null) mainCam = Camera.main;

        Vector3 corner = mainCam.ViewportToWorldPoint(
            new Vector3(1, 1, mainCam.nearClipPlane)
        );

        boundX = corner.x;
        boundY = corner.y;
    }

    void Update()
    {

        //当菜单可见时，有以下可能会关闭菜单
        //1 点击esc
        //2 鼠标点击任意位置 并且鼠标 不在界面上
        if (Input.GetKeyDown(KeyCode.Escape) || (Input.anyKeyDown && !EventSystem.current.IsPointerOverGameObject()))
        {
            UIManager.Instance.ShowMenu(false);
        }
        if (Input.GetMouseButtonUp(1))
        {
            UIManager.Instance.ShowMenu(true);
        }
    }


    void OnMouseDown()
    {
        //仅当没有在看UI时令其可移动
        if (!EventSystem.current.IsPointerOverGameObject())
        {
            canMove = true;
        }
        else
        {
            canMove = false;
        }




        if (canMove)
        {
            if (randomIdle != null) StopCoroutine(randomIdle);
            if (checkCanEyesTrack != null) StopCoroutine(checkCanEyesTrack);
            animator.Play("idle");
            oldVelocity = transform.position;
        }

    }

    void OnMouseDrag()
    {


        //仅当没有在看UI时
        if (canMove)
        {
            //拖拽时动态更新屏幕分辨率
            UpdateScreenBounds();
            onDragFollowPos = mainCam.ScreenToWorldPoint(Input.mousePosition);

            onDragFollowPos.z = 0;
            if (lerpValue < 0.1f)
            {
                lerpValue += 0.02f;
                onDragFollowPos = math.lerp(transform.position, onDragFollowPos, lerpValue);
            }

            //Debug.Log(onDragFollowPos);
            onDragFollowPos.x = Mathf.Clamp(onDragFollowPos.x, -boundX + PADDING, boundX - PADDING);
            onDragFollowPos.y = Mathf.Clamp(onDragFollowPos.y, -boundY + PADDING, boundY - PADDING);

            oldVelocity = transform.position;
            transform.position = onDragFollowPos;
            deltaVelocity = ((Vector2)transform.position - oldVelocity) == Vector2.zero ? deltaVelocity : ((Vector2)transform.position - oldVelocity);

            transform.GetComponent<Rigidbody2D>().gravityScale = 0;
            transform.GetComponent<BoxCollider2D>().enabled = false;
        }
    }

    void OnMouseUp()
    {

        //仅当没有在看UI时
        if (canMove)
        {
            transform.GetComponent<Rigidbody2D>().gravityScale = GRAVITY_SCALE;
            transform.GetComponent<BoxCollider2D>().enabled = true;
            lerpValue = 0.02f;

            // GetComponent<Rigidbody2D>().velocityX = 3;
            GetComponent<Rigidbody2D>().AddForce(deltaVelocity * 8, ForceMode2D.Impulse);

            // Debug.Log($"now {transform.position}  old {oldVelocity}");

            ResetCoroutine();

        }
    }

    /// <summary>
    /// 重启协程
    /// </summary>
    void ResetCoroutine()
    {
        randomIdle = StartCoroutine(CharacterIdle());
        checkCanEyesTrack = StartCoroutine(CheckCanEyesTrack(
            CANNOT_EYES_TRACK_MIN,
            CANNOT_EYES_TRACK_MAX,
            EYES_TRACK_BLOCK_TIME_MIN,
            EYES_TRACK_BLOCK_TIME_MAX));

    }

    /// <summary>
    /// 检测每隔几秒播随机idle
    /// </summary>
    /// <returns></returns>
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

    /// <summary>
    /// 检测每隔A-B秒，眼动将不跟踪C-D秒
    /// </summary>
    /// <returns></returns>
    IEnumerator CheckCanEyesTrack(int wait_min, int wait_max, int block_min, int block_max)
    {
        while (true)
        {
            // Debug.Log("isCheckCanEyesTrack");
            lookTarget.ChangeCanEyesTrack(true);
            //等待随机时间后给他锁了
            int random = UnityEngine.Random.Range(wait_min, wait_max);
            var wait = new WaitForSeconds(random);
            yield return wait;
            lookTarget.ChangeCanEyesTrack(false);
            //将target目标的可眼动变为false

            //锁多久
            int random2 = UnityEngine.Random.Range(block_min, block_max);
            var wait2 = new WaitForSeconds(random2);
            yield return wait2;
            lookTarget.ChangeCanEyesTrack(true);
            //将target目标的可眼动变为true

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
        return;
    }


    /// <summary>
    /// 退出游戏时角色执行的事件
    /// </summary>
    public void OnGameQuitRole()
    {
        animator.SetTrigger("Hello");
    }


    #region 角色创建时的方法组
    /// <summary>
    /// 锚定跟随对象是否存在
    /// </summary>
    void CheckLookTarget()
    {
        if (lookTarget)
        {
            Debug.Log($"跟随对象已存在：{lookTarget.name}");
            return;
        }

        lookTarget = GetComponentInChildren<Cursor>();
        //重设跟随目标
        GetComponentInChildren<CubismLookController>().Target = lookTarget;


    }

    /// <summary>
    /// 加载并重置状态机
    /// </summary>
    void ResetAnimator()
    {

        if (!animator)
        {
            animator = GetComponentInChildren<Animator>();
        }
        foreach (var i in animator.parameters)
        {
            if (i.type == AnimatorControllerParameterType.Trigger)
                animator.ResetTrigger(i.name);
        }
    }



    /// <summary>
    /// 重置眼动参数
    /// </summary>
    /// <param name="_roleName">角色预制体名称</param>
    void ResetCubismLookParameter(string _roleName)
    {
        ParamAngleX = transform.Find($"{_roleName}/Parameters/ParamAngleX").gameObject;
        if (ParamAngleX != null && !ParamAngleX.TryGetComponent<CubismLookParameter>(out _))
        {
            ParamAngleX.AddComponent<CubismLookParameter>();
        }


        ParamAngleY = transform.Find($"{_roleName}/Parameters/ParamAngleY").gameObject;
        if (ParamAngleY != null && !ParamAngleY.TryGetComponent<CubismLookParameter>(out _))
        {
            ParamAngleY.AddComponent<CubismLookParameter>();
        }


        ParamEyeBallX = gameObject.transform.Find($"{_roleName}/Parameters/ParamEyeBallX").gameObject;
        if (ParamEyeBallX != null && !ParamEyeBallX.TryGetComponent<CubismLookParameter>(out _))
        {
            ParamEyeBallX.AddComponent<CubismLookParameter>();
        }


        ParamEyeBallY = gameObject.transform.Find($"{_roleName}/Parameters/ParamEyeBallY").gameObject;
        if (ParamEyeBallY != null && !ParamEyeBallY.TryGetComponent<CubismLookParameter>(out _))
        {
            ParamEyeBallY.AddComponent<CubismLookParameter>();
        }

    }


    #endregion

}
