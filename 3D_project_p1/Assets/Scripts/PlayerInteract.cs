using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    public Transform holdPoint;
    public float grabRange = 3f;
    public float sprayRange = 10f; // 🔥 increased range

    public GameObject sprayEffect; // optional (assign later)

    GameObject heldObject;
    Camera playerCamera;

    void Start()
    {
        playerCamera = GetComponentInChildren<Camera>();
    }

    void Update()
    {
        // E to grab or drop
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (heldObject != null)
                Drop();
            else
                TryGrab();
        }

        // Hold left click to spray
        if (Input.GetMouseButton(0) && IsHoldingExtinguisher())
        {
            TrySpray();

            if (sprayEffect != null)
                sprayEffect.SetActive(true);
        }
        else
        {
            if (sprayEffect != null)
                sprayEffect.SetActive(false);
        }
    }

    void TryGrab()
    {
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, grabRange))
        {
            if (hit.collider.CompareTag("Extinguisher"))
            {
                Grab(hit.collider.gameObject);
            }
        }
    }

    void Grab(GameObject obj)
    {
        heldObject = obj;

        Rigidbody rb = heldObject.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        heldObject.transform.SetParent(holdPoint);
        heldObject.transform.localPosition = Vector3.zero;
        heldObject.transform.localRotation = Quaternion.identity;
    }

    void Drop()
    {
        Rigidbody rb = heldObject.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
        }

        heldObject.transform.SetParent(null);
        heldObject = null;
    }

    void TrySpray()
    {
        Collider[] hits = Physics.OverlapSphere(
            playerCamera.transform.position + playerCamera.transform.forward * 2f,
            2.5f
        );

        foreach (Collider col in hits)
        {
            FireBehavior fire = col.GetComponentInParent<FireBehavior>();
            if (fire != null)
            {
                fire.Extinguish(Time.deltaTime * 2f);
            }
        }
    }

    public bool IsHoldingExtinguisher()
    {
        return heldObject != null && heldObject.CompareTag("Extinguisher");
    }
}