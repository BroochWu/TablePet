
using UnityEngine;

public class MainCharacter : MonoBehaviour
{
    public Camera mainCamera;
    const int GRAVITY_SCALE = 3;

    Vector3 followPos;//跟随的新位置
    Vector3 offsetPos;//相对于按下时鼠标的位置

    void Start()
    {

        transform.GetComponent<Rigidbody2D>().gravityScale = GRAVITY_SCALE;
    }

    void OnMouseDown()
    {
        //应该是托哪拽哪，而不是把物体中心直接赋值
        var nowMouse = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        var nowRole = transform.position;
        offsetPos = nowMouse - nowRole;
    }

    void OnMouseDrag()
    {
        followPos = mainCamera.ScreenToWorldPoint(Input.mousePosition) - offsetPos;

        Debug.Log($"{offsetPos},{Input.mousePosition},{followPos}");
        followPos.z = 0;
        transform.position = followPos;
        transform.GetComponent<Rigidbody2D>().gravityScale = 0;
    }

    void OnMouseUp()
    {
        transform.GetComponent<Rigidbody2D>().gravityScale = GRAVITY_SCALE;

    }
}
