
using UnityEngine;

public class MainCharacter : MonoBehaviour
{
    public Camera mainCamera;

    Vector3 pos;
    void OMouseDrag()
    {

    }
    // Update is called once per frame
    void Update()
    {

        pos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        pos.z = 0;
        transform.position = pos;
    }
}
