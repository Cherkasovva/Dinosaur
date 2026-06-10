using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static UnityEditor.PlayerSettings;
using static UnityEngine.Rendering.STP;

public static class ObjectPlacers
{
    public enum LevelObjectType
    {
        Player,
        Tricer,
        Ankylo,
        Chest,
        Bush,
        Rock,
        Tree,
        MagicTree,
        Trap
    }

    public class PlacedObject
    {
        public LevelObjectType Type { get; set; }
        public Vector2Int Position { get; set; }
        public int Level { get; set; }

        public PlacedObject(LevelObjectType type, int x, int y, int level = 1)
        {
            Type = type;
            Position = new Vector2Int(x, y);
            Level = level;
        }
    }

    public class ObjectPlacer
    {
        private Tiles.LevelTile[,] tiles;
        private List<Rooms.Room> regions;
        private System.Random random;
        private List<PlacedObject> placedObjects;

        public List<PlacedObject> PlacedObjects => placedObjects;

        public class GenerationConfig
        {
            public int TricerCount { get; set; } = 10;
            public int AnkyloCount { get; set; } = 6;
            public int ChestCount { get; set; } = 8;
            public float EnemyDifficultyProgression { get; set; } = 1.5f;
            public int BushCount { get; set; } = 15;
            public int RockCount { get; set; } = 10;
            public int TreeCount { get; set; } = 10;
            public int MagicTreeCount { get; set; } = 2;
            public int TrapCount { get; set; } = 8;
        }

        public ObjectPlacer(Tiles.LevelTile[,] tiles, List<Rooms.Room> regions)
        {
            this.tiles = tiles;
            this.regions = regions;
            this.random = new System.Random();
            this.placedObjects = new List<PlacedObject>();
        }

        public void PlaceObjects(GenerationConfig config)
        {
            placedObjects.Clear();

            if (regions.Count == 0) return;

            // 1. Игрок в самой большой комнате
            Rooms.Room startRoom = regions.OrderByDescending(r => r.Area).First();
            Vector2Int playerPos = FindRandomWalkableTile(startRoom);
            placedObjects.Add(new PlacedObject(LevelObjectType.Player, playerPos.x, playerPos.y));

            // 2. Сундуки в дальних регионах
            List<Rooms.Room> chestRooms = regions
                .OrderByDescending(r => Vector2Int.Distance(r.Center, startRoom.Center))
                .Take(config.ChestCount)
                .ToList();

            foreach (var room in chestRooms)
            {
                for (int i = 0; i < 5; i++)
                {
                    Vector2Int chestPos = FindRandomWalkableTile(room);
                    if (IsValidDecorationPosition(chestPos.x, chestPos.y, 2))
                    {
                        placedObjects.Add(new PlacedObject(LevelObjectType.Chest, chestPos.x, chestPos.y));
                    }
                }
            }

            //// 3. Враги
            //List<Rooms.Room> TricerRooms = regions
            //    .Where(r => r != startRoom)
            //    .OrderByDescending(r => Vector2Int.Distance(r.Center, startRoom.Center))
            //    .ToList();

            //int enemiesPlaced = 0;
            //foreach (var room in TricerRooms)
            //{
            //    if (enemiesPlaced >= config.TricerCount) break;

            //    int distance = (int)Vector2Int.Distance(room.Center, startRoom.Center);
            //    int enemyLevel = Mathf.Max(1, (int)(1 + distance / 20f * config.EnemyDifficultyProgression));

            //    Vector2Int enemyPos = FindRandomWalkableTile(room);
            //    placedObjects.Add(new PlacedObject(LevelObjectType.Tricer, enemyPos.x, enemyPos.y, enemyLevel));
            //    enemiesPlaced++;
            //}
            
            SpawnEnemiesInRooms(regions, startRoom, LevelObjectType.Tricer, config.TricerCount, config);
            SpawnEnemiesInRooms(regions, startRoom, LevelObjectType.Ankylo, config.AnkyloCount, config);

            // 4. Декорации
            PlaceDecorations(config);
        }

        private void SpawnEnemiesInRooms(List<Rooms.Room> regions,Rooms.Room startRoom,
            LevelObjectType enemyType, int enemyCount, GenerationConfig config)
        {
            List<Rooms.Room> availableRooms = regions
                .Where(r => r != startRoom)
                .OrderByDescending(r => Vector2Int.Distance(r.Center, startRoom.Center))
                .ToList();

            int enemiesPlaced = 0;
            foreach (var room in availableRooms)
            {
                if (enemiesPlaced >= enemyCount) break;

                int distance = (int)Vector2Int.Distance(room.Center, startRoom.Center);
                int enemyLevel = Mathf.Max(1, (int)(1 + distance / 20f * config.EnemyDifficultyProgression));

                Vector2Int enemyPos = FindRandomWalkableTile(room);
                placedObjects.Add(new PlacedObject(enemyType, enemyPos.x, enemyPos.y, enemyLevel));
                enemiesPlaced++;
            }
        }

        private Vector2Int FindRandomWalkableTile(Rooms.Room room)
        {
            // Используем Tiles из комнаты (заполняется в RegionDetector)
            if (room.Tiles != null && room.Tiles.Count > 0)
            {
                var walkableTiles = room.Tiles.Where(t => t.IsWalkable).ToList();
                if (walkableTiles.Count > 0)
                {
                    var randomTile = walkableTiles[random.Next(walkableTiles.Count)];
                    return new Vector2Int(randomTile.X, randomTile.Y);
                }
            }

            // Fallback: поиск по всем тайлам
            for (int attempt = 0; attempt < 100; attempt++)
            {
                int x = random.Next(room.MinX, room.MaxX + 1);
                int y = random.Next(room.MinY, room.MaxY + 1);

                if (x >= 0 && x < tiles.GetLength(0) && y >= 0 && y < tiles.GetLength(1))
                {
                    if (tiles[x, y].IsWalkable)
                        return new Vector2Int(x, y);
                }
            }

            return room.Center;
        }

        private void PlaceDecorations(GenerationConfig config)
        {
            // Деревья (непроходимые, не на врагах/сундуках)
            for (int i = 0; i < config.TreeCount; i++)
            {
                Vector2Int pos = FindValidDecorationPosition();
                if (pos.x >= 0)
                {
                    placedObjects.Add(new PlacedObject(LevelObjectType.Tree, pos.x, pos.y));
                }
            }

            // Кусты 
            for (int i = 0; i < config.BushCount; i++)
            {
                Vector2Int pos = FindValidDecorationPosition();
                if (pos.x >= 0)
                {
                    placedObjects.Add(new PlacedObject(LevelObjectType.Bush, pos.x, pos.y));
                }
            }

            // Камни (непроходимые, препятствия)
            for (int i = 0; i < config.RockCount; i++)
            {
                Vector2Int pos = FindValidDecorationPosition();
                if (pos.x >= 0)
                {
                    placedObjects.Add(new PlacedObject(LevelObjectType.Rock, pos.x, pos.y));
                }
            }

            // Ловушка
            for (int i = 0; i < config.TrapCount; i++)
            {
                Vector2Int pos = FindValidDecorationPosition();
                if (pos.x >= 0)
                {
                    placedObjects.Add(new PlacedObject(LevelObjectType.Trap, pos.x, pos.y));
                }
            }

            // Магические деревья (непроходимые, не на врагах/сундуках)
            for (int i = 0; i < config.MagicTreeCount; i++)
            {
                Vector2Int pos = FindValidDecorationPosition();
                if (pos.x >= 0)
                {
                    placedObjects.Add(new PlacedObject(LevelObjectType.MagicTree, pos.x, pos.y));
                }
            }
            //AddDecorations(config.TrapCount, LevelObjectType.Trap);
            //AddDecorations(config.MagicTreeCount, LevelObjectType.MagicTree);
        }

        private void AddDecorations(int count, LevelObjectType objectType)
        {
            for (int i = 0; i < count; i++)
            {
                Vector2Int pos = FindValidDecorationPosition();
                if (pos.x >= 0)
                {
                    placedObjects.Add(new PlacedObject(objectType, pos.x, pos.y));
                }
            }
        }

        private Vector2Int FindValidDecorationPosition()
        {
            // Сначала проверяем все комнаты
            List<Rooms.Room> shuffledRooms = regions.OrderBy(x => random.Next()).ToList();

            foreach (var room in shuffledRooms)
            {
                for (int attempt = 0; attempt < 20; attempt++)
                {
                    int x = random.Next(room.MinX, room.MaxX + 1);
                    int y = random.Next(room.MinY, room.MaxY + 1);

                    if (IsValidDecorationPosition(x, y))
                    {
                        return new Vector2Int(x, y);
                    }
                }
            }

            return new Vector2Int(-1, -1);
        }

        private bool IsValidDecorationPosition(int x, int y, int minDistanceToOtherObjects = 2)
        {
            // Проверка границ
            if (x < 0 || x >= tiles.GetLength(0) || y < 0 || y >= tiles.GetLength(1))
                return false;

            // Только на полу
            if (!tiles[x, y].IsWalkable)
                return false;

            // Проверка расстояния до других объектов
            foreach (var obj in placedObjects)
            {
                int dx = Mathf.Abs(obj.Position.x - x);
                int dy = Mathf.Abs(obj.Position.y - y);
                if (dx < minDistanceToOtherObjects && dy < minDistanceToOtherObjects)
                    return false;
            }
            // Не слишком близко к стенам (для деревьев)
            if (IsNearWall(x, y, 2))
                return false;

            return true;
        }

        private bool IsNearWall(int x, int y, int distance)
        {
            for (int dx = -distance; dx <= distance; dx++)
            {
                for (int dy = -distance; dy <= distance; dy++)
                {
                    int nx = x + dx;
                    int ny = y + dy;

                    if (nx >= 0 && nx < tiles.GetLength(0) && ny >= 0 && ny < tiles.GetLength(1))
                    {
                        if (tiles[nx, ny].Type == Tiles.TileType.Wall)
                            return true;
                    }
                }
            }
            return false;
        }
    }
}