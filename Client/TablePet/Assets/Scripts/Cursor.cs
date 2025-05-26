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
    public bool canEyesTrack = true;//如果不可眼动

    void Start()
    {
        canEyesTrack = true;
    }

    void Update()
    {
        Debug.Log($"canEyesTrack:{canEyesTrack}");
    }

    public Vector3 GetPosition()
    {
        if (/*canEyesTrack*/ !Input.GetMouseButton(0) && canEyesTrack)
        {

            var targetPosition = Input.mousePosition;

            targetPosition = Camera.main.ScreenToWorldPoint(targetPosition);
            transform.position = targetPosition;

            return targetPosition;
        }
        else
        {
            return Vector3.zero;
        }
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