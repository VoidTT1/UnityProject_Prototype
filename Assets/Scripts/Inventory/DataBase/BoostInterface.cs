
public interface IUpgradeableWeapon
{
    void IsTaken(bool amount);
    int WeaponId { get; }
    void ApplyUpgrade(BoostValue boost);
    void UpgradeDamage();
    //void UpgradeRange(float value);
}