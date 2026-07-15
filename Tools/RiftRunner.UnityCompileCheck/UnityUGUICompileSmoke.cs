using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RiftRunner.CompileCheck
{
    public sealed class UnityUGUICompileSmoke : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private Button button;

        public void OnPointerDown(PointerEventData eventData)
        {
            button.interactable = false;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            button.interactable = true;
        }
    }
}
