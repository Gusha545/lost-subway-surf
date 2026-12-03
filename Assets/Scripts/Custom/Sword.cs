using UnityEngine;
using System.Collections;

public class Sword : MonoBehaviour
{
    public float colorChangeSpeed = 1f; // 颜色变化速度
    private Material material; // 物体的Material引用
    private float timer = 0f; // 计时器

    void Start()
    {
        // 获取此游戏对象上挂载的第一个Renderer组件，并从中获取Material
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            material = renderer.material;
        }
        else
        {
            Debug.LogError("No Renderer found on this game object!");
        }
    }

    void Update()
    {
        timer += Time.deltaTime * colorChangeSpeed;

        // 根据计时器计算当前的颜色值
        Color currentColor = Color.Lerp(Color.blue, Color.red, Mathf.PingPong(timer, 1));

        // 将颜色应用到材质上
        if (material != null)
        {
            material.color = currentColor;
        }
    }
}