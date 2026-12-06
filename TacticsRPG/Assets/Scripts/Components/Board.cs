using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//Loads LevelData and create a game board level at run-time
public class Board : MonoBehaviour
{
    Point[] dirs = new Point[4]
    {
        new Point(0, 1),
        new Point(0, -1),
        new Point(1, 0),
        new Point(-1, 0)
    };

    static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    static readonly int ColorId = Shader.PropertyToID("_Color");
    static MaterialPropertyBlock propBlock = new MaterialPropertyBlock();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        propBlock = new MaterialPropertyBlock();
    }

    Color defaultTileColor = new Color(1, 1, 1, 1);


    [SerializeField] GameObject tilePrefab;
    public Dictionary<Point, Tile> tiles = new Dictionary<Point, Tile>();

    public void Load(LevelData data)
    {
        // Create or find the LevelData parent GameObject
        GameObject levelDataParent = GameObject.Find("LevelData");
        if (levelDataParent == null)
        {
            levelDataParent = new GameObject("LevelData");
        }
        
        for (int i = 0; i < data.tiles.Count; i++)
        {
            GameObject instance = Instantiate(tilePrefab) as GameObject;
            instance.transform.SetParent(levelDataParent.transform); // Parent to LevelData GameObject
            Tile t = instance.GetComponent<Tile>();
            t.Load(data.tiles[i]);
            tiles.Add(t.pos, t);
        }
    }

    // Highlight colours: movement range, ability range, ability area under the cursor
    public static readonly Color MoveColor = new Color(0.35f, 0.65f, 1f, 1f);
    public static readonly Color AbilityColor = new Color(1f, 0.45f, 0.35f, 1f);
    public static readonly Color AreaColor = new Color(1f, 0.85f, 0.2f, 1f);

    public void SelectTiles (List<Tile> tiles)
    {
        SelectTiles(tiles, MoveColor);
    }

    public void SelectTiles(List<Tile> tiles, Color color)
    {
        for (int i = tiles.Count - 1; i >= 0; --i)
            SetTileColor(tiles[i], color);
    }

    public void DeSelectTiles(List<Tile> tiles)
    {
        SelectTiles(tiles, defaultTileColor);
    }

    // URP Lit reads _BaseColor; _Color kept for built-in shaders.
    // Property block: no per-tile material instances.
    public void SetTileColor(Tile tile, Color color)
    {
        Renderer r = tile.tileRenderer;
        r.GetPropertyBlock(propBlock);
        propBlock.SetColor(BaseColorId, color);
        propBlock.SetColor(ColorId, color);
        r.SetPropertyBlock(propBlock);
    }

    //Pathfinding logic
    //1 - decide which tile to start from. 
    //The tile is added to a queue of tiles for checking now.
    //This first tile has a distance of 0,
    //and no prev tile which indicates that it is the beginning of the path.


    //This method will return a list of Tiles, 
    //starting from a specific tile, which meet a certain criteria
    public List<Tile> Search (Tile start, Func<Tile, Tile, bool> addTile)
    {
        List<Tile> retValue = new List<Tile>();
        retValue.Add(start);

        ClearSearch();
        Queue<Tile> checkNext = new Queue<Tile>();
        Queue<Tile> checkNow = new Queue<Tile>();

        //Set correct value on start tile and add it to the list to be checked
        start.distance = 0;
        checkNow.Enqueue(start);

        //Loop that dequeues a tile and performs logic on it
        while(checkNow.Count > 0)
        {
            Tile t = checkNow.Dequeue();
            //Logic here

            //nested for loop which gets the tiles 
            //in each direction from the currently selected tile
            for (int i = 0; i < 4; i++)
            {
                Tile next = GetTile(t.pos + dirs[i]);

                //Verify if got a tile reference (there might be holes in the board)
                //If so, compare the distance which it has marked
                if (next == null || next.distance <= t.distance + 1)
                    continue;

                if(addTile(t, next))
                {
                    next.distance = t.distance + 1;
                    next.prev = t;
                    checkNext.Enqueue(next);
                    retValue.Add(next);
                }
            }

            //Queue Cleared? If so, swap queues references of points from the checknow points to the check next
            if (checkNow.Count == 0)
                SwapReference(ref checkNow, ref checkNext);
        }


        return retValue;
    }

    void SwapReference(ref Queue<Tile> a, ref Queue<Tile> b)
    {
        Queue<Tile> temp = a;
        a = b;
        b = temp;
    }

    public Tile GetTile(Point P)
    {
        tiles.TryGetValue(P, out Tile t);
        return t;
    }

    void ClearSearch()
    {
        foreach (Tile t in tiles.Values)
        {
            t.prev = null;
            t.distance = int.MaxValue;
        }
    }
}
