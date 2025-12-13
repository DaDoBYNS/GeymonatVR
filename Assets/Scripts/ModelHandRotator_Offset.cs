using UnityEngine;

public class ModelHandRotator : MonoBehaviour {
    [Header("Hand References")]
    public Transform leftHand;
    public Transform rightHand;

    [Header("Rotation Settings")]
    public float activationDistance = 0.25f;
    public float smoothing = 8f;

    private Quaternion savedRotation;
    private Quaternion startRotation;

    private Vector3 startAxis;
    private bool isTwoHandRotating = false;

    void OnEnable() {
        savedRotation = transform.rotation;
        isTwoHandRotating = false;
    }

    void Start() {
        savedRotation = transform.rotation;
    }

    void Update() {
        bool leftValid = IsHandValid(leftHand);
        bool rightValid = IsHandValid(rightHand);

        // 🚫 Nessuna o una sola mano → stop
        if (!(leftValid && rightValid)) {
            if (isTwoHandRotating) {
                savedRotation = transform.rotation;
                isTwoHandRotating = false;
            }
            return;
        }

        Vector3 currentAxis = rightHand.position - leftHand.position;

        if (currentAxis.sqrMagnitude < 0.0001f)
            return;

        // ▶️ Inizio rotazione a due mani
        if (!isTwoHandRotating) {
            startAxis = currentAxis.normalized;
            startRotation = savedRotation;
            isTwoHandRotating = true;
        }

        Quaternion deltaRotation = Quaternion.FromToRotation(
            startAxis,
            currentAxis.normalized
        );

        Quaternion targetRotation = deltaRotation * startRotation;

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            Time.deltaTime * smoothing
        );
    }

    public void InitializeHands(Transform left, Transform right) {
        leftHand = left;
        rightHand = right;

        savedRotation = transform.rotation;
        isTwoHandRotating = false;
    }

    bool IsHandValid(Transform hand) {
        if (hand == null)
            return false;

        return Vector3.Distance(hand.position, transform.position) <= activationDistance;
    }
}
