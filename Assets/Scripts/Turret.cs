using System;
using System.Collections;
using System.Linq;
using UnityEngine;

public class Turret : MonoBehaviour
{
    public TurretConfig config;
    public Bullet bulletPrefab;
    public Transform muzzle;

    private GameManager _gm;
    private Transform _target;

    private bool _ready;
    
    private void OnEnable()
    {
        _gm = GameObject.Find("GameManager").GetComponent<GameManager>();
        _ready = true;
    }

    private void Update()
    {
        if (_gm.gameOver) {
            StopAllCoroutines();
            return;
        }

        if (_ready) {
            ScanForTargets();
            if (_target != null) {
                LookAtTarget();
                Instantiate(bulletPrefab, muzzle.position, Quaternion.identity).Init(config.bulletSpeed, _target, config.damage);
                StartCoroutine(CooldownCoroutine());
            }
        }

        LookAtTarget();
    }

    void LookAtTarget()
    {
        if (_target != null) {
            Vector2 direction = _target.position - transform.position;
            transform.rotation = Quaternion.FromToRotation(Vector3.right, direction);
        }
    }

    IEnumerator CooldownCoroutine()
    {
        _ready = false;
        yield return new WaitForSecondsRealtime(config.shootingFrequency);
        _ready = true;
    }

    void ScanForTargets()
    {
        Transform target = FindObjectsByType<Enemy>(FindObjectsSortMode.None).OrderBy((e) => Distance(e.transform))
            .FirstOrDefault()?.transform;
    
        if(target != null)
            _target = Distance(target) > config.detectRadius ? null : target;
    }

    float Distance(Transform target) => Vector3.Distance(target.position, transform.position);
    

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, config.detectRadius);
    }
#endif
}
