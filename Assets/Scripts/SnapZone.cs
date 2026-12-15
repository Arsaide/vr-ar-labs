using UnityEngine;

public class SnapZone : MonoBehaviour
{
    private void OnTriggerStay(Collider other)
    {
        if (other.attachedRigidbody != null)
        {
            other.transform.position = Vector3.Lerp(other.transform.position, transform.position, Time.deltaTime * 10f);
            other.transform.rotation = Quaternion.Lerp(other.transform.rotation, transform.rotation, Time.deltaTime * 10f);
            other.attachedRigidbody.linearVelocity = Vector3.zero;
            other.attachedRigidbody.angularVelocity = Vector3.zero;
        }
    }
}