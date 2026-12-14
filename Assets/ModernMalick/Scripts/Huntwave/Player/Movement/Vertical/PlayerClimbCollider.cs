using System.Collections.Generic;
using UnityEngine;

namespace ModernMalick.Huntwave
{
    [RequireComponent(typeof(BoxCollider))]
    public class PlayerClimbCollider : MonoBehaviour
    {
        private readonly List<Collider> _currentColliders = new();
        private Transform _camera;

        private void Awake() => _camera = Camera.main?.transform;

        private void Update() => transform.eulerAngles = new Vector3(0, _camera.eulerAngles.y, 0);

        public bool HasColliders => _currentColliders.Count > 0;
        
        private void OnTriggerEnter(Collider other) => _currentColliders.Add(other);

        private void OnTriggerExit(Collider other) => _currentColliders.Remove(other);
    }
}