using NavMeshPlus.Components;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static NavMeshSurfaceManagement;
using static ObjectPlacers;
using static Rooms;
using static Tiles;

public class LevelGenerator : MonoBehaviour
{
    [SerializeField] private int width = 64; 
    [SerializeField] private int height = 64;

    // BSP параметры
    [SerializeField] private int minRoomSize = 10;
    [SerializeField] private float bspSplitRatio = 0.45f;

    // Cellular Automata параметры
    [SerializeField] private int smoothingIterations = 3;
    [SerializeField] private int wallThreshold = 4;

    // Объекты на уровне
    [SerializeField] private int tricerCount = 15;
    [SerializeField] private int ankyloCount = 7;
    [SerializeField] private int chestCount = 8;
    [SerializeField] private float enemyDifficultyProgression = 1.5f;
    [SerializeField] private int bushCount = 20;
    [SerializeField] private int rockCount = 10;
    [SerializeField] private int treeCount = 15;
    [SerializeField] private int magic_treeCount = 2;
    [SerializeField] private int trapCount = 8;

    private LevelTile[,] tiles;
    private List<Room> regions;
    private List<ObjectPlacers.PlacedObject> gameObjects;

    public LevelTile[,] Tiles => tiles;
    public List<Room> Regions => regions;
    public List<ObjectPlacers.PlacedObject> GameObjects => gameObjects;

    public void GenerateLevel()
    {
        Debug.Log("Начало генерации уровня...");

        // Этап 1: Инициализация
        InitializeTiles();
        Debug.Log("Этап 1: Тайлы инициализированы");

        // Этап 2: BSP дерево
        GenerateBSPRooms();
        Debug.Log($"Этап 2: {regions.Count} комнат создано через BSP");

        // Этап 3: Сглаживание через Cellular Automata
        ApplyCellularAutomata();
        Debug.Log("Этап 3: Cellular Automata применен");

        // Этап 4: Выделение регионов
        // Там, где создаётся карта
        RegionDetector detector = new RegionDetector(tiles);
        detector.DetectRegions();

        Debug.Log($"Найдено регионов: {detector.Regions.Count}"); // Должно вывести число > 0

        if (detector.Regions.Count > 0)
        {
            foreach (var room in detector.Regions)
            {
                Debug.Log($"Комната {room.Id}: центр={room.Center}, тайлов={room.Tiles?.Count ?? 0}, проходимых={room.Tiles?.Count(t => t.IsWalkable) ?? 0}");
            }
        }
        else
        {
            Debug.LogError("НЕ НАЙДЕНО НИ ОДНОЙ КОМНАТЫ!");
        }

        // Этап 5: Удаление малых регионов
        //RemoveSmallRegions();
        Debug.Log($"Этап 5: Осталось {regions.Count} регионов после фильтрации");

        // Этап 6: Соединение регионов туннелями
        ConnectRegions();
        Debug.Log("Этап 6: Регионы соединены туннелями");

        // Этап 7: Размещение объектов
        PlaceGameObjects();
        Debug.Log($"Этап 7: Размещено {gameObjects.Count} объектов");

        CloseMapBorders();

        LevelVisualization visualization = GetComponent<LevelVisualization>();
        if (visualization != null)
        {
            visualization.VisualizeLevel();
        }
        Debug.Log("Генерация уровня завершена!");
        StartCoroutine(RebakeNextFrame());
    }

    public IEnumerator RebakeNextFrame()
    {
        yield return null; // ЖДЁМ 1 КАДР

        NavMeshSurfaceManagement.instance.RebakeNavMeshSurface();
    }

    private void InitializeTiles()
    {
        tiles = new LevelTile[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                tiles[x, y] = new LevelTile(x, y);
                tiles[x, y].Type = TileType.Wall;
            }
        }
    }

    private void GenerateBSPRooms()
    {
        BSPTree bsp = new BSPTree(width, height, minRoomSize, bspSplitRatio);
        bsp.Generate();

        List<Room> bspRooms = bsp.GetRooms();
        regions = new List<Room>(bspRooms);

        // Заполняем тайлы пола в комнатах
        foreach (var room in regions)
        {
            for (int x = room.MinX + 1; x < room.MaxX; x++)
            {
                for (int y = room.MinY + 1; y < room.MaxY; y++)
                {
                    tiles[x, y].Type = TileType.Floor;
                }
            }
        }
    }

    private void ApplyCellularAutomata()
    {
        CellularAutomata ca = new CellularAutomata(tiles, smoothingIterations, wallThreshold);
        ca.Smooth();
        tiles = ca.GetTiles();
    }

    private void DetectRegions()
    {
        RegionDetector detector = new RegionDetector(tiles);
        detector.DetectRegions();
        regions = detector.Regions;
    }

    private void RemoveSmallRegions()
    {
        int minRegionSize = 500; 

        // Сначала отмечаем тайлы для удаления
        bool[,] toRemove = new bool[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (tiles[x, y].IsWalkable && tiles[x, y].RegionId >= 0)
                {
                    Room region = regions.Find(r => r.Id == tiles[x, y].RegionId);
                    if (region != null && region.Area < minRegionSize)
                    {
                        toRemove[x, y] = true;
                    }
                }
            }
        }

        // Удаляем отмеченные тайлы
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (toRemove[x, y])
                {
                    tiles[x, y].Type = TileType.Wall;
                    tiles[x, y].RegionId = -1;
                }
            }
        }

        // Пересканируем регионы
        RegionDetector detector = new RegionDetector(tiles);
        detector.DetectRegions();
        regions = detector.Regions;

        Debug.Log($"После удаления маленьких регионов осталось: {regions.Count}, минимальный размер: {minRegionSize}");
    }

    private void ConnectRegions()
    {
        TunnelConnector connector = new TunnelConnector(tiles, regions);
        connector.ConnectRegions();
    }

    private void PlaceGameObjects()
    {
        ObjectPlacers.ObjectPlacer placer = new ObjectPlacers.ObjectPlacer(tiles, regions);

        ObjectPlacers.ObjectPlacer.GenerationConfig config = new ObjectPlacers.ObjectPlacer.GenerationConfig
        {
            TricerCount = tricerCount,
            AnkyloCount = ankyloCount,
            ChestCount = chestCount,
            EnemyDifficultyProgression = enemyDifficultyProgression,
            TreeCount = treeCount,
            MagicTreeCount = magic_treeCount,
            TrapCount = trapCount,
            BushCount = bushCount,
            RockCount= rockCount
        };

        placer.PlaceObjects(config);
        gameObjects = placer.PlacedObjects;  
    }

    private void CloseMapBorders()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (x == 0 || x == width - 1 || y == 0 || y == height - 1)
                {
                    tiles[x, y].Type = TileType.Wall;
                }
            }
        }
    }
}
