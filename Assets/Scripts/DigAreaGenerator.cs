using UnityEngine;
using UnityEngine.Tilemaps;

public class DigAreaGenerator : MonoBehaviour
{
    public Tilemap obstacleTilemap;
    public Tilemap groundTilemap;

    public TileBase breakableTile;
    public TileBase borderTile;

    public GameObject player;

    public int width = 10;
    public int height = 10;
    public int widthIncrement = 1;   // increase width each level
    public int heightIncrement = 1;  // increase height each level


    public TileBase grassTile;


    private Vector3Int tunnelPosition;
    private Vector3Int areaStart;

    void Start()
    {
        GenerateArea();
    }


    public void ClearArea()
    {
        obstacleTilemap.ClearAllTiles();
        groundTilemap.ClearAllTiles();
    }

    public Vector3 areaStartWorld
    {
        get
        {
            return groundTilemap.GetCellCenterWorld(areaStart);
        }
    }


    public void GenerateNextLevel()
    {
        ClearArea();

        width += widthIncrement;
        height += heightIncrement;

        GenerateArea();  // call your existing GenerateArea()
    }

    void GenerateArea()
    {
        int startX = Random.Range(0, 0);
        int startY = Random.Range(0, 0);

        areaStart = new Vector3Int(startX, startY, 0);

        int tunnelX, tunnelY;
        Vector3Int potentialTunnelPos;

        do
        {
            tunnelX = Random.Range(0, width);
            tunnelY = Random.Range(0, height);
            potentialTunnelPos = new Vector3Int(startX + tunnelX, startY + tunnelY, 0);
        } 
        while (potentialTunnelPos == areaStart); // make sure it’s not the player spawn

        tunnelPosition = potentialTunnelPos;


        // Create walls + breakable area
        for (int x = -1; x <= width; x++)
        {
            for (int y = -1; y <= height; y++)
            {
                Vector3Int pos = new Vector3Int(startX + x, startY + y, 0);

                bool isBorder =
                    x == -1 || y == -1 ||
                    x == width || y == height;

                if (isBorder)
                {
                    obstacleTilemap.SetTile(pos, borderTile);      // Unbreakable wall
                }
                else
                {
                    // If this is player's spawn position — make it grass
                    if (pos == areaStart)
                    {
                        obstacleTilemap.SetTile(pos, null);
                        groundTilemap.SetTile(pos, grassTile);
                    }
                    else
                    {
                        obstacleTilemap.SetTile(pos, breakableTile);
                    }
                }
            }
        }

        SpawnPlayerInCorner();
    }

    void SpawnPlayerInCorner()
    {
        // Spawn at bottom-left corner
        Vector3 spawnWorldPos = groundTilemap.GetCellCenterWorld(areaStart);
        player.transform.position = spawnWorldPos;
    }

    public Vector3Int GetTunnelPosition()
    {
        return tunnelPosition;
    }
}
