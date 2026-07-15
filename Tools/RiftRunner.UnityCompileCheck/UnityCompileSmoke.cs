using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RiftRunner.CompileCheck
{
    public sealed class UnityCompileSmoke : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private Rigidbody2D body;
        [SerializeField] private Button button;

        private void Update()
        {
            if (Input.GetKey(KeyCode.Space))
            {
                body.AddForce(Vector2.up);
            }

            button.interactable = body != null;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
        }

        public void OnPointerUp(PointerEventData eventData)
        {
        }
    }
}
