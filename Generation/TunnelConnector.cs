using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using static Tiles;
using static Rooms;

public class TunnelConnector
{
    private LevelTile[,] tiles;
    private int width;
    private int height;
    private List<Room> regions;
    private System.Random random;
    private int tunnelWidth = 3; // Ширина туннеля 

    public TunnelConnector(LevelTile[,] tiles, List<Room> regions)
    {
        this.tiles = tiles;
        this.width = tiles.GetLength(0);
        this.height = tiles.GetLength(1);
        this.regions = regions;
        this.random = new System.Random();
    }

    public void ConnectRegions()
    {
        if (regions.Count <= 1) return;

        // Сортируем регионы по размеру (начиная с самого большого)
        List<Room> sortedRegions = regions.OrderByDescending(r => r.Area).ToList();

        // Соединяем каждый регион с ближайшим
        for (int i = 1; i < sortedRegions.Count; i++)
        {
            Room current = sortedRegions[i];
            Room nearest = FindNearestRegion(current, sortedRegions, i);

            if (nearest != null)
            {
                CreateTunnelBetween(current, nearest);
            }
        }
    }

    private Room FindNearestRegion(Room region, List<Room> regions, int currentIndex)
    {
        Room nearest = null;
        int minDistance = int.MaxValue;

        for (int i = 0; i < currentIndex; i++)
        {
            int distance = (int)Vector2Int.Distance(region.Center, regions[i].Center);
            if (distance < minDistance)
            {
                minDistance = distance;
                nearest = regions[i];
            }
        }

        return nearest;
    }

    private void CreateTunnelBetween(Room from, Room to)
    {
        Vector2Int start = from.Center;
        Vector2Int end = to.Center;

        // L-shaped tunnel (случайный выбор горизонтального или вертикального сначала)
        if (random.Next(2) == 0)
        {
            CreateHorizontalTunnel(start.x, end.x, start.y);
            CreateVerticalTunnel(start.y, end.y, end.x);
        }
        else
        {
            CreateVerticalTunnel(start.y, end.y, start.x);
            CreateHorizontalTunnel(start.x, end.x, end.y);
        }
    }

    private void CreateHorizontalTunnel(int x1, int x2, int y)
    {
        int minX = Mathf.Min(x1, x2);
        int maxX = Mathf.Max(x1, x2);

        int halfWidth = tunnelWidth / 2;

        // Проходим по всем Y координатам, которые входят в ширину туннеля
        for (int yOffset = -halfWidth; yOffset <= halfWidth; yOffset++)
        {
            int currentY = y + yOffset;

            // Проверяем, что хотя бы одна координата в диапазоне валидна
            if (!IsValid(minX, currentY)) continue;

            // Рисуем горизонтальную линию для текущей строки
            for (int x = minX; x <= maxX; x++)
            {
                if (IsValid(x, currentY))
                {
                    tiles[x, currentY].Type = TileType.Floor;
                }
            }
        }
    }

    private void CreateVerticalTunnel(int y1, int y2, int x)
    {
        int minY = Mathf.Min(y1, y2);
        int maxY = Mathf.Max(y1, y2);

        int halfWidth = tunnelWidth / 2;

        // Проходим по всем X координатам, которые входят в ширину туннеля
        for (int xOffset = -halfWidth; xOffset <= halfWidth; xOffset++)
        {
            int currentX = x + xOffset;

            // Проверяем, что хотя бы одна координата в диапазоне валидна
            if (!IsValid(currentX, minY)) continue;

            // Рисуем вертикальную линию для текущего столбца
            for (int y = minY; y <= maxY; y++)
            {
                if (IsValid(currentX, y))
                {
                    tiles[currentX, y].Type = TileType.Floor;
                }
            }
        }
    }

    private bool IsValid(int x, int y) =>
        x >= 0 && x < width && y >= 0 && y < height;
}