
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

    public void OnUpdate()
    {
        stateTime += Time.deltaTime;
        curState.OnUpdate(entity);
    }

    private void Awake()
    {
        foreach (var stateData in stateDatas)
            states.Add(stateData.stateType, stateData.CreateState());
    }

    private void Start()
    {
        curState = states[curStateType];
        curState.OnEnter(entity);
    }
}
