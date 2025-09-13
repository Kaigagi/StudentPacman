using UnityEngine;
using UnityEngine.Tilemaps;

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
        
        levelGenerator.OuterWall = CreateTilemap(gridGO.transform, "OutterWall", 0);
        levelGenerator.InnerWall = CreateTilemap(gridGO.transform, "InnerWall", 1);
        levelGenerator.Door = CreateTilemap(gridGO.transform, "Door", 2);
        levelGenerator.Road = CreateTilemap(gridGO.transform, "Road", 3);
        levelGenerator.Other = CreateTilemap(gridGO.transform, "Other", 4);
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