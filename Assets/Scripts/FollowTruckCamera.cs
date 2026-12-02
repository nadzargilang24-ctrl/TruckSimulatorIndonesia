using UnityEngine;

public class FollowTruckCamera : MonoBehaviour
{
    Transform target;
    void Start()
    {
        GameObject truck = GameObject.Find("Truk Indonesia");
        if (truck != null) target = truck.transform;
    }

    void LateUpdate()
    {
        if (target == null) return;
        Vector3 desired = target.position + new Vector3(0, 5, -13);
        transform.position = Vector3.Lerp(transform.position, desired, 4f * Time.deltaTime);
        transform.LookAt(target.position + Vector3.up);
    }
}
