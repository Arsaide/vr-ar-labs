using UnityEngine;
using TMPro;

public class HandAssemblyController : MonoBehaviour
{
    [Header("Assembly Objects")]
    public Transform leftHandAnchor;
    public Transform rightHandAnchor;
    public Transform partObject;
    public Transform assemblySlot;
    public Renderer slotRenderer;

    [Header("Physical Controls")]
    public Transform pokeButtonCap;
    public Transform toggleSwitchLever;
    public Transform sliderKnob;
    public TMP_Text statusDisplay;

    [Header("Hand Simulation Controls")]
    public bool pinchGrabPart;
    public bool insertIntoSlot;
    public bool pokePressButton;
    public bool toggleSwitchState;
    [Range(0f, 1f)] public float fingerSliderValue = 0.5f;

    private bool isAssembled;
    private Vector3 buttonStartLocalPos;
    private float slotSnapDistance = 0.15f;

    private void Start()
    {
        if (pokeButtonCap != null)
            buttonStartLocalPos = pokeButtonCap.localPosition;

        UpdateSlotVisual(false);
        UpdateStatus("Очікування складання вузла...");
    }

    private void Update()
    {
        HandleHandGrabAndSnap();
        HandlePhysicalControls();
    }

    private void HandleHandGrabAndSnap()
    {
        if (partObject == null || assemblySlot == null) return;

        if (pinchGrabPart)
        {
            insertIntoSlot = false;
            isAssembled = false;
            Transform hand = rightHandAnchor != null ? rightHandAnchor : leftHandAnchor;
            if (hand != null)
            {
                partObject.position = Vector3.Lerp(partObject.position, hand.position + hand.forward * 0.12f, Time.deltaTime * 12f);
                partObject.rotation = Quaternion.Lerp(partObject.rotation, hand.rotation, Time.deltaTime * 12f);
            }
            UpdateSlotVisual(false);
            UpdateStatus("Жест Pinch: утримання деталі");
        }
        else if (insertIntoSlot || Vector3.Distance(partObject.position, assemblySlot.position) < slotSnapDistance)
        {
            partObject.position = Vector3.Lerp(partObject.position, assemblySlot.position + Vector3.up * 0.04f, Time.deltaTime * 12f);
            partObject.rotation = Quaternion.Lerp(partObject.rotation, assemblySlot.rotation, Time.deltaTime * 12f);

            if (!isAssembled)
            {
                isAssembled = true;
                UpdateSlotVisual(true);
                UpdateStatus("Вузол зібрано та зафіксовано!");
            }
        }
    }

    private void HandlePhysicalControls()
    {
        if (pokeButtonCap != null)
        {
            Vector3 targetBtnPos = pokePressButton
                ? buttonStartLocalPos + Vector3.down * 0.025f
                : buttonStartLocalPos;
            pokeButtonCap.localPosition = Vector3.Lerp(pokeButtonCap.localPosition, targetBtnPos, Time.deltaTime * 15f);

            if (pokePressButton)
                UpdateStatus("Poke Interaction: кнопка натиснута пальцем");
        }

        if (toggleSwitchLever != null)
        {
            float targetAngle = toggleSwitchState ? 35f : -35f;
            Quaternion targetRot = Quaternion.Euler(targetAngle, 0f, 0f);
            toggleSwitchLever.localRotation = Quaternion.Lerp(toggleSwitchLever.localRotation, targetRot, Time.deltaTime * 12f);
        }

        if (sliderKnob != null)
        {
            float zOffset = Mathf.Lerp(-0.12f, 0.12f, fingerSliderValue);
            Vector3 pos = sliderKnob.localPosition;
            pos.z = zOffset;
            sliderKnob.localPosition = pos;
        }
    }

    private void UpdateSlotVisual(bool assembled)
    {
        if (slotRenderer != null)
            slotRenderer.material.color = assembled ? Color.green : new Color(0.85f, 0.55f, 0.1f);
    }

    private void UpdateStatus(string msg)
    {
        if (statusDisplay != null)
            statusDisplay.text = msg;
    }
}