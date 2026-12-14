
using System;

[Flags]
public enum CommandType
{
    None = 0,
    Up = 1 << 0,
    Down = 1 << 1,
    Left = 1 << 2,
    Right = 1 << 3,
    Attack = 1 << 4,
    Guard = 1 << 5,
    Skill = 1 << 6
}
