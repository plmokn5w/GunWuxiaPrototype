
public class Sequence : Node
{
    private Node[] children;

    public Sequence(params  Node[] children)
    {
        this.children = children;
    }

    public override NodeStatus Tick()
    {
        foreach (Node child in children)
        {
            NodeStatus status = child.Tick();
            if (status != NodeStatus.Success)
                return status;
        }
        return NodeStatus.Success;
    }
}
