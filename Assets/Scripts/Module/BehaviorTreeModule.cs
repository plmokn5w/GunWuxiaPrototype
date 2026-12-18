
using UnityEngine;

public class BehaviorTreeModule : ControlModule
{
    public SensorModule sensorModule;
    public StateMachine stateMachine;
    public float attackCooldown = 2f;
    public float closeRange = 1.8f;
    public float farRange = 4f;
    public float stopRange = 1.2f;

    private float nextAttackTime = 0f;
    private Node root;

    private void Awake()
    {
        root = new Selector(
            // 타겟이 죽었으면 여기서 성공으로 끝나서 아무것도 안 함
            new ConditionNode(() => sensorModule.targetStateType == StateType.Die),
            new Sequence(
                new ConditionNode(CanAttack),
                new ConditionNode(() => sensorModule.targetDistance <= closeRange),
                new ActionNode(() => RequestPattern(ControlType.Pattern1))),
            new Sequence(
                new ConditionNode(CanAttack),
                new ConditionNode(() => sensorModule.targetDistance <= farRange),
                new ActionNode(() => RequestPattern(ControlType.Pattern2))),
            new ConditionNode(() => sensorModule.targetDistance <= stopRange),
            new ActionNode(MoveToTarget));
    }

    public override void OnUpdate()
    {
        sensorModule.OnUpdate();
        moveDirection = Vector2.zero;
        controlType = ControlType.None;
        root.Tick();
    }

    private bool CanAttack()
    {
        bool canAct = stateMachine.curStateType == StateType.Idle || stateMachine.curStateType == StateType.Walk;
        return canAct && Time.time >= nextAttackTime;
    }

    private NodeStatus RequestPattern(ControlType pattern)
    {
        controlType = pattern;
        nextAttackTime = Time.time + attackCooldown;
        return NodeStatus.Success;
    }

    private NodeStatus MoveToTarget()
    {
        moveDirection = new Vector2(sensorModule.toTarget.x, sensorModule.toTarget.z);
        return NodeStatus.Running;
    }
}
