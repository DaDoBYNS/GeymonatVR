using UnityEngine;

public class HandTriggerReceiver : MonoBehaviour {
    [Header("Logic")]
    public ModelSwitcher modelSwitcher;
    public bool next = true;

    [Header("Push Animation")]
    public float pushDistance = 0.015f;   // quanto scende (1.5 cm = tanto, 0.01–0.02 è giusto)
    public float pushSpeed = 10f;          // velocità animazione

    private bool pressed;

    private Vector3 startLocalPos;
    private Vector3 targetLocalPos;

    void Start() {
        startLocalPos = transform.localPosition;
        targetLocalPos = startLocalPos;
    }

    void Update() {
        // animazione smooth verso la posizione target
        transform.localPosition = Vector3.Lerp(
            transform.localPosition,
            targetLocalPos,
            Time.deltaTime * pushSpeed
        );
    }

    private void OnTriggerEnter(Collider other) {
        if (!other.CompareTag("Hand"))
            return;

        if (pressed)
            return;

        pressed = true;

        Debug.Log("BOTTONE PREMUTO DALLA MANO");

        // ↓ animazione push
        targetLocalPos = startLocalPos - transform.up * pushDistance;

        if (modelSwitcher == null) {
            Debug.LogError("ModelSwitcher NON assegnato!");
            return;
        }

        if (next)
            modelSwitcher.NextModel();
        else
            modelSwitcher.PreviousModel();
    }

    private void OnTriggerExit(Collider other) {
        if (!other.CompareTag("Hand"))
            return;

        pressed = false;

        // ↑ ritorna su
        targetLocalPos = startLocalPos;
    }
}
