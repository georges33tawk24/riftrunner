using UnityEngine;

namespace RiftRunner.Presentation
{
[DisallowMultipleComponent]
public sealed class ParallaxLayer2D : MonoBehaviour
{
    [SerializeField] private float horizontalFactor = 0.08f;
    private Transform cameraTransform;
    private Vector3 origin;

    public void Configure(float configuredHorizontalFactor)
    {
        horizontalFactor = Mathf.Clamp(configuredHorizontalFactor, 0f, 0.5f);
        origin = transform.position;
    }

    private void Start()
    {
        origin = transform.position;
        Camera main = Camera.main;
        cameraTransform = main == null ? null : main.transform;
    }

    private void LateUpdate()
    {
        if (cameraTransform == null)
        {
            Camera main = Camera.main;
            cameraTransform = main == null ? null : main.transform;
        }

        if (cameraTransform != null)
        {
            transform.position = new Vector3(
                origin.x + cameraTransform.position.x * horizontalFactor,
                origin.y,
                origin.z);
        }
    }
}
}
