using System;
using UnityEngine;

public class TurretHolder : MonoBehaviour
{
    [HideInInspector] public bool used;

    private void OnMouseDown()
    {
        var transfer = FindAnyObjectByType<TurretTransfer>();
        if(transfer != null)
            transfer.PlaceTurret(this);
    }
}
