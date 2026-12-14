
using UnityEngine;

public abstract class ControlModule : MonoBehaviour
{
    public Vector2 moveDirection;
    public ControlType controlType;

    public abstract void OnUpdate();
}
