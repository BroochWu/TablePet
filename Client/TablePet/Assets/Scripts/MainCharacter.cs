
using UnityEngine;

public class MainCharacter : MonoBehaviour
{
    public Camera mainCamera;

    Vector3 pos;
    void OnMouseDrag()
    {
        Debug.Log("success");
        pos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        pos.z = 0;
        transform.position = pos;
        transform.GetComponent<Rigidbody2D>().gravityScale = 0;
    }

    void OnMouseUp()
    {
        transform.GetComponent<Rigidbody2D>().gravityScale = 2;

    }
}
