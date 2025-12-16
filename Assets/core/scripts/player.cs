using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class player : MonoBehaviour
{
    private Rigidbody _rb;
    private PlayerInputActions _pia;
    [SerializeField] private int _move = 7;
    [SerializeField] private int _coinsCollected = 0;
    private bool _CanJump = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _pia = new PlayerInputActions();
        _pia.Player.Jump.performed += Jump_OnPerformed;
        _pia.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 _dir = _pia.Player.Move.ReadValue<Vector2>() * _move;
        _rb.linearVelocity = new Vector3(_dir.x, _rb.linearVelocity.y, _dir.y);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Collectable"))
        {
            _coinsCollected++;
            Destroy(other.gameObject);
        }
    }
    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Floor")) _CanJump = true;
    }

    private void Awake()
    {
        Debug.Log("Awake");
    }

    private void Jump_OnPerformed(InputAction.CallbackContext obj)
    {
        if (_CanJump)
        {
            _CanJump = false;
            _rb.AddForce(Vector3.up * _move, ForceMode.Impulse);
        }
    }
}
