using UnityEngine;

public class RaycastShooter : MonoBehaviour
{
    public Camera cam;
    public float maxDistance = 200f;
    public LayerMask hitMask = ~0;
    [SerializeField] MonoBehaviour managerObject;

    ShootingGameManager manager;

    void Start()
    {
        if (!cam) cam = Camera.main;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (managerObject is ShootingGameManager m)
            manager = m;
        else
            Debug.LogError("Manager object does not implement IShootingGameManager");
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            bool hitSomething = false;
            Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, hitMask))
            {
                var t = hit.collider.GetComponentInParent<Target>();
                if (t != null)
                {
                    hitSomething = true;
                    t.Hit();
                }
            }

            manager?.RegisterShot(hitSomething);
        }
    }
}


// using UnityEngine;

// public class RaycastShooter : MonoBehaviour
// {
//     public Camera cam;
//     public float maxDistance = 200f;
//     public LayerMask hitMask = ~0;
//     [SerializeField] GridshotManager manager;

//     void Start()
//     {
//         if (!cam) cam = Camera.main;
//         Cursor.lockState = CursorLockMode.Locked;
//         Cursor.visible = false;
//     }

//     void Update()
//     {
//         if (Input.GetMouseButtonDown(0))
//         {
//             bool hitSomething = false;
//             Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
//             if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, hitMask))
//             {
//                 var t = hit.collider.GetComponentInParent<Target>();
//                 if (t != null)
//                 {
//                     hitSomething = true;
//                     t.Hit();
//                 }
//             }
//             if (manager) manager.RegisterShot(hitSomething);
//         }
//     }
// }
