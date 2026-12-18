
using UnityEngine;

public class Selector : Node
{
    private Node[] children;

    public Selector(params Node[] children)
    {
        this.children = children;
    }

    public override NodeStatus Tick()
    {
        foreach (Node child in children)
        {
            NodeStatus status = child.Tick();
            if (status != NodeStatus.Failure)
                return status;
        }
        return NodeStatus.Failure;
    }
}
