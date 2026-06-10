using UnityEngine;

public static class Tiles
{
    public enum TileType
    {
        Floor,
        Wall,
        Water,
        Trap
    }

    public class LevelTile
    {
        public TileType Type { get; set; }
        public int RegionId { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public bool IsWalkable => Type == TileType.Floor;

        public LevelTile(int x, int y)
        {
            X = x;
            Y = y;
            Type = TileType.Wall;
            RegionId = -1;
        }
    }
}
