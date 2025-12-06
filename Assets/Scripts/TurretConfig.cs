using UnityEngine;

[CreateAssetMenu(fileName = "TurretConfig", menuName = "Scriptable Objects/TurretConfig")]
public class TurretConfig : ScriptableObject
{
    [Header("UI")]
    public GameObject turretPrefab;
    
    [Header("Gameplay")]
    public int price;
    public int damage;
    public float shootingFrequency;
    public float bulletSpeed;
    public float detectRadius = 4;
}
