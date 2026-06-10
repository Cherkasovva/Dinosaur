using System.Collections.Generic;
using UnityEngine;
using static Tiles;

public static class Rooms
{
    public class Room
    {
        public int Id { get; set; }
        public int MinX { get; set; }
        public int MinY { get; set; }
        public int MaxX { get; set; }
        public int MaxY { get; set; }
        public List<LevelTile> Tiles { get; set; }
        public Vector2Int Center { get; private set; }

        public int Width => MaxX - MinX + 1;
        public int Height => MaxY - MinY + 1;
        public int Area => Width * Height;

        public Room(int id, int minX, int minY, int maxX, int maxY)
        {
            Id = id;
            MinX = minX;
            MinY = minY;
            MaxX = maxX;
            MaxY = maxY;
            Tiles = new List<LevelTile>();
            CalculateCenter();
        }

        private void CalculateCenter()
        {
            Center = new Vector2Int((MinX + MaxX) / 2, (MinY + MaxY) / 2);
        }

        public bool Contains(int x, int y) =>
            x >= MinX && x <= MaxX && y >= MinY && y <= MaxY;
    }
}
