// using UnityEngine;

// public class Cursor : MonoBehaviour
// {
//     Camera camera;
//     void Awake()
//     {
//         if (!camera) camera = GameObject.FindWithTag("MainCamera").gameObject.GetComponent<Camera>();
//     }
//     void Update()
//     {
//         transform.position = camera.ScreenToWorldPoint(Input.mousePosition);
//         Debug.Log(transform.position);
//     }
// }

using Live2D.Cubism.Framework.LookAt;
using UnityEngine;

public class CubismLookTarget : MonoBehaviour, ICubismLookTarget
{


    public Vector3 GetPosition()
    {
        var targetPosition = Input.mousePosition;

        targetPosition = Camera.main.ScreenToWorldPoint(targetPosition);
        transform.position = targetPosition;

        return targetPosition;
    }

    // void Update()
    // {
    //     transform.position = Input.mousePosition;
    // }

    public bool IsActive()
    {
        return true;
    }
}