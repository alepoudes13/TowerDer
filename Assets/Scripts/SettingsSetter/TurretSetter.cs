using System.Globalization;
using TMPro;
using UnityEngine;

namespace SettingsSetter
{
    public class TurretSetter : Setter
    {
        [SerializeField] private TurretConfig config;
        
        [Space(5)]
        [SerializeField] private TMP_InputField price;
        [SerializeField] private TMP_InputField damage;
        [SerializeField] private TMP_InputField shootFrequency;
        [SerializeField] private TMP_InputField bulletSpeed;
        [SerializeField] private TMP_InputField detectRadius;

        private void Awake()
        {
            price.text = config.price.ToString();
            damage.text = config.damage.ToString();
            shootFrequency.text = config.shootingFrequency.ToString(CultureInfo.InvariantCulture);
            bulletSpeed.text = config.bulletSpeed.ToString(CultureInfo.InvariantCulture);
            detectRadius.text = config.detectRadius.ToString(CultureInfo.InvariantCulture);
            
            price.onValueChanged.AddListener((s) => {if(ValidateInt(s, out var value)) config.price = value; });
            damage.onValueChanged.AddListener((s) => {if(ValidateInt(s, out var value)) config.damage = value; });
            shootFrequency.onValueChanged.AddListener((s) => {if(ValidateFloat(s, out var value)) config.shootingFrequency = value; });
            bulletSpeed.onValueChanged.AddListener((s) => {if(ValidateFloat(s, out var value)) config.bulletSpeed = value; });
            detectRadius.onValueChanged.AddListener((s) => {if(ValidateFloat(s, out var value)) config.detectRadius = value; });
        }
    }
}