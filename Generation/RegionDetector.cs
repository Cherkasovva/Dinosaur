using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using static Tiles;
using static Rooms;

public class RegionDetector
{
    private LevelTile[,] tiles;
    private int width;
    private int height;
    private List<Room> regions;

    public List<Room> Regions => regions;

    public RegionDetector(LevelTile[,] tiles)
    {
        this.tiles = tiles;
        this.width = tiles.GetLength(0);
        this.height = tiles.GetLength(1);
        this.regions = new List<Room>();
    }

    public void DetectRegions()
    {
        int regionId = 0;

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (tiles[x, y].IsWalkable && tiles[x, y].RegionId == -1)
                {
                    FloodFill(x, y, regionId);
                    regionId++;
                }
            }
        }
    }

    private void FloodFill(int startX, int startY, int regionId)
    {
        Queue<Vector2Int> queue = new Queue<Vector2Int>();
        queue.Enqueue(new Vector2Int(startX, startY));
        tiles[startX, startY].RegionId = regionId;

        List<LevelTile> regionTiles = new List<LevelTile>();

        while (queue.Count > 0)
        {
            Vector2Int pos = queue.Dequeue();
            int x = pos.x;
            int y = pos.y;
            regionTiles.Add(tiles[x, y]);

            // Проверяем соседей (4-связность)
            Vector2Int[] neighbors = new Vector2Int[]
            {
                new Vector2Int(x + 1, y),
                new Vector2Int(x - 1, y),
                new Vector2Int(x, y + 1),
                new Vector2Int(x, y - 1)
            };

            foreach (var neighbor in neighbors)
            {
                if (IsValid(neighbor.x, neighbor.y) &&
                    tiles[neighbor.x, neighbor.y].IsWalkable &&
                    tiles[neighbor.x, neighbor.y].RegionId == -1)
                {
                    tiles[neighbor.x, neighbor.y].RegionId = regionId;
                    queue.Enqueue(neighbor);
                }
            }
        }

        // Создаём Room для региона
        if (regionTiles.Count > 0)
        {
            int minX = regionTiles.Min(t => t.X);
            int maxX = regionTiles.Max(t => t.X);
            int minY = regionTiles.Min(t => t.Y);
            int maxY = regionTiles.Max(t => t.Y);

            Room region = new Room(regionId, minX, minY, maxX, maxY);
            region.Tiles = regionTiles;
            regions.Add(region);
        }
    }

    private bool IsValid(int x, int y) =>
        x >= 0 && x < width && y >= 0 && y < height;
}
