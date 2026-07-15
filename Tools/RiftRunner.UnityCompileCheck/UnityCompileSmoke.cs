using UnityEngine;

namespace RiftRunner.CompileCheck
{
    public sealed class UnityCompileSmoke : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D body = null;

        private void Update()
        {
            if (UnityEngine.Input.GetKey(KeyCode.Space))
            {
                body.AddForce(Vector2.up);
            }
        }
    }
}
