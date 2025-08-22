using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Enemy : MonoBehaviour
{
    private Rigidbody _rigidbody;
    private Vector3 _direction;

    [SerializeField] private float _speed = 10f;

    public Rigidbody Rigidbody => _rigidbody;


    public void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    public void Init(Vector3 direction)
    {
        _direction = direction;
    }

    private void FixedUpdate()
    {
        _rigidbody.Move(transform.position + _direction * (Time.fixedDeltaTime * _speed), Quaternion.identity);
    }
}
