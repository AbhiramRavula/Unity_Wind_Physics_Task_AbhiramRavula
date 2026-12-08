using UnityEngine;

namespace DroneCombat
{
    /// <summary>
    /// Smoothly follows the player drone from behind and above, tracking its heading.
    /// </summary>
    public class DroneCameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 localOffset = new Vector3(0f, 3.2f, -7.5f);
        [SerializeField] private float positionSmoothTime = 0.12f;
        [SerializeField] private float rotationSmoothSpeed = 8f;
        [SerializeField] private float lookAheadDistance = 6f;

        private Vector3 velocityRef;

        private void LateUpdate()
        {
            if (target == null) return;

            // Use horizontal yaw only so drone pitch/roll banking doesn't tilt the camera
            Quaternion flatYaw = Quaternion.Euler(0f, target.eulerAngles.y, 0f);
            Vector3 desiredPosition = target.position + (flatYaw * localOffset);
            transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref velocityRef, positionSmoothTime);

            Vector3 lookTarget = target.position + (flatYaw * Vector3.forward) * lookAheadDistance;
            Quaternion desiredRotation = Quaternion.LookRotation(lookTarget - transform.position, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, rotationSmoothSpeed * Time.deltaTime);
        }
    }
}
