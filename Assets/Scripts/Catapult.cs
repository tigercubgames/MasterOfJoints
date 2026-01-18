using UnityEngine;

[RequireComponent(typeof(SpringJoint))]
[RequireComponent(typeof(Rigidbody))]
public class Catapult : MonoBehaviour
{
    [SerializeField] private InputReader _inputReader;
    [SerializeField] private BallSpawner _ballSpawner;
    
    [SerializeField] private Transform _loadedAnchorPoint;
    [SerializeField] private Transform _firedAnchorPoint;

    private SpringJoint _springJoint;
    private Rigidbody _rigidbody;
    
    private void Awake()
    {
        _springJoint = GetComponent<SpringJoint>();
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        SetLoadedPosition();
        _ballSpawner.Spawn();
    }

    private void OnEnable()
    {
        _inputReader.CatapultFired += Fire;
        _inputReader.CatapultReloaded += Reload;
    }

    private void OnDisable()
    {
        _inputReader.CatapultFired -= Fire;
        _inputReader.CatapultReloaded -= Reload;
    }

    private void Fire()
    {
        _springJoint.connectedAnchor = _firedAnchorPoint.position;
        _rigidbody.WakeUp();
    }

    private void Reload()
    {
        SetLoadedPosition();
        _ballSpawner.Spawn();
    }
    
    private void SetLoadedPosition()
    {
        _springJoint.connectedAnchor = _loadedAnchorPoint.position;
        _rigidbody.WakeUp();
    }
}
