using System;
using System.Collections;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public Rigidbody2D rb;

    private float _speed;
    private int _damage;
    private Transform _target;
    private Vector3 _lastDirection;

    private readonly int _lifetime = 10;
    
    public void Init(float speed, Transform target, int damage)
    {
        _speed = speed;
        _target = target;
        _damage = damage;

        StartCoroutine(Kill());
    }

    private void OnDestroy()
    {
        StopAllCoroutines();
    }

    IEnumerator Kill()
    {
        yield return new WaitForSecondsRealtime(_lifetime);
        Destroy(gameObject);
    }

    private void FixedUpdate()
    {
        var direction = _target == null ? _lastDirection : _target.position - transform.position;
        rb.linearVelocity = direction.normalized * _speed;

        _lastDirection = direction;
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.TryGetComponent(out Enemy enemy)) {
            enemy.Hurt(_damage);
            Destroy(gameObject);
        }
    }
}
