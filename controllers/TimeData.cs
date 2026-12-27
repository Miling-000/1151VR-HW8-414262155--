using UnityEngine;

public static class TimerData
{
    public static float startTime;
    public static float elapsedTime;

    // 開始計時
    public static void StartTimer()
    {
        startTime = Time.time;
        elapsedTime = 0;
    }

    // 結束計時
    public static void FinishTimer()
    {
        elapsedTime = Time.time - startTime;
    }
}