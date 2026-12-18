
using UnityEngine;

public class CombatModule : MonoBehaviour
{
    public float curHP = 100f;
    public float maxHP = 100f;
    public float hitstunDuration = 0f;
    public bool isGuarding = false;

    public void Heal(float heal)
    {
        curHP = Mathf.MoveTowards(curHP, maxHP, heal);
    }

    public void Guard()
    {
        isGuarding = true;
    }

    public void Deguard()
    {
        isGuarding = false;
    }

    public void Hit(float damage, float hitstun)
    {
        if (isGuarding)
            return;
        curHP = Mathf.MoveTowards(curHP, 0f, damage);
        hitstunDuration += hitstun;
    }

    public void EndHitstun()
    {
        hitstunDuration = 0f;
    }

    public void BoxAttack(float dir, Vector3 offset, Vector3 boxSize, float damage, float hitstun)
    {
        Vector3 center = transform.position + new Vector3(offset.x * dir, offset.y, offset.z);

        Collider[] colliders = Physics.OverlapBox(center, boxSize * 0.5f, Quaternion.identity, WorldConfig.Instance.entityLayer);
        foreach (Collider collider in colliders)
        {
            if (collider.TryGetComponent(out CombatModule target) && target != this)
                target.Hit(damage, hitstun);
        }
    }
}
