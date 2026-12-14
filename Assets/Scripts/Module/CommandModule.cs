
using System.Collections.Generic;
using UnityEngine;

public class CommandModule : ControlModule
{
    public InputModule inputModule;
    public List<CommandData> commandDatas;
    private float consumedTime = 0f;

    public override void OnUpdate()
    {
        inputModule.OnUpdate();
        controlType = ControlType.None;

        bool commandSatisfied = false;
        foreach (var commandData in commandDatas)
        {
            if (commandData.IsPerformed(inputModule.inputBuffer, consumedTime))
            {
                // 인덱스리스트로 하면 지우는게 애매해서 매칭된 입력 지우는건 일단 미구현
                controlType = commandData.controlType;
                consumedTime = Time.time;
                commandSatisfied = true;
                break;
            }
        }
        moveDirection = inputModule.moveDirection;

        if (commandSatisfied)
            return;

        if (inputModule.attack)
        {
            controlType = ControlType.Attack;
            return;
        }

        if (inputModule.guard)
        {
            controlType = ControlType.Guard;
            return;
        }
    }
}
