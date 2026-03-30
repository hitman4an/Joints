using UnityEngine;

public class Catapult : MonoBehaviour
{
    [SerializeField] private Rigidbody _projectilePrefab;
    [SerializeField] private Transform _spawnPoint;
    
    private Rigidbody _rigidbody;
    private SpringJoint _spring;
    private Rigidbody _projectile;

    private float _initialSpring = 100f;
    private float _launchSpring = 2000f;
    private float _initialAngle = -90f;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _spring = GetComponent<SpringJoint>();        
    }

    private void Start()
    {
        _projectile = Instantiate(_projectilePrefab, _spawnPoint.position, Quaternion.identity);
    }

    [ContextMenu("RunCatapult")]
    private void Shoot()
    {
        _spring.spring = _launchSpring;
                
        _projectile.isKinematic = false;
        _projectile.useGravity = true;
    }

    [ContextMenu("ReloadCatapult")]
    private void Reload()
    {
        if (_projectile != null)
            Destroy(_projectile);
        
        _spring.spring = _initialSpring;
        transform.rotation = Quaternion.Euler(0f, 0f, _initialAngle);

        _projectile = Instantiate(_projectilePrefab, _spawnPoint.position, Quaternion.identity);
    }
}
