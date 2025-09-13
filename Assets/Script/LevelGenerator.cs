using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class LevelGenerator : MonoBehaviour
{
    // 5 Tilemap properties with auto-get/set
    public Tilemap OuterWall { get; set; }
    public Tilemap InnerWall { get; set; }
    public Tilemap Door { get; set; }
    public Tilemap Road { get; set; }
    public Tilemap Other { get; set; }

    public Grid Grid { get; set; }

    [SerializeField] private RuleTile OuterWallRuleTile;
    [SerializeField] private RuleTile InnerWallRuleTile;
    [SerializeField] private RuleTile DoorWallRuleTile;
    [SerializeField] private Tile EmptyRoadTile;
    [SerializeField] private Tile PelletRoadTile;
    [SerializeField] private Tile TJunction;
    
    
    private int[,] levelMap =
    {
        {1,2,2,2,2,2,2,2,2,2,2,2,2,7},
        {2,5,5,5,5,5,5,5,5,5,5,5,5,4},
        {2,5,3,4,4,3,5,3,4,4,4,3,5,4},
        {2,6,4,0,0,4,5,4,0,0,0,4,5,4},
        {2,5,3,4,4,3,5,3,4,4,4,3,5,3},
        {2,5,5,5,5,5,5,5,5,5,5,5,5,5},
        {2,5,3,4,4,3,5,3,3,5,3,4,4,4},
        {2,5,3,4,4,3,5,4,4,5,3,4,4,3},
        {2,5,5,5,5,5,5,4,4,5,5,5,5,4},
        {1,2,2,2,2,1,5,4,3,4,4,3,0,4},
        {0,0,0,0,0,2,5,4,3,4,4,3,0,3},
        {0,0,0,0,0,2,5,4,4,0,0,0,0,0},
        {0,0,0,0,0,2,5,4,4,0,3,4,4,8},
        {2,2,2,2,2,1,5,3,3,0,4,0,0,0},
        {0,0,0,0,0,0,5,0,0,0,4,0,0,0},
    };

    public void PlaceTileAt(int row, int col)
    {
        // Get the value from levelMap
        int value = levelMap[row, col];

        // Convert to cell position in the Tilemap (x = col, y = -row to keep top-left origin)
        Vector3Int cellPos = new Vector3Int(col, -row, 0);

        switch (value)
        {
            case 0:
            case 6: // both 0 and 6 are EmptyRoadTile
                if (Road != null)
                    Road.SetTile(cellPos, EmptyRoadTile);
                break;

            case 1:
            case 2: // OuterWall
                if (OuterWall != null)
                    OuterWall.SetTile(cellPos, OuterWallRuleTile);
                break;

            case 3:
            case 4: // InnerWall
                if (InnerWall != null)
                    InnerWall.SetTile(cellPos, InnerWallRuleTile);
                break;

            case 5: // PelletRoad
                if (Road != null)
                    Road.SetTile(cellPos, PelletRoadTile);
                break;

            case 7: // TJunction
                if (Other != null)
                    Other.SetTile(cellPos, TJunction);
                break;

            case 8: // Door
                if (Door != null)
                    Door.SetTile(cellPos, DoorWallRuleTile);
                break;

            default:
                Debug.LogWarning($"Unknown levelMap value {value} at ({row},{col})");
                break;
        }
    }

    void Start()
    {   
        //generate first quarter
        for (int row = 0; row < levelMap.GetLength(0); row++)
        {
            for (int col = 0; col < levelMap.GetLength(1); col++)
            {
                PlaceTileAt(row, col);
            }
        }
    }

    void Update()
    {
        
    }
}