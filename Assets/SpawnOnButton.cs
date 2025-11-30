using UnityEngine;
using UnityEngine.InputSystem; // новый Input System

public class SpawnOnButton : MonoBehaviour
{
    [Header("Что спавним")]
    public GameObject prefab;          // сюда перетащишь куб/сферу

    [Header("Где спавним")]
    public Transform spawnPoint;       // точка появления (можно Spawner)

    [Header("Кнопка контроллера")]
    public InputActionReference spawnAction;  // действие из Input System

    private void OnEnable()
    {
        if (spawnAction != null)
        {
            spawnAction.action.performed += OnSpawn;
            spawnAction.action.Enable();
        }
    }

    private void OnDisable()
    {
        if (spawnAction != null)
        {
            spawnAction.action.performed -= OnSpawn;
            spawnAction.action.Disable();
        }
    }

    private void OnSpawn(InputAction.CallbackContext ctx)
    {
        if (prefab == null) return;

        // если не задана точка – спавним в позиции этого объекта
        Vector3 pos = spawnPoint != null ? spawnPoint.position : transform.position;
        Quaternion rot = spawnPoint != null ? spawnPoint.rotation : transform.rotation;

        Instantiate(prefab, pos, rot);
    }
}
