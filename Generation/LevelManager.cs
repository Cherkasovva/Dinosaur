using UnityEngine;
using UnityEngine.Tilemaps;

public class LevelManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private LevelGenerator levelGenerator;
    [SerializeField] private LevelVisualization levelVisualization;
    [SerializeField] private GameObject existingPlayer; // существующий игрок

    [Header("Generation Settings")]
    [SerializeField] private bool generateOnStart = true;
    [SerializeField] private bool clearExistingObjects = true;

    private void Start()
    {
        // Получаем компоненты
        levelGenerator = GetComponent<LevelGenerator>();
        levelVisualization = GetComponent<LevelVisualization>();

        // Отладочный вывод
        Debug.Log($"LevelGenerator найден: {levelGenerator != null}");
        Debug.Log($"LevelVisualization найден: {levelVisualization != null}");

        if (levelGenerator == null || levelVisualization == null)
        {
            Debug.LogError("Добавьте компоненты LevelGenerator и LevelVisualization на этот объект!");
            return;
        }

        if (generateOnStart)
        {
            GenerateNewLevel();
        }
    }

    public void GenerateNewLevel()
    {
        // Очищаем старые объекты (кроме игрока)
        if (clearExistingObjects)
        {
            ClearOldObjects();
        }

        // Генерируем новый уровень
        levelGenerator.GenerateLevel();

        levelVisualization.VisualizeLevel();

        // Размещаем существующего игрока в стартовой позиции
        PlacePlayerAtStart();
    }

    private void ClearOldObjects()
    {
        // Очищаем старые врагов (кроме префаба в Hierarchy)
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (var enemy in enemies)
        {
            if (enemy != null && !enemy.CompareTag("Player") && enemy.name != "Enemy (prefab)")
            {
                DestroyImmediate(enemy);
            }
        }

        // Очищаем старые сундуки
        GameObject[] chests = GameObject.FindGameObjectsWithTag("Chest");
        foreach (var chest in chests)
        {
            if (chest != null && chest.name != "Chest (prefab)")
            {
                DestroyImmediate(chest);
            }
        }
    }

    private void PlacePlayerAtStart()
    {
        if (existingPlayer != null && levelGenerator.GameObjects != null)
        {
            // Находим позицию игрока из генерации
            var playerObj = levelGenerator.GameObjects.Find(o => o.Type == ObjectPlacers.LevelObjectType.Player);
            if (playerObj != null)
            {
                existingPlayer.transform.position = new Vector3(playerObj.Position.x, playerObj.Position.y, 0);
                Debug.Log($"Игрок размещён на позиции: {playerObj.Position}");
            }
        }
    }
}