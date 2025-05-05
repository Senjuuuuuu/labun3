using UnityEngine;

public class lab3 : MonoBehaviour
{
    private void Awake()
    {
        Debug.Log("Awake: выполнен при создании объекта");
    }

    private void OnEnable()
    {
        Debug.Log("OnEnable: объект активирован");
    }

    private void Start()
    {
        Debug.Log("Start: подготовка завершена");
    }

    private void Update()
    {
        Debug.Log("Update: обновление кадра");
    }

    private void LateUpdate()
    {
        Debug.Log("LateUpdate: позднее обновление");
    }

    private void FixedUpdate()
    {
        Debug.Log("FixedUpdate: фиксированное обновление");
    }

    private void OnDisable()
    {
        Debug.Log("OnDisable: объект деактивирован");
    }

    private void OnDestroy()
    {
        Debug.Log("OnDestroy: объект уничтожен");
    }
}