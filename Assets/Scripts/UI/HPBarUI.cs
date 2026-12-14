
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HPBarUI : MonoBehaviour
{
    public CombatModule combatModule;
    public float prevPercentage;
    public Image redBar;
    public Image whiteBar;
    public TextMeshProUGUI hpTMP;
    public bool changed = false;
    public float progress = 0;
    public float barSpeed = 2f;

    private void UpdateUI(float curHP, float maxHP)
    {
        float percentage = curHP / maxHP;
        hpTMP.text = (int)curHP + " / " + (int)maxHP;
        redBar.fillAmount = percentage;
        prevPercentage = percentage;
    }

    private void Awake()
    {
        float curHP = combatModule.curHP;
        float maxHP = combatModule.maxHP;
        UpdateUI(curHP, maxHP);
        whiteBar.fillAmount = prevPercentage;
    }

    private void LateUpdate()
    {
        float curHP = combatModule.curHP;
        float maxHP = combatModule.maxHP;
        float percentage = curHP / maxHP;
        if (percentage != prevPercentage)
        {
            changed = true;
            progress = Mathf.Abs(percentage - prevPercentage) * barSpeed;
            UpdateUI(curHP, maxHP);
        }
        if (changed)
        {
            whiteBar.fillAmount = Mathf.MoveTowards(whiteBar.fillAmount, redBar.fillAmount, progress * Time.deltaTime);
            if (whiteBar.fillAmount == redBar.fillAmount)
                changed = false;
        }
    }
}
