using System.Collections.Generic;
using UnityEngine;

public class Boosthelper : MonoBehaviour
{
    private readonly Dictionary<int, BoostValue> boosts = new();

    public BoostValue GetOrCreate(int weaponId)
    {
        if (!boosts.TryGetValue(weaponId, out BoostValue value))
        {
            value = new BoostValue
            {
                weaponId = weaponId.ToString(),
                level = 0,
                bonusDamage = 0f,
                bonusRange = 0f
            };

            boosts.Add(weaponId, value);
        }

        return value;
    }
}