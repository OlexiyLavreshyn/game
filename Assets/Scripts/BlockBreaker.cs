using UnityEngine;
using UnityEngine.Tilemaps;
using TMPro;

public class BlockBreaker : MonoBehaviour
{
    public Tilemap obstacleTilemap;
        public Tilemap groundTilemap;
public int blocksBroken = 0; // total blocks broken

    public Tile stoneTile;
    public Tile grassTile;
    public Tile tunnelTile;
    public TMP_Text blocksCounterText; // assign in inspector

    public DigAreaGenerator digAreaGenerator; // reference to generator script

    public float breakRange = 1.5f;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            BreakTile();
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            UseTunnel();
        }
    }


    void BreakTile()
    {
    Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
    mouseWorldPosition.z = 0f;

    Vector3Int tilePosition = obstacleTilemap.WorldToCell(mouseWorldPosition);

    Vector3 playerPosition = transform.position;
    Vector3 tileWorldPosition = obstacleTilemap.GetCellCenterWorld(tilePosition);
    float distanceToTile = Vector3.Distance(playerPosition, tileWorldPosition);

    if (distanceToTile > breakRange)
        return;

    TileBase currentObstacle = obstacleTilemap.GetTile(tilePosition);

    if (currentObstacle == stoneTile)
    {
        obstacleTilemap.SetTile(tilePosition, null);
        groundTilemap.SetTile(tilePosition, grassTile);

        // increment counter
        blocksBroken++;
        if (blocksCounterText != null)
        {
            blocksCounterText.text = "Blocks Broken: " + blocksBroken;
        }       

        // Reveal tunnel if this was the hidden block
        if (tilePosition == digAreaGenerator.GetTunnelPosition())
        {
            groundTilemap.SetTile(tilePosition, tunnelTile);
            Debug.Log("Tunnel revealed!");
        }
    }

    }


    void UseTunnel()
    {
    Vector3Int tunnelPos = digAreaGenerator.GetTunnelPosition();

    Vector3 playerPos = transform.position;
    Vector3 tunnelWorldPos = groundTilemap.CellToWorld(tunnelPos);

    float distance = Vector3.Distance(playerPos, tunnelWorldPos);

    // Player must be close to tunnel
    if (distance <= 1.5f && groundTilemap.GetTile(tunnelPos) == tunnelTile)
    {
        WinGame();
    }
    }


    void WinGame()
    {
        Debug.Log("YOU FOUND THE TUNNEL! Next level...");
        
        // regenerate area with bigger size
        digAreaGenerator.GenerateNextLevel();
        
        // optional: move player to new spawn
        Vector3 spawnPos = digAreaGenerator.areaStartWorld; // we can expose this from generator
        transform.position = spawnPos;
    }

}
