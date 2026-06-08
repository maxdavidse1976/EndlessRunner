using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] float _moveSpeed;
    [SerializeField] float _jumpForce;
    [SerializeField] Rigidbody2D _rigidbody;

    void Start()
    {
        
    }

    void Update()
    {
        _rigidbody.linearVelocity = new Vector2(_moveSpeed, _rigidbody.linearVelocity.y);
       if (Keyboard.current[Key.Space].wasPressedThisFrame)
        {
            _rigidbody.linearVelocity = new Vector2(_rigidbody.linearVelocity.x, _jumpForce);
        }
    }
}
