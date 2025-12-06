using System;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SettingsSetter
{
    public class GameSetter : Setter
    {
        [SerializeField] private GameConfig config;
        
        [Space(5)]
        [SerializeField] private TMP_InputField duration;
        [SerializeField] private TMP_InputField delay;
        [SerializeField] private TMP_InputField frequency;
        [SerializeField] private TMP_InputField startBalance;

        private void Awake()
        {
            duration.text = config.levelDuration.ToString();
            startBalance.text = config.initialBalance.ToString();
            delay.text = config.spawnDelay.ToString(CultureInfo.InvariantCulture);
            frequency.text = config.spawnFrequency.ToString(CultureInfo.InvariantCulture);
            
            duration.onValueChanged.AddListener((s) => {if(ValidateInt(s, out var value)) config.levelDuration = value; });
            startBalance.onValueChanged.AddListener((s) => {if(ValidateInt(s, out var value)) config.initialBalance = value; });
            delay.onValueChanged.AddListener((s) => {if(ValidateFloat(s, out var value)) config.spawnDelay = value; });
            frequency.onValueChanged.AddListener((s) => {if(ValidateFloat(s, out var value)) config.spawnFrequency = value; });
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
                SceneManager.LoadScene("Scenes/Gameplay");
        }
    }
}