using System.Collections;
using UnityEngine;

namespace ModernMalick.Huntwave
{
    [RequireComponent(typeof(CapsuleCollider))]
    public class PlayerHeight : MonoBehaviour
    {
        [Header("Ground Collider")]
        [SerializeField] private SphereCollider groundCollider;
        [SerializeField] private float groundColliderOffsetY;
        
        [Header("Crouch")]
        [SerializeField] private float crouchCapsuleHeight;
        [SerializeField] private float crouchTransitionDuration;
        
        [Header("Stand Clearance")]
        [SerializeField] private LayerMask standClearanceMask;
        
        public bool IsStanding => Mathf.Approximately(_capsuleCollider.height, _baseCapsuleHeight);
        
        private CapsuleCollider _capsuleCollider;
        private float _baseCapsuleHeight;
        private float _baseSphereOffsetY;
        private Coroutine _crouchRoutine;
        
        private void Awake()
        {
            _capsuleCollider = GetComponent<CapsuleCollider>();
            _baseCapsuleHeight = _capsuleCollider.height;
            _baseSphereOffsetY = groundCollider.center.y;
        }
        
        public bool CanStandUp()
        {
            Physics.Raycast(StandClearanceOrigin, transform.up, out var hit, StandClearanceDirection.y, standClearanceMask);
            return hit.collider == null;
        }
        
        public void ToggleCrouch(bool crouching)
        {
            var targetHeight = crouching ? crouchCapsuleHeight : _baseCapsuleHeight;
            var targetSphereY = crouching ? groundColliderOffsetY : _baseSphereOffsetY;
            if (_crouchRoutine != null) StopCoroutine(_crouchRoutine);
            _crouchRoutine = StartCoroutine(ResizeCollidersRoutine(targetHeight, targetSphereY, crouchTransitionDuration));
        }
        
        private IEnumerator ResizeCollidersRoutine(float targetHeight, float targetSphereY, float duration)
        {
            var elapsedTime = 0f;

            if (duration <= 0f) {
                _capsuleCollider.height = targetHeight;
                groundCollider.center = new Vector3(groundCollider.center.x, targetSphereY, groundCollider.center.z);
                yield break;
            }

            while (elapsedTime < duration) {
                elapsedTime += Time.deltaTime;
                var t = Mathf.Clamp01(elapsedTime / duration);
                _capsuleCollider.height = Mathf.Lerp(_capsuleCollider.height, targetHeight, t);
                var currentSphereY = Mathf.Lerp(groundCollider.center.y, targetSphereY, t);
                groundCollider.center = new Vector3(groundCollider.center.x, currentSphereY, groundCollider.center.z);
                yield return null;
            }

            _capsuleCollider.height = targetHeight;
            groundCollider.center = new Vector3(groundCollider.center.x, targetSphereY, groundCollider.center.z);
        }

        private Vector3 StandClearanceOrigin => transform.position + (Vector3.up * _capsuleCollider.height / 2);
        private Vector3 StandClearanceDirection => transform.up * (_baseCapsuleHeight - crouchCapsuleHeight);

        private void OnDrawGizmosSelected()
        {
            if (!_capsuleCollider || !groundCollider) return;
            Gizmos.color = Color.red;
            Gizmos.DrawRay(StandClearanceOrigin, StandClearanceDirection );
        }
    }
}