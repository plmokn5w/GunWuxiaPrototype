
using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class InputUI : MonoBehaviour
{
    public InputModule inputModule;
    public TextMeshProUGUI inputs;

    public void LateUpdate()
    {
        string text = "";
        foreach (InputModule.InputFrame inputFrame in inputModule.inputBuffer)
        {
            CommandType command = inputFrame.command;
            if (command.HasFlag(CommandType.Up))
                text += "U";
            if (command.HasFlag(CommandType.Down))
                text += "D";
            if (command.HasFlag(CommandType.Left))
                text += "L";
            if (command.HasFlag(CommandType.Right))
                text += "R";
            if (command.HasFlag(CommandType.Attack))
                text += "A";
            if (command.HasFlag(CommandType.Guard))
                text += "G";
            if (command.HasFlag(CommandType.Skill))
                text += "S";
            text += " ";
        }
        inputs.text = text;
    }
}
