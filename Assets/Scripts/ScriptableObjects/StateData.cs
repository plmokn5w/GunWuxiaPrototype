
using UnityEngine;

[CreateAssetMenu(fileName = "StateData", menuName = "Scriptable Objects/StateData")]
public class StateData : ScriptableObject
{
    public StateType stateType;

    public virtual State CreateState()
    {
        switch (stateType)
        {
            case StateType.Idle:
                return new IdleState();
            case StateType.Walk:
                return new WalkState();
            case StateType.Hit:
                return new HitState();
            case StateType.Guard:
                return new GuardState();
            case StateType.Die:
                return new DieState();
            default:
                return null;
        }
    }
}
