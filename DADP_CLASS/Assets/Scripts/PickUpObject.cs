using UnityEngine;

public class PickUpObject : MonoBehaviour
{
    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void PickUp(Transform holdPoint) //this method tells object it where to transform to
    {
        rb.useGravity = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero; // the last 3 lines set any possible movement to 0 - it will freeze at the hand of the player

        transform.SetParent(holdPoint); //will have the ball move with the holdpoint of the parent
        transform.localPosition = Vector3.zero; //setting it to the * 0, 0, 0 * to the local position of its parent
    }

    public void Drop() 
    {
        rb.useGravity = true; //re-enables gravity. rb = rigidbody
        transform.SetParent(null); ///makes the ball independent of the parent
    }

    public void MoveToHoldPoint(Vector3 targetPosition)
    {
        rb.MovePosition(targetPosition); //taergposition = heldobject position
    }

    public void Throw(Vector3 impulse)
    {
        transform.SetParent(null);
        rb.useGravity = true;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.AddForce(impulse, ForceMode.Impulse);
    }
}