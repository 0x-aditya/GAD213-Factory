using UnityEngine;

namespace Movement
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMovement : ScriptLibrary.Inputs.Vector2Input
    {
        [SerializeField] private float speed = 1;
        [SerializeField] private AnimationCurve speedCurve;

        private Rigidbody2D _rigidbody;

        void Start()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
        }

        private float _inputTimer;
        void FixedUpdate()
        {
            _inputTimer += Time.fixedDeltaTime;
            if (VectorInput == Vector2.zero)
            {
                _inputTimer = 0;
            }
            
            float modifiedSpeed = speedCurve.Evaluate(_inputTimer) * speed;
            Vector2 directionalSpeed = VectorInput.normalized * modifiedSpeed;
            
            _rigidbody.linearVelocity = directionalSpeed;
        }
    }
}