using UnityEngine;

public class DoorController : MonoBehaviour
{
    public bool requiresExtinguisher = false;
    bool isOpen = false;

    void Start()
    {
        // Add and configure HingeJoint
        HingeJoint hinge = gameObject.AddComponent<HingeJoint>();

        // Set anchor
        hinge.anchor = new Vector3(0.45f, 0f, 1f);

        // Set axis
        hinge.axis = new Vector3(1f, 0f, 90f);

        // Configure hinge limits
        JointLimits limits = new JointLimits();
        limits.min = 0f;
        limits.max = 90f;
        hinge.limits = limits;
        hinge.useLimits = true;

        // Configure hinge spring
        JointSpring spring = new JointSpring();
        spring.spring = 0f;
        spring.damper = 0f;
        spring.targetPosition = 0f;
        hinge.spring = spring;
        hinge.useSpring = false;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (isOpen) return;

        if (requiresExtinguisher)
        {
            PlayerInteract pi = other.GetComponent<PlayerInteract>();
            if (pi == null || !pi.IsHoldingExtinguisher())
            {
                // Door won't open — fire is blocking
                return;
            }
        }

        OpenDoor();
    }

    void OpenDoor()
    {
        isOpen = true;

        // Use HingeJoint motor to swing door open
        HingeJoint hinge = GetComponent<HingeJoint>();
        if (hinge != null)
        {
            JointMotor motor = new JointMotor();
            motor.force = 100f;
            motor.targetVelocity = 90f;
            motor.freeSpin = false;
            hinge.motor = motor;
            hinge.useMotor = true;
        }
        else
        {
            // Fallback if hinge not found
            transform.Rotate(0f, -90f, 0f);
        }
    }
}