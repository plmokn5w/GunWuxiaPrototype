
using System;
using UnityEngine;

[Serializable]
public struct ActionEvent
{
    public ActionType type;
    public float startTime;
    public float endTime;
    public float moveSpeed;
    public Vector3 offset;
    public Vector3 boxSize;
    public float damage;
    public float hitstun;

    public void Execute(Entity entity, float prevTime, float time)
    {
        switch (type)
        {
            case ActionType.Move:
                if (startTime <= time && time < endTime)
                    entity.physicsModule.Move(new Vector2(entity.lookDirection, 0f), moveSpeed);
                break;
            case ActionType.Attack:
                if (prevTime < startTime && startTime <= time)
                {
                    entity.combatModule.BoxAttack(entity.lookDirection, offset, boxSize, damage, hitstun);
                    entity.renderModule.ShowHitbox(entity.lookDirection, offset, boxSize);
                }
                break;
            case ActionType.Telegraph:
                if (startTime <= time && time < endTime)
                    entity.renderModule.ShowTelegraph(entity.lookDirection, offset, boxSize);
                break;
        }
    }
}
