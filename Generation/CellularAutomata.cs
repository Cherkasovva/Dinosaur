using UnityEngine;
using static Tiles;

public class CellularAutomata  
{
    private LevelTile[,] tiles;
    private int width;
    private int height;
    private int smoothingIterations;
    private int wallThreshold;

    public CellularAutomata(LevelTile[,] tiles, int smoothingIterations = 3, int wallThreshold = 5)
    {
        this.tiles = tiles;
        this.width = tiles.GetLength(0);
        this.height = tiles.GetLength(1);
        this.smoothingIterations = smoothingIterations;
        this.wallThreshold = wallThreshold;
    }

    public void Smooth()
    {
        for (int iteration = 0; iteration < smoothingIterations; iteration++)
        {
            LevelTile[,] newTiles = new LevelTile[width, height];

            // Копируем существующие тайлы
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    newTiles[x, y] = new LevelTile(x, y);
                    newTiles[x, y].Type = tiles[x, y].Type;
                }
            }

            for (int x = 1; x < width - 1; x++)
            {
                for (int y = 1; y < height - 1; y++)
                {
                    int wallCount = CountAdjacentWalls(x, y);

                    if (wallCount >= wallThreshold)
                        newTiles[x, y].Type = TileType.Wall;
                    else if (wallCount <= 2)
                        newTiles[x, y].Type = TileType.Floor;
                }
            }

            tiles = newTiles;
        }
    }

    private int CountAdjacentWalls(int x, int y)
    {
        int count = 0;
        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                if (dx == 0 && dy == 0) continue;
                if (x + dx >= 0 && x + dx < width && y + dy >= 0 && y + dy < height)
                {
                    if (tiles[x + dx, y + dy].Type == TileType.Wall)
                        count++;
                }
            }
        }
        return count;
    }

    public LevelTile[,] GetTiles()
    {
        return tiles;
    }
}