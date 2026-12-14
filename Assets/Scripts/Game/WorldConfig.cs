
using UnityEngine;

public class WorldConfig : MonoBehaviour
{
    public static WorldConfig Instance;
    public LayerMask entityLayer;
    public float gravity;
    public float ZtoY;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }
}
