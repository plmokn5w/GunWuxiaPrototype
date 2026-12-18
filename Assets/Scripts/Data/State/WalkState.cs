
using UnityEngine;

public class WalkState : State
{
    public override void OnEnter(Entity entity)
    {
    }

    public override void OnUpdate(Entity entity)
    {
        CombatModule combatModule = entity.combatModule;
        ControlModule controlModule = entity.controlModule;
        StateMachine stateMachine = entity.stateMachine;
        PhysicsModule physicsModule = entity.physicsModule;
        if (combatModule.curHP <= 0f)
        {
            stateMachine.ChangeState(StateType.Die);
            return;
        }
        if (combatModule.hitstunDuration > 0f)
        {
            stateMachine.ChangeState(StateType.Hit);
            return;
        }
        switch (controlModule.controlType)
        {
            case ControlType.Attack:
                stateMachine.ChangeState(StateType.Attack);
                return;
            case ControlType.Guard:
                stateMachine.ChangeState(StateType.Guard);
                return;
            case ControlType.Command1:
                stateMachine.ChangeState(StateType.Command1);
                return;
            case ControlType.Command2:
                stateMachine.ChangeState(StateType.Command2);
                return;
            case ControlType.Pattern1:
                stateMachine.ChangeState(StateType.Pattern1);
                return;
            case ControlType.Pattern2:
                stateMachine.ChangeState(StateType.Pattern2);
                return;
            case ControlType.Pattern3:
                stateMachine.ChangeState(StateType.Pattern3);
                return;
            case ControlType.Swap:
                entity.weaponModule.Swap();
                return;
        }
        if (controlModule.moveDirection.sqrMagnitude <= 0.01f)
            stateMachine.ChangeState(StateType.Idle);
        else
        {
            entity.Look(controlModule.moveDirection.x);
            physicsModule.Move(controlModule.moveDirection, entity.moveSpeed);
        }
    }

    public override void OnExit(Entity entity)
    {
        PhysicsModule physicsModule = entity.physicsModule;
        physicsModule.Stop();
    }
}
