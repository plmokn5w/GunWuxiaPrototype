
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

    // 구간 동안 매 프레임 불러야 켜져 있음. 요청이 끊기면 그 프레임 LateUpdate에서 꺼짐
    public void ShowTelegraph(float dir, Vector3 offset, Vector3 boxSize)
    {
        // 판정 표시 중이면 그게 우선
        if (Time.time < hitboxEndTime)
            return;
        telegraphRequested = true;
        SetArea(dir, offset, boxSize);
    }

    // 한 번 부르면 hitboxShowTime 동안 켜져 있음
    public void ShowHitbox(float dir, Vector3 offset, Vector3 boxSize)
    {
        hitboxEndTime = Time.time + hitboxShowTime;
        SetArea(dir, offset, boxSize);
    }

    // shortcut: 장판이 하나라 동시에 켜진 예고는 마지막 것만 보임. 동시 다발 패턴 만들 때 장판 여러 개로
    private void SetArea(float dir, Vector3 offset, Vector3 boxSize)
    {
        // BoxAttack이 판정 중심 구하는 식과 같음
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
