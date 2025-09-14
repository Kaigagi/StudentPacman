using System.Collections;
using System.Collections.Generic;
using Script;
using UnityEngine;
using UnityEngine.Tilemaps;

public class LevelGenerator : MonoBehaviour
{
    public Tilemap TileMap { get; set; }
    public Grid Grid { get; set; }
    
    //Tiles
    [SerializeField] private Tile OuterCorner;
    [SerializeField] private Tile OuterWall;
    [SerializeField] private Tile InnerCorner;
    [SerializeField] private Tile InnerWall;
    [SerializeField] private Tile Door;
    [SerializeField] private Tile EmptyRoadTile;
    [SerializeField] private Tile PelletRoadTile;
    [SerializeField] private Tile TJunction;
    
    //Power Pellet prefabs because power pellet has animation, so I think it's better using game object instead of tile
    [SerializeField] private GameObject powerPellet;
    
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
    
    //Full map after mirror the first quarter
    private int[,] fullMap;
    
    //First generate full map from 1 quarter
    //Then Place all the tiles in
    //Finally, loop through the full map again to rotate tiles, then spawn the power pellets
    private void Start()
    {
        fullMap = GenerateFullMap(levelMap);
        GenerateLevel();
        RotateTiles();
        SpawnPowerPellet();
    }
    
    void PrintMap(int[,] map)
    {
        int rows = map.GetLength(0);
        int cols = map.GetLength(1);

        for (int r = 0; r < rows; r++)
        {
            string line = "";
            for (int c = 0; c < cols; c++)
            {
                line += map[r, c] + " ";
            }
            Debug.Log(line);
        }
    }
    
    /***
     * Generate the full map based on first quarter
     */
    private int[,] GenerateFullMap(int[,] quarter)
    {
        int rows = quarter.GetLength(0);
        int cols = quarter.GetLength(1);

        // The final map will be double in both directions
        int[,] fullMap = new int[rows * 2 - 1, cols * 2];

        // Fill the top-left quarter (original)
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                int val = quarter[r, c];

                // Top-left
                fullMap[r, c] = val;

                // Top-right (mirror horizontally)
                fullMap[r, (2 * cols - 1) - c] = val;

                //skip last row
                if (r != rows - 1)
                {
                    // Bottom-left (mirror vertically)
                    fullMap[(2 * rows - 1) - r - 1, c] = val;

                    // Bottom-right (mirror both)
                    fullMap[(2 * rows - 1) - r - 1, (2 * cols - 1) - c] = val;
                }
            }
        }

        return fullMap;
    }
    
    /***
     * Place every tiles according to the full map without rotation 
     */
    private void GenerateLevel()
    {
        for (int row = 0; row < fullMap.GetLength(0); row++)
        {
            for (int col = 0; col < fullMap.GetLength(1); col++)
            {
                int tileValue = fullMap[row, col];
                TileBase tile = GetTileFromValue(tileValue);

                if (tile != null)
                {
                    // Unity's tilemap coordinates: col = x, row = y
                    Vector3Int position = new Vector3Int(col, -row, 0); 
                    TileMap.SetTile(position, tile);
                }
            }
        }
    }
    
    /***
     * After tile placing and rotation, I spawn the power pellet at correct place
     */
    private void SpawnPowerPellet()
    {
        for (int row = 0; row < fullMap.GetLength(0); row++)
        {
            for (int col = 0; col < fullMap.GetLength(1); col++)
            {
                if (fullMap[row, col] == 6)
                {
                    Vector3Int position = new Vector3Int(col, -row, 0);
                    Instantiate(powerPellet, TileMap.GetCellCenterWorld(position), Quaternion.identity);
                }
            }
        }
    }
    
    //Mimic rule tile behaviour for corner walls
    private Matrix4x4 GetCornerRotation(TileSurround surround, int mapValue, int surroundWallValue)
    {
        bool leftIsWallOrSame = surround.Left == surroundWallValue || surround.Left == mapValue;
        bool rightIsWallOrSame = surround.Right == surroundWallValue || surround.Right == mapValue;
        bool topIsWallOrSame = surround.Top == surroundWallValue || surround.Top == mapValue;
        bool downIsWallOrSame = surround.Down == surroundWallValue || surround.Down == mapValue;
        bool topLeftIsWallOrSame = surround.TopLeft == surroundWallValue || surround.TopLeft == mapValue;
        bool topRightIsWallOrSame = surround.TopRight == surroundWallValue || surround.TopRight == mapValue;
        bool downLeftIsWallOrSame = surround.DownLeft == surroundWallValue || surround.DownLeft == mapValue;
        bool downRightIsWallOrSame = surround.DownRight == surroundWallValue || surround.DownRight == mapValue;

        // --- 8-direction cases first ---

        // Top + Right + TopRight
        if (topIsWallOrSame && rightIsWallOrSame && topRightIsWallOrSame &&
            downIsWallOrSame && leftIsWallOrSame && !downLeftIsWallOrSame)
        {
            return Matrix4x4.Rotate(Quaternion.Euler(0, 0, 0)); // no rotation
        }

        // Top + Left + TopLeft
        if (topIsWallOrSame && leftIsWallOrSame && downRightIsWallOrSame &&
            downIsWallOrSame && rightIsWallOrSame && !topLeftIsWallOrSame)
        {
            return Matrix4x4.Rotate(Quaternion.Euler(0, 0, -90)); // 90° CW
        }

        // Down + Left + DownLeft
        if (downIsWallOrSame && leftIsWallOrSame && downLeftIsWallOrSame &&
            topIsWallOrSame && rightIsWallOrSame && !topRightIsWallOrSame)
        {
            return Matrix4x4.Rotate(Quaternion.Euler(0, 0, -180)); // 180°
        }

        // Down + Right + DownRight
        if (downIsWallOrSame && rightIsWallOrSame && topLeftIsWallOrSame &&
            topIsWallOrSame && leftIsWallOrSame && !downRightIsWallOrSame)
        {
            return Matrix4x4.Rotate(Quaternion.Euler(0, 0, -270)); // 270° CW
        }

        // --- 4-direction fallback cases ---

        // left + down = no rotation
        if (leftIsWallOrSame && downIsWallOrSame && !topIsWallOrSame && !rightIsWallOrSame)
        {
            return Matrix4x4.Rotate(Quaternion.Euler(0, 0, 0));
        }

        // left + up = rotate 90° clockwise
        if (leftIsWallOrSame && topIsWallOrSame && !rightIsWallOrSame && !downIsWallOrSame)
        {
            return Matrix4x4.Rotate(Quaternion.Euler(0, 0, -90));
        }

        // up + right = rotate 180°
        if (topIsWallOrSame && rightIsWallOrSame && !downIsWallOrSame && !leftIsWallOrSame)
        {
            return Matrix4x4.Rotate(Quaternion.Euler(0, 0, -180));
        }

        // right + down = rotate 270° clockwise
        if (rightIsWallOrSame && downIsWallOrSame && !topIsWallOrSame && !leftIsWallOrSame)
        {
            return Matrix4x4.Rotate(Quaternion.Euler(0, 0, -270));
        }

        // fallback: identity
        return Matrix4x4.identity;
    }

    //Mimic rule tile behaviour for straight walls
    private Matrix4x4 GetWallRotation(TileSurround surround, int mapValue, int surroundCornerValue)
    {
        bool leftIsWallOrSame = surround.Left == surroundCornerValue || surround.Left == mapValue || surround.Left == 7 || surround.Left == 8;
        bool rightIsWallOrSame = surround.Right == surroundCornerValue || surround.Right == mapValue || surround.Right == 7 || surround.Right == 8;;
        bool topIsWallOrSame = surround.Top == surroundCornerValue || surround.Top == mapValue || surround.Top == 7 || surround.Top == 8;;
        bool downIsWallOrSame = surround.Down == surroundCornerValue || surround.Down == mapValue || surround.Down == 7 || surround.Down == 8;;
        
        //check case constrainted with 3 direction
        if (leftIsWallOrSame && rightIsWallOrSame)
        {
            return Matrix4x4.Rotate(Quaternion.Euler(0, 0, -90));
        }
        
        if (topIsWallOrSame && downIsWallOrSame)
        {
            return Matrix4x4.Rotate(Quaternion.Euler(0, 0, 0));
        }
        
        if (leftIsWallOrSame || rightIsWallOrSame)
        {
            return Matrix4x4.Rotate(Quaternion.Euler(0, 0, -90));
        }
        
        return Matrix4x4.identity;
    }
    
    /***
     * Because the T junction is not symmetric, so I have to both rotate and flip it 
     */
    private Matrix4x4 GetTJunctionRotation(TileSurround surround)
    {
        //one end outer wall, another end inner wall
        //Outer on the right
        if ((surround.Right == 2 || surround.Right == 1)&&(surround.Down == 3 || surround.Down == 4))
        {
            return Matrix4x4.Rotate(Quaternion.Euler(0, 0, 0));
        }
        
        //Flip y
        if ((surround.Right == 2 || surround.Right == 1)&&(surround.Top == 3 || surround.Top == 4))
        {
            return Matrix4x4.TRS(
                Vector3.zero, 
                Quaternion.Euler(0, 0, 0),
                new Vector3(1, -1, 1)  
            );
        }
        
        //-------------------------------------------
        //Outer Down
        if ((surround.Down == 2 || surround.Down == 1)&&(surround.Left == 3 || surround.Left == 4))
        {
            return Matrix4x4.Rotate(Quaternion.Euler(0, 0, -90));
        }
        
        //Flip x
        if ((surround.Down == 2 || surround.Down == 1)&&(surround.Right == 3 || surround.Right == 4))
        {
            return Matrix4x4.TRS(
                Vector3.zero, 
                Quaternion.Euler(0, 0, -90),
                new Vector3(-1, 1, 1)  
            );
        }
        
        //-------------------------------------------
        //Outer Left
        if ((surround.Left == 2 || surround.Left == 1)&&(surround.Top == 3 || surround.Top == 4))
        {
            return Matrix4x4.Rotate(Quaternion.Euler(0, 0, -180));
        }
        
        //flip y
        if ((surround.Left == 2 || surround.Left == 1)&&(surround.Down == 3 || surround.Down == 4))
        {
            return Matrix4x4.TRS(
                Vector3.zero, 
                Quaternion.Euler(0, 0, -180),
                new Vector3(1, -1, 1)  
            );
        }
        
        //-------------------------------------------
        //Outer Top
        if ((surround.Top == 2 || surround.Top == 1)&&(surround.Right == 3 || surround.Right == 4))
        {
            return Matrix4x4.Rotate(Quaternion.Euler(0, 0, -270));
        }
        
        //handle flip x
        if ((surround.Top == 2 || surround.Top == 1)&&(surround.Left == 3 || surround.Left == 4))
        {
            return Matrix4x4.TRS(
                Vector3.zero, 
                Quaternion.Euler(0, 0, -270),
                new Vector3(-1, 1, 1)   // scale X by -1
            );
        }

        // fallback: identity
        return Matrix4x4.identity;
    }
    
    /***
     * Return the correct rotation for each cell, default is no rotation
     */
    private Matrix4x4 GetTileRotation(TileSurround surround, int mapValue)
    {
        switch (mapValue)
        {
            case 1: return GetCornerRotation(surround, 1, 2);
            case 3: return GetCornerRotation(surround, 3, 4);
            case 2: return GetWallRotation(surround, 2, 1);
            case 4: return GetWallRotation(surround, 4, 3);
            case 7: return GetTJunctionRotation(surround);
            default: return Matrix4x4.identity;
        }
    }
    
    /***
     * Get the surround tiles of fullMap[row, col], assign -1 to non-existing tiles that exceed fullMap bound
     */
    private TileSurround GetTileSurround(int row, int col)
    {
        int rows = fullMap.GetLength(0);
        int cols = fullMap.GetLength(1);

        int top = (row > 0) ? fullMap[row - 1, col] : -1;
        int down = (row < rows - 1) ? fullMap[row + 1, col] : -1;
        int left = (col > 0) ? fullMap[row, col - 1] : -1;
        int right = (col < cols - 1) ? fullMap[row, col + 1] : -1;

        int topRight = (row > 0 && col < cols - 1) ? fullMap[row - 1, col + 1] : -1;
        int topLeft = (row > 0 && col > 0) ? fullMap[row - 1, col - 1] : -1;
        int downRight = (row < rows - 1 && col < cols - 1) ? fullMap[row + 1, col + 1] : -1;
        int downLeft = (row < rows - 1 && col > 0) ? fullMap[row + 1, col - 1] : -1;

        TileSurround surround = new TileSurround(
            top, down, left, right,
            topRight, topLeft, downRight, downLeft
        );

        return surround;
    }


    //Loop though full map and rotate desired tiles
    private void RotateTiles()
    {
        for (int row = 0; row < fullMap.GetLength(0); row++)
        {
            for (int col = 0; col < fullMap.GetLength(1); col++)
            {
                Vector3Int position = new Vector3Int(col, -row, 0); 
                
                TileSurround surround = GetTileSurround(row, col);
                Matrix4x4 rotation = GetTileRotation(surround, fullMap[row, col]);
                TileMap.SetTransformMatrix(position, rotation);
            }
        }
    }
    
    /***
     * Map the number with the actual tile
     */
    private TileBase GetTileFromValue(int value)
    {
        switch (value)
        {
            case 0: return EmptyRoadTile; // empty space
            case 1: return OuterCorner;
            case 2: return OuterWall;
            case 3: return InnerCorner;
            case 4: return InnerWall;
            case 5: return PelletRoadTile;
            case 6: return EmptyRoadTile; // Power pellet tile can be a variation
            case 7: return TJunction;
            case 8: return Door;
            default: return null;
        }
    }
}
