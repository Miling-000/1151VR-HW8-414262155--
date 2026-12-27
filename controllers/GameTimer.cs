using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    public TextMeshProUGUI timerText;

    void Start()
    {
        TimerData.StartTimer();
    }

    void Update()
    {
        float time = Time.time - TimerData.startTime;

        timerText.text = "Time: " + time.ToString("F2") + " s";
    }
}