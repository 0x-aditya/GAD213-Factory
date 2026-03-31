using ScriptLibrary.VectorUtils;
using UnityEngine;

namespace Movement
{
    [RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer))]
    public class PlayerMovement : ScriptLibrary.Inputs.Vector2Input
    {
        [Header("Movement Settings")]
        [SerializeField] private float speed = 1;
        [SerializeField] private AnimationCurve speedCurve;

        private Rigidbody2D _rigidbody;
        private Animator _animator;
        private SpriteRenderer _sprite;
        
        private static readonly int MoveX = Animator.StringToHash("MoveX");
        private static readonly int MoveY = Animator.StringToHash("MoveY");

        void Start()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
            _animator = GetComponent<Animator>();
            _sprite = GetComponent<SpriteRenderer>();
        }
        
        private float _inputTimer;
        public static Vector2 _lastInput = Vector2.down;

        void FixedUpdate()
        {
            _inputTimer += Time.fixedDeltaTime;

            if (VectorInput == Vector2.zero)
            {
                _inputTimer = 0;
                _animator.SetFloat("MoveX", _lastInput.y * 0.5f);
                _animator.SetFloat("MoveY", _lastInput.x * 0.5f);
            }
            else
            {
                if (Mathf.Abs(VectorInput.x) > Mathf.Abs(VectorInput.y))
                    _lastInput = new Vector2(Mathf.Sign(VectorInput.x), 0);
                else
                    _lastInput = new Vector2(0, Mathf.Sign(VectorInput.y));

                _animator.SetFloat("MoveX", _lastInput.y);
                _animator.SetFloat("MoveY", _lastInput.x);
            }

            float modifiedSpeed = speedCurve.Evaluate(_inputTimer) * speed;
            _rigidbody.linearVelocity = VectorInput.normalized * modifiedSpeed;
        }
    }
}
