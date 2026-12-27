namespace TradeJackal.Terrain.Tiled;

public interface ITiledTerrain
{
    TileSettings Settings { get; }
    long Bytes { get; }
    int Blocks { get; }
    TileMesher BuildMesh();
}
