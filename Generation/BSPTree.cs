using System.Collections.Generic;
using UnityEngine;
using static Rooms;

public class BSPTree
{
    private int width;
    private int height;
    private int minRoomSize;
    private float splitRatio;
    private List<Room> rooms;
    private BSPNode root;
    private System.Random random;
    float LONG = 1.5f;

    public BSPTree(int width, int height, int minRoomSize, float splitRatio)
    {
        this.width = width;
        this.height = height;
        this.minRoomSize = minRoomSize;
        this.splitRatio = splitRatio;
        this.rooms = new List<Room>();
        this.random = new System.Random();
    }

    public void Generate()
    {
        root = new BSPNode(0, 0, width, height);
        SplitNode(root);
        CreateRooms(root);
    }

    private void SplitNode(BSPNode node)
    {
        if (node.Width < minRoomSize * 2 || node.Height < minRoomSize * 2)
            return;

        bool splitVertical = random.Next(2) == 0;

        if (node.Width > node.Height * LONG)
            splitVertical = true;
        else if (node.Height > node.Width * LONG)
            splitVertical = false;

        if (splitVertical)
        {
            int minSplit = minRoomSize;
            int maxSplit = node.Width - minRoomSize;

            if (maxSplit <= minSplit) return;

            int splitPoint = random.Next(minSplit, maxSplit);
            splitPoint = Mathf.RoundToInt(splitPoint * splitRatio);
            splitPoint = Mathf.Clamp(splitPoint, minSplit, maxSplit);

            BSPNode left = new BSPNode(node.X, node.Y, splitPoint, node.Height);
            BSPNode right = new BSPNode(node.X + splitPoint, node.Y, node.Width - splitPoint, node.Height);

            node.Left = left;
            node.Right = right;

            SplitNode(left);
            SplitNode(right);
        }
        else
        {
            int minSplit = minRoomSize;
            int maxSplit = node.Height - minRoomSize;

            if (maxSplit <= minSplit) return;

            int splitPoint = random.Next(minSplit, maxSplit);
            splitPoint = Mathf.RoundToInt(splitPoint * splitRatio);
            splitPoint = Mathf.Clamp(splitPoint, minSplit, maxSplit);

            BSPNode bottom = new BSPNode(node.X, node.Y, node.Width, splitPoint);
            BSPNode top = new BSPNode(node.X, node.Y + splitPoint, node.Width, node.Height - splitPoint);

            node.Left = bottom;
            node.Right = top;

            SplitNode(bottom);
            SplitNode(top);
        }
    }

    private void CreateRooms(BSPNode node)
    {
        if (node == null) return;

        if (node.Left == null && node.Right == null)
        {
            // »спользуем новый экземпл€р Random дл€ каждой комнаты
            int newRoomWidth = random.Next(minRoomSize, Mathf.Max(minRoomSize + 1, node.Width - 2));
            int newRoomHeight = random.Next(minRoomSize, Mathf.Max(minRoomSize + 1, node.Height - 2));

            // ќграничиваем размеры комнаты
            newRoomWidth = Mathf.Min(newRoomWidth, node.Width - 3);
            newRoomHeight = Mathf.Min(newRoomHeight, node.Height - 3);

            if (newRoomWidth < 3 || newRoomHeight < 3) return;

            int maxX = node.Width - newRoomWidth;
            int maxY = node.Height - newRoomHeight;

            int newRoomX = node.X + (maxX > 1 ? random.Next(1, maxX) : 1);
            int newRoomY = node.Y + (maxY > 1 ? random.Next(1, maxY) : 1);

            newRoomX = Mathf.Clamp(newRoomX, node.X + 1, node.X + node.Width - newRoomWidth - 1);
            newRoomY = Mathf.Clamp(newRoomY, node.Y + 1, node.Y + node.Height - newRoomHeight - 1);

            Room room = new Room(rooms.Count, newRoomX, newRoomY, newRoomX + newRoomWidth, newRoomY + newRoomHeight);
            rooms.Add(room);
            node.Room = room;
        }
        else
        {
            CreateRooms(node.Left);
            CreateRooms(node.Right);

            if (node.Left != null && node.Right != null && node.Left.Room != null && node.Right.Room != null)
            {
                //ConnectRooms(node.Left.Room, node.Right.Room);
            }
        }
    }

    private void ConnectRooms(Room room1, Room room2)
    {
        Vector2Int point1 = room1.Center;
        Vector2Int point2 = room2.Center;

        int corridorId = -1 - rooms.Count;

        int midX = point2.x;
        int midY = point1.y;

        Room corridorH = new Room(corridorId,
            Mathf.Min(point1.x, midX),
            midY,
            Mathf.Max(point1.x, midX),
            midY);

        Room corridorV = new Room(corridorId - 1,
            midX,
            Mathf.Min(point1.y, point2.y),
            midX,
            Mathf.Max(point1.y, point2.y));

        rooms.Add(corridorH);
        rooms.Add(corridorV);
    }

    public List<Room> GetRooms()
    {
        return rooms.FindAll(r => r != null && r.Id >= 0);
    }

    private class BSPNode
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public BSPNode Left { get; set; }
        public BSPNode Right { get; set; }
        public Room Room { get; set; }

        public BSPNode(int x, int y, int width, int height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }
    }
}