
using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "PatternData", menuName = "Scriptable Objects/PatternData")]
public class PatternData : StateData
{
    public float duration;
    public List<ActionEvent> actions = new List<ActionEvent>();

    public override State CreateState()
    {
        PatternState state = new PatternState();
        state.patternData = this;
        return state;
    }
}
