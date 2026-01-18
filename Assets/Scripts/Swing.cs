using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Swing : MonoBehaviour
{
    [SerializeField] private InputReader _inputReader;
    [SerializeField] private float _pushForce = 5f;

    private Rigidbody _rigidbody;
    
    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        _inputReader.SwingPushed += Push;
    }

    private void OnDisable()
    {
        _inputReader.SwingPushed -= Push;
    }

    private void Push()
    {
        _rigidbody.AddForce(transform.right * _pushForce, ForceMode.Impulse);
    }
}
