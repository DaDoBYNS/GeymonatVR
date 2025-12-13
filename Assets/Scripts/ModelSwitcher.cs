using UnityEngine;
using System.Collections.Generic;

public class ModelSwitcher : MonoBehaviour {
    [Header("Models in Scene")]
    public List<GameObject> models;

    [Header("Hand References (Scene)")]
    public Transform leftPalm;
    public Transform rightPalm;

    private int currentIndex = 0;

    void Start() {
        if (models.Count == 0) {
            Debug.LogError("Nessun modello assegnato al ModelSwitcher");
            return;
        }

        // disattiva tutti
        foreach (var m in models)
            m.SetActive(false);

        ShowModel(0);
    }

    void ShowModel(int index) {
        if (models.Count == 0)
            return;

        // spegne il precedente
        models[currentIndex].SetActive(false);

        currentIndex = Mathf.Clamp(index, 0, models.Count - 1);
        GameObject model = models[currentIndex];

        // reset trasformazioni
        model.transform.localPosition = Vector3.zero;
        model.transform.localRotation = Quaternion.identity;

        // inject mani
        var rotator = model.GetComponent<ModelHandRotator>();
        if (rotator != null) {
            rotator.InitializeHands(leftPalm, rightPalm); 
        }

        model.SetActive(true);
    }

    public void NextModel() {
        int next = (currentIndex + 1) % models.Count;
        ShowModel(next);
    }

    public void PreviousModel() {
        int prev = (currentIndex - 1 + models.Count) % models.Count;
        ShowModel(prev);
    }
}
