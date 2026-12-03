using UnityEngine;
using System.Collections;

public class LightChange : MonoBehaviour
{
    public Light trafficLight; // 在Inspector中挂载您要控制的灯光组件
    private enum LightState { Green, Red }
    private LightState currentState = LightState.Green;
    private float timer = 0f;

    void Start()
    {
        SetLightColor(Color.green);
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= 10f) // 每隔10秒（游戏时间）
        {
            SwitchLight();
            timer = 0f; // 重置计时器
        }
    }

    void SwitchLight()
    {
        switch (currentState)
        {
            case LightState.Green:
                currentState = LightState.Red;
                SetLightColor(Color.red);
                break;
            case LightState.Red:
                currentState = LightState.Green;
                SetLightColor(Color.green);
                break;
        }
    }

    void SetLightColor(Color color)
    {
        trafficLight.color = color;
    }
}