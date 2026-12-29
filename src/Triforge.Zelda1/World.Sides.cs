using Triforge.Zelda1.IO;
using Triforge.Zelda1.Render;

namespace Triforge.Zelda1;

// The wide screen: what is on both sides of the NES's picture. Outside, the places next to this one, as the player left them.
// In a dungeon, the rooms next to it that were visited, in half-light; the others stay dark: nothing is given away. In a cave,
// a cellar and at the world's edge, the last column goes on.
internal sealed unsafe partial class World
{
    private const int SideLight = 96;        // of 256: a dungeon's room beside this one
    private const int FullLight = 256;

    private readonly record struct SideKey(RoomMap Map, int Level, int Quest, int Room, bool Secret, bool Shortcut);

    [Triforge.Classic.Unkept] private readonly Dictionary<SideKey, byte[]> _sideRooms = new();

    /// <summary>What is beside a room drawn there; <paramref name="except"/>: a room drawn by itself (the scroll's other one).</summary>
    private void DrawSides(int roomId, int mapIndex, int offsetX, int offsetY, int except = -1)
    {
        if (Graphics.Side == 0)
            return;
        int row = roomId >> 4, col = roomId & 15;
        for (int way = -1; way <= 1; way += 2)
        {
            int x = offsetX + way * TileMapWidth;
            if (x >= TileMapWidth + Graphics.Side || x + TileMapWidth <= -Graphics.Side)
                continue;
            int beside = col + way is >= 0 and < WorldWidth ? MakeRoomId(row, col + way) : -1;
            if (Graphics.Modern && IsOverworld() && beside < 0 && !IsPlayingCave())
                DrawLandEdge(row, col, x, offsetY);
            else if (IsPlayingCave() || !IsOverworld() && !IsUWMain(roomId) || IsOverworld() && beside < 0)
                DrawEdge(roomId, mapIndex, way, offsetX, offsetY);
            else if (beside < 0 || beside == except)
                continue;
            else if (IsOverworld())
            {
                if (!DrawLand(beside, SideRoom(beside), x, offsetY))
                    DrawTiles(beside, SideRoom(beside), x, offsetY);
            }
            else if (IsUWMain(beside) && GetRoomFlags(beside).VisitState)
            {
                Graphics.DrawImage(_wallsBmp, 0, 0, TileMapWidth, TileMapHeight, x, TileMapBaseY + offsetY, _roomAttrs[beside].GetOuterPalette(), 0);
                DrawTiles(beside, SideRoom(beside), x, offsetY);
                DrawDoors(beside, false, x, offsetY);
                DrawDoors(beside, true, x, offsetY);
                Graphics.Picture.Dim(x, TileMapBaseY + offsetY, TileMapWidth, TileMapHeight, SideLight);
            }
        }
    }

    // A dungeon's room in the scroll: from the half-light it had beside the other to its own, and back.
    private void DimScrolled(int offsetX, int offsetY)
    {
        if (Graphics.Side == 0 || IsOverworld() || offsetX == 0)
            return;
        int away = Math.Min(Math.Abs(offsetX), TileMapWidth);
        Graphics.Picture.Dim(offsetX, TileMapBaseY + offsetY, TileMapWidth, TileMapHeight, FullLight - (FullLight - SideLight) * away / TileMapWidth);
    }

    // The room's last two columns again and again, to the end of the picture.
    private void DrawEdge(int roomId, int mapIndex, int way, int offsetX, int offsetY)
    {
        var map = _tileMaps[mapIndex];
        bool inside = IsUWCellar(roomId) || IsPlayingCave();
        var palette = inside ? (Palette)3 : _roomAttrs[roomId].GetOuterPalette();
        for (int away = 1; away * 2 * TileWidth < Graphics.Side + 2 * TileWidth; away++)
            for (int r = 0; r < Rows; r++)
                for (int half = 0; half < 2; half++)
                {
                    int c = way < 0 ? half : Columns - 2 + half;
                    int x = (way < 0 ? -away * 2 : Columns + (away - 1) * 2) + half;
                    DrawTile(map.Refs(r, c), offsetX + x * TileWidth, offsetY + r * TileHeight, palette);
                }
    }

    private void DrawTiles(int roomId, byte[] tiles, int offsetX, int offsetY)
    {
        var outer = _roomAttrs[roomId].GetOuterPalette();
        var inner = _roomAttrs[roomId].GetInnerPalette();
        for (int r = _startRow; r < _startRow + _rowCount; r++)
            for (int c = _startCol; c < _startCol + _colCount; c++)
                DrawTile(tiles[r * Columns + c], offsetX + c * TileWidth, offsetY + r * TileHeight, r is < 4 or >= 18 || c is < 4 or >= 28 ? outer : inner);
    }

    private static void DrawTile(int tile, int x, int y, Palette palette) =>
        Graphics.DrawTile(TileSheet.Background, (tile & 15) * TileWidth, (tile >> 4) * TileHeight, TileWidth, TileHeight, x, TileMapBaseY + y, palette, 0);

    // A room's tiles as the player left it, without entering it: LoadLayout's reading of the columns, no object made.
    private byte[] SideRoom(int roomId)
    {
        var flags = GetRoomFlags(roomId);
        var key = new SideKey(_currentRoomMap, _infoBlock.LevelNumber, Profile.Quest, roomId, flags.SecretState, flags.ShortcutState);
        if (_sideRooms.TryGetValue(key, out var made))
            return made;
        if (_sideRooms.Count > 256)
            _sideRooms.Clear();
        var map = new TileMap();
        bool outside = IsOverworld();
        var attrs = GetOWRoomAttrs(roomId);
        var columns = _roomCols[_roomAttrs[roomId].GetUniqueRoomId()];
        for (int i = 0; i < _colCount / 2; i++)
        {
            byte desc = columns.ColumnDesc[i];
            var table = _colTables.GetItem((byte)(desc >> 4));
            int at = 0;
            for (int found = -1; ; at++)
                if ((table[at] & 0x80) != 0 && ++found == (desc & 15))
                    break;
            int c = _startCol + i * 2;
            for (int r = _startRow; r < _startRow + _rowCount; at++)
            {
                byte t = table[at];
                int mob = outside ? t & 0x3F : t & 7;
                int times = outside ? 1 + (t >> 6 & 1) : 1 + (t >> 4 & 7);
                for (; times > 0 && r < _startRow + _rowCount; times--, r += 2)
                {
                    if (outside) LoadOWMob(ref map, r, c, mob);
                    else LoadUWMob(ref map, r, c, mob);
                    if (outside && flags.SecretState && attrs.IsInQuest(Profile.Quest))
                        switch (TileAttr.GetAction(_tileAttrs[mob]))
                        {
                            case TileAction.Bomb: PutMob(map, r, c, BlockObjType.MobCave); break;
                            case TileAction.Burn: PutMob(map, r, c, BlockObjType.MobStairs); break;
                        }
                }
            }
        }
        if (outside && flags.ShortcutState && FindSparseFlag(Sparse.Shortcut, roomId))
        {
            GetRoomCoord(_infoBlock.ShortcutPosition[attrs.GetShortcutStairsIndex()], out int row, out int col);
            PutMob(map, row * 2, col * 2, BlockObjType.MobStairs);
        }
        var tiles = new byte[TileMap.Size];
        for (int i = 0; i < tiles.Length; i++)
            tiles[i] = map.Refs(i);
        return _sideRooms[key] = tiles;
    }

    private void PutMob(TileMap map, int row, int col, BlockObjType mob) => LoadOWMob(ref map, row, col, (int)mob);
}
