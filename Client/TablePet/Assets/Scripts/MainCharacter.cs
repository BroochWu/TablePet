using Unity.Mathematics;
using UnityEngine;

public class MainCharacter : MonoBehaviour
{
    public Camera mainCamera;
    const int GRAVITY_SCALE = 3;

    float lerpValue = 0.02f;

    Vector3 followPos;//跟随的新位置
    // Vector3 offsetPos;//相对于按下时鼠标的位置

    void Start()
    {

        transform.GetComponent<Rigidbody2D>().gravityScale = GRAVITY_SCALE;
    }

    // void OnMouseDown()
    // {
    //     //应该是托哪拽哪，而不是把物体中心直接赋值
    //     var nowMouse = mainCamera.ScreenToWorldPoint(Input.mousePosition);
    //     var nowRole = transform.position;
    //     offsetPos = nowMouse - nowRole;
    // }

    void OnMouseDrag()
    {
        followPos = mainCamera.ScreenToWorldPoint(Input.mousePosition) /*- offsetPos*/;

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

    }
}
