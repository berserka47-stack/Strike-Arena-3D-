using UnityEngine;

namespace StrikeArena.Environment
{
    /// <summary>
    /// Slow cinematic camera orbit intended for the title/menu backdrop only.
    /// Disable this component when switching to a gameplay camera.
    /// </summary>
    public sealed class ArenaBackdropOrbit : MonoBehaviour
    {
        [SerializeField] private Vector3 lookAtPoint = new Vector3(0f, 4f, 0f);
        [SerializeField, Min(10f)] private float radius = 36f;
        [SerializeField, Min(0f)] private float height = 8f;
        [SerializeField, Range(0f, 20f)] private float degreesPerSecond = 3.5f;

        private float angle;

        private void Start()
        {
            Vector3 offset = transform.position - lookAtPoint;
            angle = Mathf.Atan2(offset.x, offset.z) * Mathf.Rad2Deg;
            if (offset.sqrMagnitude < 1f)
                angle = 180f;
            ApplyOrbit();
        }

        private void LateUpdate()
        {
            angle += degreesPerSecond * Time.deltaTime;
            if (angle >= 360f) angle -= 360f;
            ApplyOrbit();
        }

        private void ApplyOrbit()
        {
            float radians = angle * Mathf.Deg2Rad;
            Vector3 position = lookAtPoint + new Vector3(
                Mathf.Sin(radians) * radius,
                height,
                Mathf.Cos(radians) * radius);
            transform.position = position;
            transform.LookAt(lookAtPoint);
        }
    }
}