
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public Entity player;
    public Entity enemy;
    public GameObject panel;
    public TextMeshProUGUI message;

    private bool started = false;

    private void Awake()
    {
        SensorModule sensorModule = enemy.GetComponent<SensorModule>();
        sensorModule.target = player;
    }

    private void Start()
    {
        player.enabled = false;
        enemy.enabled = false;
        Show("GUN WUXIA\nPress R to start");
    }

    private void Update()
    {
        if (panel.activeSelf)
        {
            if (Keyboard.current.rKey.wasPressedThisFrame)
            {
                if (started)
                    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                else
                    Begin();
            }
            return;
        }

        if (enemy.combatModule.curHP <= 0f)
            Show("BOSS DOWN\nPress R to restart");
        else if (player.combatModule.curHP <= 0f)
            Show("GAME OVER\nPress R to restart");
    }

    private void Begin()
    {
        started = true;
        player.enabled = true;
        enemy.enabled = true;
        panel.SetActive(false);
    }

    private void Show(string text)
    {
        message.text = text;
        panel.SetActive(true);
    }
}
