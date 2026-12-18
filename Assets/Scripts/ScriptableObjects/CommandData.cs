
using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "CommandData", menuName = "Scriptable Objects/CommandData")]
public class CommandData : StateData
{
    public ControlType controlType;
    public List<CommandType> commands = new List<CommandType>();
    public float time;
    public float duration;
    public List<ActionEvent> actions = new List<ActionEvent>();

    public bool IsPerformed(List<InputModule.InputFrame> inputBuffer, float consumedTime)
    {
        int commandStep = commands.Count - 1;
        int bufferIndex = inputBuffer.Count - 1;
        while (commandStep >= 0 && bufferIndex >= 0)
        {
            if (inputBuffer[bufferIndex].time <= consumedTime)
                break;

            if (Time.time - inputBuffer[bufferIndex].time > time)
                break;

            if (inputBuffer[bufferIndex].command.HasFlag(commands[commandStep]))
            {
                commandStep--;
            }

            bufferIndex--;
        }
        if (commands.Count > 0 && commandStep == -1)
        {
            return true;
        }
        else
            return false;
    }

    public override State CreateState()
    {
        CommandState state = new CommandState();
        state.commandData = this;
        return state;
    }
}
