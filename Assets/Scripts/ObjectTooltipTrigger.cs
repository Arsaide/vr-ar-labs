using UnityEngine;

public class ObjectTooltipTrigger : MonoBehaviour
{
    public GameObject tooltipCanvas;
    public bool forceShowTooltip;

    private void Start()
    {
        if (tooltipCanvas != null)
            tooltipCanvas.SetActive(false);
    }

    private void Update()
    {
        if (forceShowTooltip && tooltipCanvas != null && !tooltipCanvas.activeSelf)
            tooltipCanvas.SetActive(true);
    }

    private void OnMouseEnter()
    {
        if (tooltipCanvas != null)
            tooltipCanvas.SetActive(true);
    }

    private void OnMouseExit()
    {
        if (!forceShowTooltip && tooltipCanvas != null)
            tooltipCanvas.SetActive(false);
    }
}