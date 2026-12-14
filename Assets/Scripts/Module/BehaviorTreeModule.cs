
public class BehaviorTreeModule : ControlModule
{
    public SensorModule sensorModule;

    public override void OnUpdate()
    {
        sensorModule.OnUpdate();
    }
}
