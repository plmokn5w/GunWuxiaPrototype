
using UnityEngine;
using System;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "PersonalityData", menuName = "Scriptable Objects/PersonalityData")]
public class PersonalityData : ScriptableObject
{
    [Serializable]
    public class Tactic
    {
        public WeaponType targetWeapon;
        public ControlType reaction;
        public float attackCooldown;
        public float closeRange;
        public float farRange;
        public float stopRange;
        public float zigzagWidth;
        public float zigzagSpeed;
    }

    public List<Tactic> tactics = new List<Tactic>();

    public Tactic GetTactic(WeaponType targetWeapon)
    {
        foreach (Tactic tactic in tactics)
            if (tactic.targetWeapon == targetWeapon)
                return tactic;
        return tactics[0];
    }
}
