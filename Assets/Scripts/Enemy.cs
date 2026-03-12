using Unity.Cinemachine;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    // We want our Enemy class to be able to move.
    // It needs a SPEED
    [SerializeField] private float movementSpeed = 8;
    [SerializeField] private Rigidbody rigidbody;

    [SerializeField] private GameObject projectilePrefab;

    // We want it to move FORWARD in the direction it is facing.
    private void FixedUpdate()
    {
        //rigidbody.MovePosition(position + direction * speed * fixedDeltaTime)
        rigidbody.MovePosition(transform.position + transform.forward * movementSpeed * Time.fixedDeltaTime);

        //rigidbody.AddForce(transform.forward * movementSpeed * Time.fixedDeltaTime * 10);

        if (GlobalSettings.isDebugModeOn)
        {
            Debug.Log(gameObject.name + " is moving!");
        }
    }

    // We want it to be able to turn around as well. (STRETCH GOAL)
}
