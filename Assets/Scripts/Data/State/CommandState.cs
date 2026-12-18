
using UnityEngine;

public class CommandState : State
{
    public CommandData commandData;
    private float prevTime;

    public override void OnEnter(Entity entity)
    {
        prevTime = -1f;
    }

    public override void OnUpdate(Entity entity)
    {
        CombatModule combatModule = entity.combatModule;
        PhysicsModule physicsModule = entity.physicsModule;
        StateMachine stateMachine = entity.stateMachine;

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

        float time = stateMachine.stateTime;
        physicsModule.Stop();
        foreach (ActionEvent action in commandData.actions)
            action.Execute(entity, prevTime, time);
        prevTime = time;

        if (time >= commandData.duration)
            stateMachine.ChangeState(StateType.Idle);
    }

    public override void OnExit(Entity entity)
    {
        PhysicsModule physicsModule = entity.physicsModule;
        physicsModule.Stop();
    }
}
