
public class GuardState : State
{
    public override void OnEnter(Entity entity)
    {
        CombatModule combatModule = entity.combatModule;
        combatModule.Guard();
    }

    public override void OnUpdate(Entity entity)
    {
        CombatModule combatModule = entity.combatModule;
        ControlModule controlModule = entity.controlModule;
        StateMachine stateMachine = entity.stateMachine;
        if (combatModule.curHP <= 0f)
        {
            stateMachine.ChangeState(StateType.Die);
            return;
        }
        switch (controlModule.controlType)
        {
            case ControlType.Attack:
                stateMachine.ChangeState(StateType.Attack);
                return;
            case ControlType.Guard:
                break;
            case ControlType.Command1:
                stateMachine.ChangeState(StateType.Command1);
                return;
            case ControlType.Command2:
                stateMachine.ChangeState(StateType.Command2);
                return;
            default:
                stateMachine.ChangeState(StateType.Idle);
                return;
        }
    }

    public override void OnExit(Entity entity)
    {
        CombatModule combatModule = entity.combatModule;
        combatModule.Deguard();
    }
}
