
using UnityEngine;

[CreateAssetMenu(fileName = "PatternData", menuName = "Scriptable Objects/PatternData")]
public class PatternData : StateData
{
    public override State CreateState()
    {
        PatternState state = new PatternState();
        state.patternData = this;
        return state;
    }
}
