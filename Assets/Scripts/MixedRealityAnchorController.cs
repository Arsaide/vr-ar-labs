using System;
using UnityEngine;
using TMPro;

public class MixedRealityAnchorController : MonoBehaviour
{
    [Header("MR Scene References")]
    public Transform tableSurface;
    public Transform digitalObject;
    public Transform spatialAnchorWindow;
    public TMP_Text anchorStatusText;

    [Header("Anchor Settings")]
    public float objectHeightOffset = 0.1f;
    public Vector3 anchorWindowOffset = new Vector3(0.32f, 0.18f, 0f);

    [Header("Simulator Live Controls")]
    public bool snapObjectToTable;
    public bool moveAnchorRight;
    public bool saveSpatialAnchor;
    public bool resetSavedAnchor;

    private const string KeyPosX = "MR_Anchor_PosX";
    private const string KeyPosY = "MR_Anchor_PosY";
    private const string KeyPosZ = "MR_Anchor_PosZ";
    private const string KeyUuid = "MR_Anchor_UUID";

    private string anchorUuid;
    private bool isAnchored;
    private Vector3 initialObjectPos;
    private Vector3 initialWindowPos;

    private void Awake()
    {
        if (digitalObject != null) initialObjectPos = digitalObject.position;
        if (spatialAnchorWindow != null) initialWindowPos = spatialAnchorWindow.position;
    }

    private void Start()
    {
        LoadAnchorPersistence();
    }

    private void Update()
    {
        if (snapObjectToTable)
        {
            snapObjectToTable = false;
            AttachObjectToTable();
        }

        if (moveAnchorRight)
        {
            moveAnchorRight = false;
            if (spatialAnchorWindow != null)
            {
                spatialAnchorWindow.position += new Vector3(0.15f, 0.05f, 0f);
                UpdateAnchorDisplay("Позицію змінено (не збережено)");
            }
        }

        if (saveSpatialAnchor)
        {
            saveSpatialAnchor = false;
            SaveAnchorPersistence();
        }

        if (resetSavedAnchor)
        {
            resetSavedAnchor = false;
            ClearAnchorPersistence();
        }
    }

    public void AttachObjectToTable()
    {
        if (tableSurface == null || digitalObject == null) return;

        Vector3 targetPos = new Vector3(
            tableSurface.position.x - 0.12f,
            tableSurface.position.y + objectHeightOffset,
            tableSurface.position.z
        );

        digitalObject.position = targetPos;
        digitalObject.rotation = Quaternion.identity;

        if (spatialAnchorWindow != null && !isAnchored)
        {
            spatialAnchorWindow.position = targetPos + anchorWindowOffset;
        }

        UpdateAnchorDisplay("Об'єкт прив'язано до площини Table");
        Debug.Log($"[Scene API] Object snapped to Table plane at {targetPos}");
    }

    public void SaveAnchorPersistence()
    {
        if (spatialAnchorWindow == null) return;

        if (string.IsNullOrEmpty(anchorUuid) || anchorUuid == "NONE")
        {
            anchorUuid = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
        }

        Vector3 pos = spatialAnchorWindow.position;
        PlayerPrefs.SetFloat(KeyPosX, pos.x);
        PlayerPrefs.SetFloat(KeyPosY, pos.y);
        PlayerPrefs.SetFloat(KeyPosZ, pos.z);
        PlayerPrefs.SetString(KeyUuid, anchorUuid);
        PlayerPrefs.Save();

        isAnchored = true;
        UpdateAnchorDisplay("Збережено в Local Persistence");
        Debug.Log($"[Spatial Anchor] Saved UUID={anchorUuid} at Pos={pos}");
    }

    public void LoadAnchorPersistence()
    {
        if (PlayerPrefs.HasKey(KeyUuid) && spatialAnchorWindow != null)
        {
            float x = PlayerPrefs.GetFloat(KeyPosX);
            float y = PlayerPrefs.GetFloat(KeyPosY);
            float z = PlayerPrefs.GetFloat(KeyPosZ);
            anchorUuid = PlayerPrefs.GetString(KeyUuid);

            spatialAnchorWindow.position = new Vector3(x, y, z);
            isAnchored = true;

            if (tableSurface != null && digitalObject != null)
            {
                digitalObject.position = new Vector3(
                    tableSurface.position.x - 0.12f,
                    tableSurface.position.y + objectHeightOffset,
                    tableSurface.position.z
                );
            }

            UpdateAnchorDisplay("Відновлено з пам'яті (Persistent)");
            Debug.Log($"[Spatial Anchor] Restored UUID={anchorUuid} at Pos=({x}, {y}, {z})");
        }
        else
        {
            anchorUuid = "NONE";
            isAnchored = false;
            UpdateAnchorDisplay("Новий сеанс (якір не збережено)");
        }
    }

    public void ClearAnchorPersistence()
    {
        PlayerPrefs.DeleteKey(KeyPosX);
        PlayerPrefs.DeleteKey(KeyPosY);
        PlayerPrefs.DeleteKey(KeyPosZ);
        PlayerPrefs.DeleteKey(KeyUuid);
        PlayerPrefs.Save();

        if (digitalObject != null) digitalObject.position = initialObjectPos;
        if (spatialAnchorWindow != null) spatialAnchorWindow.position = initialWindowPos;

        anchorUuid = "NONE";
        isAnchored = false;
        UpdateAnchorDisplay("Локальний якір очищено");
        Debug.Log("[Spatial Anchor] Local persistence cleared");
    }

    private void UpdateAnchorDisplay(string statusLabel)
    {
        if (anchorStatusText == null || spatialAnchorWindow == null) return;

        Vector3 p = spatialAnchorWindow.position;
        anchorStatusText.text =
            "SPATIAL ANCHOR (MR)\n\n" +
            $"Статус: {statusLabel}\n" +
            $"UUID: {anchorUuid}\n" +
            $"Координати: ({p.x:F2}; {p.y:F2}; {p.z:F2})";
    }
}