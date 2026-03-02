using UnityEngine;

public class CounterFPS : MonoBehaviour
{
    private float updateInterval = 0.2f;
    private float accum = 0;
    private int frames = 0;
    private float timeLeft;
    private float fpsAverage = 0;

    private GUIStyle style;

    void Start()
    {
        timeLeft = updateInterval;

        style = new GUIStyle();
        style.fontSize = 40;
        style.fontStyle = FontStyle.Bold;
    }

    void Update()
    {
        timeLeft -= Time.unscaledDeltaTime;
        accum += 1.0f / Time.unscaledDeltaTime;
        frames++;

        if (timeLeft <= 0.0)
        {
            fpsAverage = accum / frames;
            timeLeft = updateInterval;
            accum = 0;
            frames = 0;
        }
    }

    void OnGUI()
    {
        if (fpsAverage >= 50)
            style.normal.textColor = Color.green;
        else if (fpsAverage >= 30)
            style.normal.textColor = Color.yellow;
        else
            style.normal.textColor = Color.red;

        GUILayout.Label("FPS: " + Mathf.RoundToInt(fpsAverage), style);
    }
}
