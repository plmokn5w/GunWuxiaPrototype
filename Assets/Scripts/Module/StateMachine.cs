
using UnityEngine;
using System.Collections.Generic;

public class StateMachine : MonoBehaviour
{
    public Entity entity;
    public StateType curStateType;
    private State curState;
    public float stateTime = 0f;
    public List<StateData> stateDatas;
    private Dictionary<StateType, State> states = new Dictionary<StateType, State>();

    public void ChangeState(StateType nextStateType)
    {
        if (!states.ContainsKey(nextStateType))
            return;
        curState.OnExit(entity);
        curStateType = nextStateType;
        curState = states[curStateType];
        stateTime = 0f;
        curState.OnEnter(entity);
    }

    public void SetStates(List<StateData> weaponStateDatas)
    {
        states.Clear();
        foreach (var stateData in stateDatas)
            states[stateData.stateType] = stateData.CreateState();
        foreach (var stateData in weaponStateDatas)
            states[stateData.stateType] = stateData.CreateState();
        if (curState != null)
            ChangeState(StateType.Idle);
    }

    public void OnUpdate()
    {
        stateTime += Time.deltaTime;
        curState.OnUpdate(entity);
    }

    private void Awake()
    {
        SetStates(new List<StateData>());
    }

    private void Start()
    {
        curState = states[curStateType];
        curState.OnEnter(entity);
    }
}
