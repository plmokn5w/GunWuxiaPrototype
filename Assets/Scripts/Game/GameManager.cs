
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public Entity player;
    public Entity enemy;

    private void Awake()
    {
        SensorModule sensorModule = enemy.GetComponent<SensorModule>();
        sensorModule.target = player;
    }
}
