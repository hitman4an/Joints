using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Swing : MonoBehaviour
{
    [SerializeField] private float _force;
    
    private Rigidbody _rigidbody;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    [ContextMenu("RunSwing")]
    public void Perform()
    {
        _rigidbody.isKinematic = false;
        _rigidbody.AddForce(Vector3.forward * _force, ForceMode.Impulse);        
    }
}
