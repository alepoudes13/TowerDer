using System;
using TMPro;
using UnityEngine;

public class UITurret : MonoBehaviour
{
    public TurretConfig turretConfig;
    public TextMeshProUGUI priceText;
    public TurretTransfer draggerPrefab;
    
    private GameManager _gameManager;

    private void Awake()
    {
        _gameManager = FindAnyObjectByType<GameManager>();
        _gameManager.OnMoneyUpdate += UpdatePriceStatus;
        UpdatePriceStatus();
    }

    private void OnDestroy() => _gameManager.OnMoneyUpdate -= UpdatePriceStatus;

    void UpdatePriceStatus()
    {
        priceText.text = turretConfig.price.ToString();
        priceText.color = turretConfig.price > _gameManager.Balance ? Color.red : Color.white;
    }

    public void OnBuy()
    {
        if (turretConfig.price <= _gameManager.Balance && !_gameManager.isDraggingTurret) {
            _gameManager.ChangeBalance(-turretConfig.price);
            _gameManager.isDraggingTurret = true;
            Instantiate(draggerPrefab, transform.position, Quaternion.identity).Init(turretConfig, _gameManager);
        }
    }
}
