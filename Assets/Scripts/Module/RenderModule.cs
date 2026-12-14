
using UnityEngine;

public class RenderModule : MonoBehaviour
{
    public Transform spriteTransform;
    public Transform shadowTransform;

    private void LateUpdate()
    {
        float zyRatio = WorldConfig.Instance.ZtoY;
        spriteTransform.localPosition = Vector3.up * transform.position.z * zyRatio;
        shadowTransform.localPosition = Vector3.down * (1 + transform.position.y - transform.position.z * zyRatio);
    }
}
