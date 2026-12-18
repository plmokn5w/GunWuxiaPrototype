
using UnityEngine;

public class RenderModule : MonoBehaviour
{
    public Transform spriteTransform;
    public Transform shadowTransform;
    public SpriteRenderer attackWarningRenderer;
    public Color telegraphColor = new Color(1f, 0.5f, 0f, 0.3f);
    public Color hitboxColor = new Color(1f, 0f, 0f, 0.5f);
    public float hitboxShowTime = 0.15f;

    private bool telegraphRequested = false;
    private float hitboxEndTime = 0f;
    private Vector3 areaOffset;
    private Vector3 areaSize;

    public void ShowTelegraph(float dir, Vector3 offset, Vector3 boxSize)
    {
        if (Time.time < hitboxEndTime)
            return;
        telegraphRequested = true;
        SetArea(dir, offset, boxSize);
    }

    public void ShowHitbox(float dir, Vector3 offset, Vector3 boxSize)
    {
        hitboxEndTime = Time.time + hitboxShowTime;
        SetArea(dir, offset, boxSize);
    }

    private void SetArea(float dir, Vector3 offset, Vector3 boxSize)
    {
        areaOffset = new Vector3(offset.x * dir, offset.y, offset.z);
        areaSize = boxSize;
    }

    private void LateUpdate()
    {
        float zyRatio = WorldConfig.Instance.ZtoY;
        spriteTransform.localPosition = Vector3.up * transform.position.z * zyRatio;
        shadowTransform.localPosition = Vector3.down * (1 + transform.position.y - transform.position.z * zyRatio);

        bool hitboxOn = Time.time < hitboxEndTime;
        attackWarningRenderer.enabled = hitboxOn || telegraphRequested;
        attackWarningRenderer.color = hitboxOn ? hitboxColor : telegraphColor;
        attackWarningRenderer.transform.position = shadowTransform.position + new Vector3(areaOffset.x, areaOffset.z * zyRatio, 0f);
        attackWarningRenderer.transform.localScale = new Vector3(areaSize.x, areaSize.z * zyRatio, 1f);
        telegraphRequested = false;
    }
}
