
public class DieState : State
{
    public override void OnEnter(Entity entity)
    {
        entity.gameObject.SetActive(false);
    }

    public override void OnUpdate(Entity entity)
    {
    }

    public override void OnExit(Entity entity)
    {
        entity.gameObject.SetActive(true);
    }
}
