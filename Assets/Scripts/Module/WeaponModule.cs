
using UnityEngine;

public class WeaponModule : MonoBehaviour
{
    public StateMachine stateMachine;
    public WeaponData mainWeapon;
    public WeaponData gunWeapon;
    public WeaponData weapon;

    public void ChangeWeapon(WeaponData nextWeapon)
    {
        weapon = nextWeapon;
        stateMachine.SetStates(weapon.stateDatas);
    }

    public void Swap()
    {
        ChangeWeapon(weapon == gunWeapon ? mainWeapon : gunWeapon);
    }

    private void Start()
    {
        ChangeWeapon(mainWeapon);
    }
}
