using UnityEngine;

public class TruckController : MonoBehaviour
{
    public float moveSpeed = 12f;
    public float turnSpeed = 55f;

    void Update()
    {
        float vertical = Input.GetAxis("Vertical");
        float horizontal = Input.GetAxis("Horizontal");

        transform.Translate(Vector3.forward * vertical * moveSpeed * Time.deltaTime);
        if (Mathf.Abs(vertical) > 0.05f)
            transform.Rotate(Vector3.up, horizontal * turnSpeed * Time.deltaTime);
    }
}
