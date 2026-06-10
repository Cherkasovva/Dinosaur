using UnityEngine;
using UnityEngine.Tilemaps;
using static Tiles;
using static ObjectPlacers;

public class LevelVisualization : MonoBehaviour
{
    [Header("Tilemaps")]
    [SerializeField] private Tilemap groundTilemap; // grass
    [SerializeField] private Tilemap wallTilemap;   // hill
    [SerializeField] private Tilemap waterTilemap;  // water

    [Header("Tiles")]
    [SerializeField] private TileBase floorTile;
    [SerializeField] private TileBase wallTile;
    [SerializeField] private TileBase waterTile;

    [Header("Objects")]
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private GameObject tricerPrefab;
    [SerializeField] private GameObject ankyloPrefab;
    [SerializeField] private GameObject chestPrefab;
    [SerializeField] private GameObject bushPrefab;
    [SerializeField] private GameObject rockPrefab;
    [SerializeField] private GameObject treePrefab;
    [SerializeField] private GameObject magic_treePrefab;
    [SerializeField] private GameObject trapPrefab;

    private LevelGenerator generator;

    private void Awake()
    {
        generator = GetComponent<LevelGenerator>();

        Debug.Log($"Generator найден: {generator != null}");
        Debug.Log($"GroundTilemap: {groundTilemap != null}");
        Debug.Log($"WallTilemap: {wallTilemap != null}");
        Debug.Log($"WaterTilemap: {waterTilemap != null}");
    }

    public void VisualizeLevel()
    {
        Debug.Log("=== VisualizeLevel (multi-layer) ===");

        if (generator == null)
        {
            Debug.LogError("LevelGenerator не найден!");
            return;
        }

        if (generator.Tiles == null)
        {
            Debug.LogError("Tiles = null! Сначала GenerateLevel()");
            return;
        }

        // Очистка всех слоёв
        groundTilemap.ClearAllTiles();
        wallTilemap.ClearAllTiles();
        waterTilemap.ClearAllTiles();

        var tiles = generator.Tiles;

        for (int x = 0; x < tiles.GetLength(0); x++)
        {
            for (int y = 0; y < tiles.GetLength(1); y++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);

                switch (tiles[x, y].Type)
                {
                    case TileType.Floor:
                        groundTilemap.SetTile(pos, floorTile);
                        break;

                    case TileType.Wall:
                        wallTilemap.SetTile(pos, wallTile);
                        break;

                    case TileType.Water:
                        waterTilemap.SetTile(pos, waterTile);
                        break;
                }
            }
        }

        Debug.Log("Тайлы нарисованы");

        // Размещение объектов
        if (generator.GameObjects != null)
        {
            foreach (var obj in generator.GameObjects)
            {
                if (obj.Type == LevelObjectType.Player) continue;

                GameObject prefab = GetPrefabForObjectType(obj.Type);
                if (prefab != null)
                {
                    Instantiate(prefab, new Vector3(obj.Position.x, obj.Position.y, 0), Quaternion.identity);
                }
            }

            Debug.Log($"Размещено объектов: {generator.GameObjects.Count}");
        }
    }

    private GameObject GetPrefabForObjectType(LevelObjectType type)
    {
        switch (type)
        {
            case LevelObjectType.Tricer: return tricerPrefab;
            case LevelObjectType.Ankylo: return ankyloPrefab;
            case LevelObjectType.Chest: return chestPrefab;
            case LevelObjectType.Bush: return bushPrefab;
            case LevelObjectType.Rock: return rockPrefab;
            case LevelObjectType.Tree: return treePrefab;
            case LevelObjectType.MagicTree: return magic_treePrefab;
            case LevelObjectType.Trap: return trapPrefab;
            default: return null;
        }
    }
}