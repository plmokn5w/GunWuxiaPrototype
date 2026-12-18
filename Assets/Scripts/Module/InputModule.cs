
using UnityEngine;
using System.Collections.Generic;
using System;

public class InputModule : MonoBehaviour
{
    public Vector2 moveDirection = Vector2.zero;
    public bool attack = false;
    public bool guard = false;
    public bool skill = false;
    public bool swap = false;
    public float bufferTime = 0.5f;

    [Serializable]
    public struct InputFrame
    {
        public CommandType command;
        public float time;
    }

    public List<InputFrame> inputBuffer = new List<InputFrame>();

    private InputSystem input;

    public void OnUpdate()
    {
        moveDirection = input.Player.Move.ReadValue<Vector2>();
        attack = input.Player.Attack.WasPressedThisFrame();
        guard = input.Player.Guard.IsPressed();
        skill = input.Player.Skill.WasPressedThisFrame();
        swap = input.Player.Swap.WasPressedThisFrame();

        CommandType command = CommandType.None;
        if (moveDirection.x < 0f)
            command |= CommandType.Left;
        else if (moveDirection.x > 0f)
            command |= CommandType.Right;

        if (moveDirection.y < 0f)
            command |= CommandType.Down;
        else if (moveDirection.y > 0f)
            command |= CommandType.Up;

        if (attack)
            command |= CommandType.Attack;
        if (guard)
            command |= CommandType.Guard;
        if (skill)
            command |= CommandType.Skill;

        if (inputBuffer.Count == 0 || command != inputBuffer[inputBuffer.Count - 1].command)
        {
            InputFrame inputFrame;
            inputFrame.command = command;
            inputFrame.time = Time.time;
            inputBuffer.Add(inputFrame);
            if (inputFrame.time - inputBuffer[0].time > bufferTime)
                inputBuffer.RemoveAt(0);
        }
    }

    private void Awake()
    {
        input = new InputSystem();
        input.Enable();
    }

    private void OnEnable()
    {
        input.Enable();
    }

    private void OnDisable()
    {
        input.Disable();
    }

    private void OnDestroy()
    {
        input.Dispose();
    }
}
