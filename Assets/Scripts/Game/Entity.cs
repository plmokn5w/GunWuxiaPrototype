
using UnityEngine;

public class Entity : MonoBehaviour
{
    public PhysicsModule physicsModule;
    public RenderModule renderModule;
    public CombatModule combatModule;
    public StateMachine stateMachine;
    public ControlModule controlModule;

    public float lookDirection;
    public float attackPower;
    public float moveSpeed;

    public void Look(float dir)
    {
        if (dir < 0f)
            lookDirection = -1f;
        if (dir > 0f)
            lookDirection = 1f;
    }

    public void Revive()
    {
        combatModule.Heal(combatModule.maxHP);
        // 죽인 공격의 경직이 남아 있으면 부활하자마자 Hit로 감
        combatModule.EndHitstun();
        stateMachine.ChangeState(StateType.Idle);
    }

    private void Update()
    {
        controlModule.OnUpdate();
        stateMachine.OnUpdate();
    }
}
