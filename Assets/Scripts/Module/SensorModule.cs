
using UnityEngine;

public class SensorModule : MonoBehaviour
{
    public Entity target;
    public Vector3 targetPosition;
    public Vector3 toTarget;
    public float targetDistance;
    public StateType targetStateType;
    public WeaponType targetWeaponType;

    public void OnUpdate()
    {
        targetPosition = target.transform.position;
        toTarget = targetPosition - transform.position;
        targetDistance = toTarget.magnitude;
        targetStateType = target.stateMachine.curStateType;
        targetWeaponType = target.weaponModule.weapon.weaponType;
    }
}
