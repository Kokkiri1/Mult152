using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerThrow : MonoBehaviour
{
    public InputActionReference throwAction;

    public PlayerGrab playerGrab;

    public float throwForce = 20f;

    [Header("Animation")]
    public PlayerAnimatorController animatorController;

    void Update()
    {
        if (throwAction.action.triggered)
        {
            if (playerGrab.HeldObject == null)
            {
                return;
            }
            animatorController?.PlayThrow();
            ThrowObject();
        }
    }

    void ThrowObject()
    {
        if (playerGrab.HeldObject == null)
        {
            Debug.Log("No Object Held!");
            return;
        }

        GrabObject item = playerGrab.HeldObject.GetComponent<GrabObject>();

        if (!item.canBeThrown)
        {
            Debug.Log(item.itemName + " cannot be thrown.");
            return;
        }

        Rigidbody rb = playerGrab.HeldObject.GetComponent<Rigidbody>();

        if(rb == null)
        {
            Debug.Log("Help Object is missing Rigidbody!");
            return;
        }

        playerGrab.ReleaseHeldObject();

        rb.isKinematic = false;
        rb.AddForce(transform.forward * throwForce, ForceMode.Impulse);
    }
}