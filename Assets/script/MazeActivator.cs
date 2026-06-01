using UnityEngine;
using UnityEngine.InputSystem;
using System.Linq;
using StarterAssets;

public class MazeActivator : MonoBehaviour
{
    [Header("Prefabs & References")]
    public GameObject wallPrefab, pathPrefab, playerPrefab;
    public Camera mainCamera;
    public Camera mazeCamera;

    [Header("Maze Settings")]
    public int width = 11, height = 11;

    private Transform mazeParent;
    private int[,] maze;
    private InputAction clickAction, escAction;
    private int mazeSeed = 856975; // Seed cố định
    private System.Random rnd;
    Vector3 tempPos;
    void Start()
    {
        clickAction = new InputAction(binding: "<Mouse>/leftButton");
        escAction = new InputAction(binding: "<Keyboard>/escape");

        clickAction.performed += ctx => HandleMouseClick();
        escAction.performed += ctx => DestroyMaze();

        clickAction.Enable();
        escAction.Enable();

        rnd = new System.Random(mazeSeed);
        Debug.Log("Maze Seed: " + mazeSeed);
    }

    void Update()
    {
        if (clickAction.WasPressedThisFrame()) HandleMouseClick();
        if (escAction.WasPressedThisFrame()) DestroyMaze();
    }

    void HandleMouseClick()
    {
        Ray ray = mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            if (hit.collider.CompareTag("Cube"))
            {
                if (mazeParent == null)
                {
                    // Vị trí center maze trùng ô click
                    Vector3 top = hit.collider.bounds.center + Vector3.up * hit.collider.bounds.extents.y+ new Vector3 (0,3,0);
                    Vector3 mazeCenter = top + Vector3.up * 0.01f;
                    tempPos = hit.collider.bounds.center;
                    MazePlayer.originalPos = tempPos;
                    Debug.Log("pos " + tempPos);  
                    mazeParent = new GameObject("MazeParent").transform;
                    mazeParent.position = mazeCenter;
                    FirstPersonController.isupdate = false;
                    ThirdPersonController.isgo = false;
                    GenerateMaze();
                    SwitchToMazeCamera(mazeCenter);
                }
            }
        }
    }
    /*
        void GenerateMaze()
        {
            maze = new int[width, height];
            DFS(0, 0);

            Vector3 centerOffset = new Vector3(width / 2f, 0, height / 2f);

            // Sinh maze chính
            for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
            {
                Vector3 pos = mazeParent.position + new Vector3(x, 0, y) - centerOffset;
                GameObject tile = Instantiate(
                    maze[x, y] == 1 ? pathPrefab : wallPrefab,
                    pos,
                    maze[x, y] == 1 ? Quaternion.identity : Quaternion.Euler(0f, 90f, 0f),
                    mazeParent
                );
                tile.tag = maze[x, y] == 1 ? "Path" : "Wall";
            }

            // Viền maze
            for (int x = -1; x <= width; x++)
            {
                SpawnWallAt(x, -1, false, centerOffset);
                SpawnWallAt(x, height, false, centerOffset);
            }
            for (int y = 0; y < height; y++)
            {
                SpawnWallAt(-1, y, true, centerOffset);
                SpawnWallAt(width, y, true, centerOffset);
            }

            // Mục tiêu
            CreateGoal(1, 0, 3, Color.red);
            CreateGoal(2, 3, 0, Color.green);
            CreateGoal(3, 3, 6, Color.blue);

            // Player
            CreatePlayer(6, 3, centerOffset);
        }
    */
void GenerateMaze()
{
    maze = new int[width, height];
    DFS(0, 0);               // Sinh maze chính
    AddRandomOpenings(0.05f); //thêm nhánh phụ nhẹ để có 

    Vector3 centerOffset = new Vector3(width / 2f, 0, height / 2f);

    // Sinh maze chính
    for (int x = 0; x < width; x++)
    for (int y = 0; y < height; y++)
    {
        Vector3 pos = mazeParent.position + new Vector3(x, 0, y) - centerOffset;
        GameObject tile = Instantiate(
            maze[x, y] == 1 ? pathPrefab : wallPrefab,
            pos,
            maze[x, y] == 1 ? Quaternion.identity : Quaternion.Euler(0f, 90f, 0f),
            mazeParent
        );
        tile.tag = maze[x, y] == 1 ? "Path" : "Wall";
    }
    
    // Viền maze
    for (int x = -1; x < width; x++)
    {
        SpawnWallAt(x, -1, false, centerOffset);
        //SpawnWallAt(x, height, false, centerOffset);
    }
    for (int y = -1; y < height; y++)
    {
        SpawnWallAt(-1, y, true, centerOffset);
        //SpawnWallAt(width, y, true, centerOffset);
    }

    // Mục tiêu
    CreateGoal(1, 8, 4, Color.red);
    CreateGoal(2, 4, 0, Color.green);
    CreateGoal(3, 4, 8, Color.blue);

    // Player
    CreatePlayer(0, 4, centerOffset);
}

void DFS(int x, int y)
{
    maze[x, y] = 1;
    int[] dirs = { 0, 1, 2, 3 };

    foreach (int dir in dirs.OrderBy(i => rnd.Next()))
    {
        int nx = x, ny = y;
        switch (dir)
        {
            case 0: nx = x + 2; break; // phải
            case 1: nx = x - 2; break; // trái
            case 2: ny = y + 2; break; // lên
            case 3: ny = y - 2; break; // xuống
        }

        if (nx >= 0 && ny >= 0 && nx < width && ny < height && maze[nx, ny] == 0)
        {
            // Mở đường chính
            maze[(x + nx) / 2, (y + ny) / 2] = 1;
            DFS(nx, ny);
        }
        else if (nx >= 0 && ny >= 0 && nx < width && ny < height && maze[nx, ny] == 1 && rnd.NextDouble() < 0.12)
        {
            // 👈 12% cơ hội mở thêm đường phụ (ngẫu nhiên)
            maze[(x + nx) / 2, (y + ny) / 2] = 1;
        }
    }
}

void AddRandomOpenings(float chance = 0.15f)
{
    for (int x = 1; x < width - 1; x++)
    for (int y = 1; y < height - 1; y++)
    {
        if (maze[x, y] == 0 && rnd.NextDouble() < chance)
        {
            maze[x, y] = 1; // biến một số tường thành đường
        }
    }
}

    void SpawnWallAt(int x, int y, bool rotateY, Vector3 centerOffset)
    {
        Quaternion rot = rotateY ? Quaternion.Euler(0f, 90f, 0f) : Quaternion.identity;
        Vector3 pos = mazeParent.position + new Vector3(x, 0, y) - centerOffset;
        GameObject wall = Instantiate(wallPrefab, pos, rot, mazeParent);
        wall.tag = "Wall";
    }
/*
    void DFS(int x, int y)
    {
        maze[x, y] = 1;
        int[] dirs = { 0, 1, 2, 3 };
        foreach (int dir in dirs.OrderBy(i => rnd.Next()))
        {
            int nx = x, ny = y;
            switch (dir)
            {
                case 0: nx = x + 2; break;
                case 1: nx = x - 2; break;
                case 2: ny = y + 2; break;
                case 3: ny = y - 2; break;
            }

            if (nx >= 0 && ny >= 0 && nx < width && ny < height && maze[nx, ny] == 0)
            {
                maze[(x + nx) / 2, (y + ny) / 2] = 1;
                DFS(nx, ny);
            }
        }
    }
*/
    void CreateGoal(int id, int x, int y, Color color)
    {
        Vector3 centerOffset = new Vector3(width / 2f, 0, height / 2f);
        Vector3 pos = mazeParent.position + new Vector3(x, 0.5f, y) - centerOffset;

        GameObject g = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        g.transform.SetParent(mazeParent);
        g.transform.position = pos;
        g.name = "Goal_" + id;
        g.GetComponent<Renderer>().material.color = color;

        Collider col = g.GetComponent<Collider>();
        if (col != null) col.isTrigger = true;
    }

    void CreatePlayer(int x, int y, Vector3 centerOffset)
    {
        Vector3 pos = mazeParent.position + new Vector3(x, 0.5f, y) - centerOffset;

        GameObject p = Instantiate(playerPrefab, pos, Quaternion.identity);
        p.name = "MazePlayer";
        p.transform.SetParent(mazeParent);

        MazePlayer mp = p.GetComponent<MazePlayer>();
        if (mp != null)
        {
            mp.mazeCamera = mazeCamera;
            mp.mainCamera = mainCamera;
            mp.mazeActivator = this;
        }
    }

    void SwitchToMazeCamera(Vector3 lookTarget)
    {
        if (mainCamera != null) mainCamera.gameObject.SetActive(false);
        if (mazeCamera != null)
        {
            mazeCamera.gameObject.SetActive(true);
            Vector3 offset = new Vector3(0, 15f, 0); // camera lùi ra sau + nâng cao
            mazeCamera.transform.position = lookTarget + offset;
            mazeCamera.transform.rotation = Quaternion.Euler(90, -90f, 0f);
        }
    }

    public void DestroyMaze()
    {
        if (mazeParent != null)
        {
            Destroy(mazeParent.gameObject);
            mazeParent = null;
        }
        ThirdPersonController.isgo = true;
        FirstPersonController.isupdate = true;
        if (mazeCamera != null) mazeCamera.gameObject.SetActive(false);
        if (mainCamera != null) mainCamera.gameObject.SetActive(true);
    }
}
