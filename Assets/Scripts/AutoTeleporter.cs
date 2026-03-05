using UnityEngine;

public class AutoTeleporter : MonoBehaviour
{
    [SerializeField] private Vector3 originalPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        originalPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        GetComponent<Rigidbody>().AddTorque(new Vector3(12, 0, 0));

        if(transform.position.y < 4)
        {
            transform.position = originalPosition;
        }
    }
}
