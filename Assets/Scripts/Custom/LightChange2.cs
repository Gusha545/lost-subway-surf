using UnityEngine;
using System.Collections;

public class LightChange2 : MonoBehaviour
{
    public Light Light1; // 在Inspector中挂载您要控制的灯光组件
    public Light Light2; // 在Inspector中挂载您要控制的灯光组件
    public int a;

    private enum LightState { White, Black }
    private float timer = 0f;
    void Start()
    {
        SetLightColor(Color.white);
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= a) // 每隔10秒（游戏时间）
        {
            SetLight();
            timer = 0f; // 重置计时器
        }
    }

    void SetLight()
    {
        SetLightColor(Color.black);
        Invoke("SetLight2", 0.2f);
        int randomIntInRange = UnityEngine.Random.Range(8, 18); // 这里初始化随机整数
        a = randomIntInRange;
    }

    void SetLight2()
    {
        SetLightColor(Color.white);
    }

    void SetLightColor(Color color)
    {
        Light1.color = color;
        Light2.color = color;
    }
}