using System.Globalization;
using UnityEngine;

namespace SettingsSetter
{
    public class Setter : MonoBehaviour
    {
        protected bool ValidateInt(string s, out int value)
        {
            if (int.TryParse(s, out var res)) {
                value = res;
                return true;
            }

            value = 0;
            return false;
        }

        protected bool ValidateFloat(string s, out float value)
        {
            if (float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var res)) {
                value = res;
                return true;
            }

            value = 0;
            return false;
        }
    }
}