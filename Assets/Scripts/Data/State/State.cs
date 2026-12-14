
public abstract class State
{
    public abstract void OnEnter(Entity entity);
    public abstract void OnUpdate(Entity entity);
    public abstract void OnExit(Entity entity);
}
