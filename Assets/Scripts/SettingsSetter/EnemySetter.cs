using System;
using System.Globalization;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

namespace SettingsSetter
{
    public class EnemySetter : Setter
    {
        [SerializeField] private EnemyConfig config;
        
        [Space(5)]
        [SerializeField] private TMP_InputField hp;
        [SerializeField] private TMP_InputField gold;
        [SerializeField] private TMP_InputField speed;

        private void Awake()
        {
            hp.text = config.hp.ToString();
            gold.text = config.gold.ToString();
            speed.text = config.speed.ToString(CultureInfo.InvariantCulture);
            
            hp.onValueChanged.AddListener((s) => {if(ValidateInt(s, out var value)) config.hp = value; });
            gold.onValueChanged.AddListener((s) => {if(ValidateInt(s, out var value)) config.gold = value; });
            speed.onValueChanged.AddListener((s) => {if(ValidateFloat(s, out var value)) config.speed = value; });
        }
    }
}
