
using UnityEngine;

public class CommandModule : ControlModule
{
    public InputModule inputModule;
    public WeaponModule weaponModule;
    private float consumedTime = 0f;

    public override void OnUpdate()
    {
        inputModule.OnUpdate();
        controlType = ControlType.None;

        bool commandSatisfied = false;
        foreach (var stateData in weaponModule.weapon.stateDatas)
        {
            if (stateData is CommandData commandData && commandData.IsPerformed(inputModule.inputBuffer, consumedTime))
            {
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

        if (inputModule.swap)
            controlType = ControlType.Swap;
    }
}
