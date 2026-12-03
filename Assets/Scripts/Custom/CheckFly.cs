using UnityEngine;

public class CheckFly : MonoBehaviour
{
    // 为了能访问父物体"Character"上的"gravity"变量，这里假设"Character"上有对应的公共属性或方法
    private Character characterComponent; // 声明对父物体"Character"上对应脚本组件的引用
    private CharacterController _characterController;
    public GameObject targetObject; // 在Inspector中指定你想要控制可见性的游戏对象
    public GameObject targetObject2; // 在Inspector中指定你想要控制可见性的游戏对象
    public GameObject targetObject3; // 在Inspector中指定你想要控制可见性的游戏对象
    public GameObject targetObject4; // 在Inspector中指定你想要控制可见性的游戏对象



    private void Start()
    {
        characterComponent = transform.parent.GetComponent<Character>();
        _characterController = transform.parent.GetComponent<CharacterController>();
    }
    private void Update()
    {
    }

    private void OnTriggerEnter(Collider other)
    {
        bool isntHidden = _characterController.gameObject.activeSelf;
        if (other.gameObject.CompareTag("CheckFly"))
        {
            SetInvisible();
            if (characterComponent != null)
            {
                if (isntHidden)
                {
                    characterComponent.gravity = 100000f;
                    characterComponent.z = -280f;
                    Invoke("WaitTrue", 5);
                }
            }
        }
    }

    // 如果需要持续影响，则使用 OnTriggerStay
    private void OnTriggerStay(Collider other)
    {
        bool isntHidden = _characterController.gameObject.activeSelf;
        if (other.gameObject.CompareTag("CheckFly") && characterComponent != null)
        {
            if (isntHidden)
            {
                characterComponent.gravity = 100000f;
                characterComponent.z = -280f;
                Invoke("WaitTrue", 5);
            }
        }
    }

    void WaitTrue()
    {
        _characterController.enabled = true;
    }

    public void SetInvisible()
    {
        if (targetObject != null)
        {
            // 禁用整个游戏对象及其所有组件，包括Renderer，使物体不可见
            targetObject.SetActive(false);
        }
        if (targetObject2 != null)
        {
            // 禁用整个游戏对象及其所有组件，包括Renderer，使物体不可见
            targetObject2.SetActive(false);
        }
        if (targetObject3 != null)
        {
            // 禁用整个游戏对象及其所有组件，包括Renderer，使物体不可见
            targetObject3.SetActive(false);
        }
        if (targetObject4 != null)
        {
            // 禁用整个游戏对象及其所有组件，包括Renderer，使物体不可见
            targetObject4.SetActive(false);
        }
    }

}