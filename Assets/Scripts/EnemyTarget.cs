using System;
using UnityEngine;

public class EnemyTarget : MonoBehaviour
{
    private GameManager _gm;

    private void Awake()
    {
        _gm = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.TryGetComponent(out Enemy _)) {
            _gm.Loss();
        }
    }
}
