using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TurretTransfer : MonoBehaviour
{
    [HideInInspector] public TurretConfig turretConfig;

    private GameManager _gm;
    public void Init(TurretConfig config, GameManager manager)
    {
        turretConfig = config;
        _gm = manager;
    }

    private void Update()
    {
        FollowMouse();
    }

    void FollowMouse()
    {
        Vector3 mousePosition = Input.mousePosition;
        mousePosition.z = 10;
        Vector3 worldPosition = Camera.main.ScreenToWorldPoint(mousePosition);
        transform.position = worldPosition;
    }

    public void PlaceTurret(TurretHolder holder)
    {
        if(holder.used)
                return;
            
        Vector3 pos = holder.transform.position;
        pos.z = 0;
        var turret = Instantiate(turretConfig.turretPrefab, pos, Quaternion.identity);
        turret.transform.localScale = holder.transform.lossyScale;
        
        _gm.isDraggingTurret = false;
        holder.used = true;
        
        Destroy(gameObject);
    }
}
