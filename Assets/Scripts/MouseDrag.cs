using UnityEngine;

public class MouseDrag : MonoBehaviour
{
    public Transform handAnchor;
    public Transform snapTarget;
    public float snapHeightOffset = 0.08f;
    public bool grabToHand;
    public bool placeToSnapZone;
    private Rigidbody rb;
    private Quaternion initialRotation;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        initialRotation = transform.rotation;
    }

    private void Update()
    {
        if (grabToHand && handAnchor != null)
        {
            placeToSnapZone = false;
            if (rb != null) rb.isKinematic = true;
            transform.position = Vector3.Lerp(transform.position, handAnchor.position + handAnchor.forward * 0.3f, Time.deltaTime * 10f);
            transform.rotation = Quaternion.Lerp(transform.rotation, handAnchor.rotation, Time.deltaTime * 10f);
        }
        else if (placeToSnapZone && snapTarget != null)
        {
            grabToHand = false;
            if (rb != null) rb.isKinematic = true;
            Vector3 targetPos = snapTarget.position + Vector3.up * snapHeightOffset;
            transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * 10f);
            transform.rotation = Quaternion.Lerp(transform.rotation, initialRotation, Time.deltaTime * 10f);
        }
    }
}