using UnityEngine;
using UnityEngine.Tilemaps;

/***
 * Handle Game objects modification, scene modification
 */
public class GameManager : MonoBehaviour
{
    [SerializeField] private Grid level1; // Existing grid to delete
    private LevelGenerator levelGenerator;
    
    //Delete level 1 at start
    void Start()
    {
        levelGenerator = GetComponent<LevelGenerator>();
        
        if (level1 != null)
        {
            Destroy(level1.gameObject);
        }
        
        GameObject gridGO = new GameObject("GeneratedLevel");
        Grid grid = gridGO.AddComponent<Grid>();
        
        levelGenerator.Grid = grid;
        
        grid.cellLayout = GridLayout.CellLayout.Rectangle;
        grid.cellSize = new Vector3(1, 1, 0);
        
        levelGenerator.TileMap = CreateTilemap(gridGO.transform, "TileMap", 1);
        //Align the generated level fit the camera
        levelGenerator.TileMap.transform.position =  new Vector3(-3, 4.3f, 0);
    }

    private Tilemap CreateTilemap(Transform parent, string name, int orderInLayer)
    {
        GameObject tilemapGO = new GameObject(name);
        tilemapGO.transform.parent = parent;

        // Add Tilemap and Renderer
        Tilemap tilemap = tilemapGO.AddComponent<Tilemap>();
        TilemapRenderer renderer = tilemapGO.AddComponent<TilemapRenderer>();

        // Set sorting order
        renderer.sortingOrder = orderInLayer;
        return tilemap;
    }
}