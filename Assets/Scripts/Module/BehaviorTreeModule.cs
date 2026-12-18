
using UnityEngine;

public class BehaviorTreeModule : ControlModule
{
    public SensorModule sensorModule;
    public StateMachine stateMachine;
    public PersonalityData personality;

    private PersonalityData.Tactic tactic;
    private ControlType pendingReaction = ControlType.None;
    private float nextAttackTime = 0f;
    private Node root;

    private void Awake()
    {
        root = new Selector(
            new ConditionNode(() => sensorModule.targetStateType == StateType.Die),
            new Sequence(
                new ConditionNode(() => pendingReaction != ControlType.None),
                new ConditionNode(CanAct),
                new ActionNode(React)),
            new Sequence(
                new ConditionNode(CanAttack),
                new ConditionNode(() => sensorModule.targetDistance <= tactic.closeRange),
                new ActionNode(() => RequestPattern(ControlType.Pattern1))),
            new Sequence(
                new ConditionNode(CanAttack),
                new ConditionNode(() => sensorModule.targetDistance <= tactic.farRange),
                new ActionNode(() => RequestPattern(ControlType.Pattern2))),
            new ConditionNode(() => sensorModule.targetDistance <= tactic.stopRange),
            new ActionNode(MoveToTarget));
    }

    public override void OnUpdate()
    {
        sensorModule.OnUpdate();
        moveDirection = Vector2.zero;
        controlType = ControlType.None;

        PersonalityData.Tactic nextTactic = personality.GetTactic(sensorModule.targetWeaponType);
        if (nextTactic != tactic)
        {
            tactic = nextTactic;
            pendingReaction = tactic.reaction;
        }
        root.Tick();
    }

    private bool CanAct()
    {
        return stateMachine.curStateType == StateType.Idle || stateMachine.curStateType == StateType.Walk;
    }

    private bool CanAttack()
    {
        return CanAct() && Time.time >= nextAttackTime;
    }

    private NodeStatus React()
    {
        ControlType reaction = pendingReaction;
        pendingReaction = ControlType.None;
        return RequestPattern(reaction);
    }

    private NodeStatus RequestPattern(ControlType pattern)
    {
        controlType = pattern;
        nextAttackTime = Time.time + tactic.attackCooldown;
        return NodeStatus.Success;
    }

    private NodeStatus MoveToTarget()
    {
        Vector2 dir = new Vector2(sensorModule.toTarget.x, sensorModule.toTarget.z).normalized;
        Vector2 side = new Vector2(-dir.y, dir.x);
        moveDirection = dir + side * Mathf.Sin(Time.time * tactic.zigzagSpeed) * tactic.zigzagWidth;
        return NodeStatus.Running;
    }
}
