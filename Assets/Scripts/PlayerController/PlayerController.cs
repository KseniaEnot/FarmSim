using UnityEngine;

public class PlayerController : MonoBehaviour, IMoveable, IGeterPlayerInfo
{
    [SerializeField] private float _speed;
    private Vector2 _playerDirection;
    private Rigidbody2D _rb;

    //todo: set speed and another params from config
    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _playerDirection = new Vector2(0, -1);
    }

    public void Move(Vector2 vectorMove)
    {
        _rb.linearVelocity = new Vector2(_speed * vectorMove.x, _speed * vectorMove.y);
    }
    public void MoveWithSpeed(Vector2 vectorMove, float speed)
    {
        _rb.linearVelocity = new Vector2(speed * vectorMove.x, speed * vectorMove.y);
    }

    public void Rotate(Vector2 vectorRotate)
    {
        if (vectorRotate != Vector2.zero)
        {
            _playerDirection = vectorRotate;
        }
    }

    private void rotateAndMove(Vector2 vector)
    {
        Rotate(vector);
        Move(vector);
    }

    public Vector3 InteractPos()
    {
        Vector3 worldPos = gameObject.transform.position + new Vector3(_playerDirection.x, _playerDirection.y, 0);
        return worldPos;
    }

    private void OnEnable()
    {
        SimpleEventBus.OnMove += rotateAndMove;
    }

    private void OnDisable()
    {
        SimpleEventBus.OnMove -= rotateAndMove;
    }
}
