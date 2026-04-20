using UnityEngine;

public class ZoomItem : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Camera zoomCamera;

    private bool isZoomed = false;

    private void Start()
    {
        if (mainCamera != null)
            mainCamera.enabled = true;
        if (zoomCamera != null)
            zoomCamera.enabled = false;
    }

    private void Update()
    {
        if (isZoomed && Input.GetMouseButtonDown(0))
        {
            Use();
        }
    }

    public void Use()
    {
        isZoomed = !isZoomed;

        if (mainCamera != null)
            mainCamera.enabled = !isZoomed;
        if (zoomCamera != null)
            zoomCamera.enabled = isZoomed;
    }

    public void OnClick()
    {
        Use();
    }
}