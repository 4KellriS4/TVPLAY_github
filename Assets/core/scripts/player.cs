using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class player : MonoBehaviour
{
    private Rigidbody _rb;
    private PlayerInputActions _pia;
    [SerializeField] private int _move = 10;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _pia = new PlayerInputActions();
        _pia.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 _dir = _pia.Player.Move.ReadValue<Vector2>() * _move;
        _rb.linearVelocity = new Vector3(_dir.x, _rb.linearVelocity.y, _dir.y);
        if (Input.GetKey(KeyCode.Space)) _rb.linearVelocity = new Vector3(_dir.x, _move, _dir.y);
    }
        
    private void Awake()
    {
        Debug.Log("Awake");
    }
}
