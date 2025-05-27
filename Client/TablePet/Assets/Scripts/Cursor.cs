using Live2D.Cubism.Framework.LookAt;
using UnityEngine;

public class CubismLookTarget : MonoBehaviour, ICubismLookTarget
{
    bool canEyesTrack { get; set; }//如果不可眼动


    float elapsedTime = 0;//当前缓动眼动持续时间
    const int DURATION_TIME = 1;//当前缓动眼动目标时间，将在X秒后直接赋值
    const float CHANGE_CAN_EYES_TRACK_LERP_FREQ = 0.05f;//切换眼动状态时，刚开始时的SLERP速率



    Vector3 targetPos;
    Camera mainCam;





    void Start()
    {
        canEyesTrack = true;
        mainCam = Camera.main;
#if !UNITY_EDITOR
        GetComponent<SpriteRenderer>().enabled = false;
#endif
    }

    // void Update()
    // {
    //     Debug.Log($"elapsedTime:{elapsedTime}");
    // }


    public Vector3 GetPosition()
    {
        if (!Input.GetMouseButton(0) && canEyesTrack)
        {
            if (elapsedTime <= DURATION_TIME)
            {
                elapsedTime += Time.deltaTime;
                targetPos = Vector3.Lerp(targetPos, mainCam.ScreenToWorldPoint(Input.mousePosition), CHANGE_CAN_EYES_TRACK_LERP_FREQ);
            }
            else
            {
                targetPos = mainCam.ScreenToWorldPoint(Input.mousePosition);
            }
        }

        else
        {
            if (elapsedTime <= DURATION_TIME)
            {
                elapsedTime += Time.deltaTime;
                targetPos = Vector3.Lerp(targetPos, transform.parent.position, CHANGE_CAN_EYES_TRACK_LERP_FREQ);
            }
            else
            {
                targetPos = transform.parent.position;
            }
        }
        targetPos.z = 0;
        transform.position = targetPos;
        return targetPos;
    }

    /// <summary>
    /// 仅使用此方法更改可眼动状态
    /// </summary>
    /// <param name="a">要改为true还是false</param>
    public void ChangeCanEyesTrack(bool a)
    {
        canEyesTrack = a;
        elapsedTime = 0;
    }


    public bool IsActive()
    {
        return true;
    }
}