
public class HitState : State
{
    public override void OnEnter(Entity entity)
    {
    }

    public override void OnUpdate(Entity entity)
    {
        CombatModule combatModule = entity.combatModule;
        StateMachine stateMachine = entity.stateMachine;
        if (combatModule.curHP <= 0f)
        {
            stateMachine.ChangeState(StateType.Die);
            return;
        }
        if (stateMachine.stateTime >= combatModule.hitstunDuration)
            stateMachine.ChangeState(StateType.Idle);
    }

    public override void OnExit(Entity entity)
    {
        CombatModule combatModule = entity.combatModule;
        combatModule.EndHitstun();
    }
}
