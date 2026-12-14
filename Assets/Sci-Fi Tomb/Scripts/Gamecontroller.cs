using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.AI;
using TMPro;
using UnityEngine.SceneManagement;

// Replacement for the board-game Gamecontroller.cs supplied by the user.
// Route tiles in ChessBoard use tags: BuffTile, DebuffTile, or MazeTile.
public class Gamecontroller : MonoBehaviour
{
    public GameObject Monkey;
    public GameObject Dice;
    public NavMeshAgent MonkeyAgent;
    public DeterministicDice DeterministicDice;
    public Button Button;
    public TextMeshProUGUI Text;
    public List<GameObject> ChessBoard;
    public int currentPosition;
    public GameObject currentChessBoard;
    public int maxPosition;
    public int newPosition;
    public Vector3 Force;
    public Vector3 Torque;
    public int DiceRoll;
    public bool DiceRolled;
    public int stepsleft;
    public Camera Camera;
    public LayerMask LayerMask;

    [Header("Special tile panels")]
    public GameObject BuffCanvas;
    public GameObject DebuffCanvas;
    public GameObject MazeCanvas;
    public TextMeshProUGUI MazeTimerText;
    public float mazeTimeLimit = 10f;
    public PlayerMovement2D MazePlayerMovement;
    public Transform MazeStartPoint;

    [Header("Key collection and victory")]
    public GameObject WinCanvas;
    public Button RestartButton;
    public TextMeshProUGUI KeyCounterText;
    public int keysNeeded = 6;
    public float keyPickupRadius = 0.55f;
    public int keysCollected;

    private enum SpecialMode { None, Buff, Debuff, Maze }
    private SpecialMode specialMode = SpecialMode.None;
    private readonly LinkedList<int> pendingMoves = new LinkedList<int>();
    private bool isMovingOneTile;
    private int targetTileIndex;
    private int activeDirection = 1;
    private Vector3 targetWorldPosition;
    private float stepMoveSpeed = 4f;
    private float previousTimeScale = 1f;
    private float mazeTimeRemaining;
    private Vector3 mazeStartPosition;
    private Rigidbody2D mazePlayerBody;
    private bool gameWon;
    private readonly HashSet<GameObject> collectedKeyObjects = new HashSet<GameObject>();

    private void ButtonClick()
    {
        if (specialMode != SpecialMode.None || DiceRolled || pendingMoves.Count > 0 || isMovingOneTile)
            return;

        ThrowDice();
    }

    private void ThrowDice()
    {
        if (Dice == null || DeterministicDice == null)
        {
            Debug.LogError("Gamecontroller: assign Dice and DeterministicDice in the Inspector.");
            return;
        }

        Rigidbody diceBody = Dice.GetComponent<Rigidbody>();
        if (diceBody == null)
        {
            Debug.LogError("Gamecontroller: Dice needs a Rigidbody.");
            return;
        }

        Force = new Vector3(Random.Range(-100, 100), Random.Range(100, 200), Random.Range(-100, 100));
        Torque = new Vector3(Random.Range(100, 1000), Random.Range(100, 1000), Random.Range(100, 1000));
        diceBody.AddForce(Force * Random.Range(5, 10));
        diceBody.AddTorque(Torque * Random.Range(5, 100));
        diceBody.WakeUp();
        DeterministicDice.diceSleeping = false;
        DiceRolled = true;
    }

    public void CalculatePosition(int currentPostion)
    {
        int routeLength = ChessBoard == null ? 0 : ChessBoard.Count;
        if (routeLength == 0) return;
        currentPosition = (currentPosition + 1) % routeLength;
        newPosition = currentPosition;
    }

    public void MoveMonkey1Step()
    {
        if (pendingMoves.Count == 0 || isMovingOneTile) return;
        if (ChessBoard == null || ChessBoard.Count == 0 || Monkey == null)
        {
            StopOnRouteError("Route blocked: the Monkey or ChessBoard route is missing.");
            return;
        }

        activeDirection = pendingMoves.First.Value;
        targetTileIndex = (currentPosition + activeDirection + ChessBoard.Count) % ChessBoard.Count;
        currentChessBoard = ChessBoard[targetTileIndex];
        if (currentChessBoard == null)
        {
            StopOnRouteError("Route blocked: the next grid tile is missing.");
            return;
        }

        Vector3 tilePosition = currentChessBoard.transform.position;
        targetWorldPosition = new Vector3(tilePosition.x, Monkey.transform.position.y, tilePosition.z);
        isMovingOneTile = true;
    }

    private void StopOnRouteError(string message)
    {
        pendingMoves.Clear();
        stepsleft = 0;
        isMovingOneTile = false;
        if (Text != null) Text.SetText(message);
        Debug.LogError(message);
    }

    private void UpdateStepMovement()
    {
        if (!isMovingOneTile || Monkey == null) return;

        Monkey.transform.position = Vector3.MoveTowards(
            Monkey.transform.position,
            targetWorldPosition,
            stepMoveSpeed * Time.deltaTime);

        if ((Monkey.transform.position - targetWorldPosition).sqrMagnitude <= 0.0001f)
        {
            Monkey.transform.position = targetWorldPosition;
            currentPosition = targetTileIndex;
            if (pendingMoves.Count > 0) pendingMoves.RemoveFirst();
            stepsleft = pendingMoves.Count;
            isMovingOneTile = false;

            if (Text != null) Text.SetText("Dice: " + DiceRoll + "  Steps left: " + stepsleft);
            // Ignore special tiles passed during this roll. Only check the final tile.
            if (pendingMoves.Count == 0)
            {
                CollectKeysAtCurrentTile();
                if (!gameWon)
                    HandleSpecialTile(currentChessBoard);
            }
        }
    }

    private GameObject FindTaggedKey(Transform item)
    {
        while (item != null)
        {
            if (item.CompareTag("key"))
                return item.gameObject;
            item = item.parent;
        }
        return null;
    }

    private void CollectKeysAtCurrentTile()
    {
        if (Monkey == null) return;

        Collider[] nearbyColliders = Physics.OverlapSphere(
            Monkey.transform.position,
            keyPickupRadius,
            ~0,
            QueryTriggerInteraction.Collide);

        foreach (Collider nearbyCollider in nearbyColliders)
        {
            GameObject keyObject = FindTaggedKey(nearbyCollider.transform);
            if (keyObject == null || !collectedKeyObjects.Add(keyObject))
                continue;

            keyObject.SetActive(false);
            keysCollected++;
            if (KeyCounterText != null)
                KeyCounterText.SetText("Keys: " + keysCollected + "/" + keysNeeded);
        }

        if (keysCollected >= keysNeeded)
            ShowWinCanvas();
    }

    private void ShowWinCanvas()
    {
        if (WinCanvas == null)
        {
            Debug.LogError("Assign WinCanvas in the Gamecontroller Inspector.");
            return;
        }

        gameWon = true;
        pendingMoves.Clear();
        stepsleft = 0;
        isMovingOneTile = false;
        WinCanvas.SetActive(true);
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void HandleSpecialTile(GameObject tile)
    {
        if (tile == null || specialMode != SpecialMode.None) return;

        switch (tile.tag)
        {
            case "BuffTile":
                OpenStepPanel(BuffCanvas, SpecialMode.Buff);
                break;
            case "DebuffTile":
                OpenStepPanel(DebuffCanvas, SpecialMode.Debuff);
                break;
            case "MazeTile":
                StartMazeChallenge();
                break;
            case "teleport":
                TeleportMonkeyToRandomFloor();
                break;
        }
    }

    private void TeleportMonkeyToRandomFloor()
    {
        if (Monkey == null || ChessBoard == null || ChessBoard.Count == 0)
            return;

        List<int> destinations = new List<int>();

        // Select another teleport tile from the route, excluding the current tile.
        for (int i = 0; i < ChessBoard.Count; i++)
        {
            if (i != currentPosition &&
                ChessBoard[i] != null &&
                ChessBoard[i].CompareTag("teleport"))
            {
                destinations.Add(i);
            }
        }

        if (destinations.Count == 0)
        {
            Debug.LogWarning("No other ChessBoard tile tagged 'teleport' was found.");
            return;
        }

        int destinationIndex = destinations[Random.Range(0, destinations.Count)];
        GameObject destination = ChessBoard[destinationIndex];
        Vector3 destinationPosition = destination.transform.position;

        Monkey.transform.position = new Vector3(
            destinationPosition.x,
            Monkey.transform.position.y,
            destinationPosition.z);

        currentPosition = destinationIndex;
        currentChessBoard = destination;

        if (Text != null)
            Text.SetText("Teleported!");
    }

    private void OpenStepPanel(GameObject panel, SpecialMode mode)
    {
        if (panel == null)
        {
            Debug.LogError("Assign the matching BuffCanvas or DebuffCanvas in Gamecontroller.");
            return;
        }

        specialMode = mode;
        previousTimeScale = Time.timeScale;
        panel.SetActive(true);
        Time.timeScale = 0f;
    }

    private void CloseStepPanel()
    {
        if (specialMode == SpecialMode.Buff)
        {
            if (BuffCanvas != null) BuffCanvas.SetActive(false);
            specialMode = SpecialMode.None;
            Time.timeScale = previousTimeScale;
            PrependMoves(1, 2);
        }
        else if (specialMode == SpecialMode.Debuff)
        {
            if (DebuffCanvas != null) DebuffCanvas.SetActive(false);
            specialMode = SpecialMode.None;
            Time.timeScale = previousTimeScale;
            PrependMoves(-1, 2);
        }
    }

    private void StartMazeChallenge()
    {
        if (MazeCanvas == null || MazePlayerMovement == null)
        {
            Debug.LogError("Assign MazeCanvas and MazePlayerMovement in Gamecontroller.");
            return;
        }

        PrepareMazeLayoutForWebGL();

        specialMode = SpecialMode.Maze;
        mazeTimeRemaining = mazeTimeLimit;

        if (MazeStartPoint != null)
        {
            mazeStartPosition = MazeStartPoint.position;
            MazePlayerMovement.transform.position = mazeStartPosition;
            mazePlayerBody = MazePlayerMovement.GetComponent<Rigidbody2D>();
            if (mazePlayerBody != null)
                mazePlayerBody.position = new Vector2(mazeStartPosition.x, mazeStartPosition.y);
        }

        MazeCanvas.SetActive(true);
        MazePlayerMovement.enabled = true;
        UpdateMazeTimerText();
    }

    // Keep screen-space maze UI consistent with the 16:9 WebGL reference size.
    private void PrepareMazeLayoutForWebGL()
    {
        Canvas canvas = MazeCanvas.GetComponentInParent<Canvas>(true);
        if (canvas != null && canvas.rootCanvas.renderMode != RenderMode.WorldSpace)
        {
            Canvas rootCanvas = canvas.rootCanvas;
            CanvasScaler scaler = rootCanvas.GetComponent<CanvasScaler>();
            if (scaler == null)
                scaler = rootCanvas.gameObject.AddComponent<CanvasScaler>();

            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
        }
    }

    private void UpdateMazeTimer()
    {
        mazeTimeRemaining -= Time.unscaledDeltaTime;
        UpdateMazeTimerText();
        if (mazeTimeRemaining <= 0f)
            FinishMazeChallenge(false);
    }

    private void UpdateMazeTimerText()
    {
        if (MazeTimerText != null)
            MazeTimerText.SetText("Time: " + Mathf.Max(0f, mazeTimeRemaining).ToString("F1"));
    }

    // Called by MazeGoal when the 2D player reaches the exit.
    public void MazeSucceeded()
    {
        FinishMazeChallenge(true);
    }

    private void FinishMazeChallenge(bool succeeded)
    {
        if (specialMode != SpecialMode.Maze) return;

        specialMode = SpecialMode.None;
        if (MazePlayerMovement != null) MazePlayerMovement.enabled = false;
        if (MazeCanvas != null) MazeCanvas.SetActive(false);

        // Win: forward 3 spaces. Timeout: backward 3 spaces.
        PrependMoves(succeeded ? 1 : -1, 3);
        if (Text != null)
            Text.SetText(succeeded ? "Maze cleared! Move forward 3." : "Time's up! Move back 3.");
    }

    private void PrependMoves(int direction, int count)
    {
        for (int i = 0; i < count; i++)
            pendingMoves.AddFirst(direction);
        stepsleft = pendingMoves.Count;
    }

    private void AppendMoves(int direction, int count)
    {
        for (int i = 0; i < count; i++)
            pendingMoves.AddLast(direction);
        stepsleft = pendingMoves.Count;
    }

    private void Start()
    {
        if (Monkey != null)
        {
            MonkeyAgent = Monkey.GetComponent<NavMeshAgent>();
            if (MonkeyAgent != null)
            {
                Rigidbody monkeyBody = Monkey.GetComponent<Rigidbody>();
                if (monkeyBody != null)
                {
                    monkeyBody.isKinematic = true;
                    monkeyBody.useGravity = false;
                }
                stepMoveSpeed = Mathf.Max(0.1f, MonkeyAgent.speed);
                MonkeyAgent.enabled = false;
            }
        }

        if (ChessBoard != null && ChessBoard.Count > 0 && Monkey != null)
        {
            currentPosition = ((currentPosition % ChessBoard.Count) + ChessBoard.Count) % ChessBoard.Count;
            GameObject startTile = ChessBoard[currentPosition];
            if (startTile != null)
            {
                Vector3 start = startTile.transform.position;
                Monkey.transform.position = new Vector3(start.x, Monkey.transform.position.y, start.z);
                currentChessBoard = startTile;
            }
            if (maxPosition <= 0) maxPosition = ChessBoard.Count;
        }

        if (Dice != null) DeterministicDice = Dice.GetComponent<DeterministicDice>();
        if (Button != null) Button.onClick.AddListener(ButtonClick);
        Camera = Camera.main;

        if (BuffCanvas != null) BuffCanvas.SetActive(false);
        if (DebuffCanvas != null) DebuffCanvas.SetActive(false);
        if (MazeCanvas != null) MazeCanvas.SetActive(false);
        if (WinCanvas != null) WinCanvas.SetActive(false);
        if (RestartButton != null) RestartButton.onClick.AddListener(RestartGame);
        if (KeyCounterText != null) KeyCounterText.SetText("Keys: " + keysCollected + "/" + keysNeeded);

        if (MazePlayerMovement == null && MazeCanvas != null)
            MazePlayerMovement = MazeCanvas.GetComponentInChildren<PlayerMovement2D>(true);
        if (MazePlayerMovement != null)
        {
            mazePlayerBody = MazePlayerMovement.GetComponent<Rigidbody2D>();
            mazeStartPosition = MazeStartPoint != null ? MazeStartPoint.position : MazePlayerMovement.transform.position;
            MazePlayerMovement.enabled = false;
        }
    }

    private void Update()
    {
        if (gameWon) return;

        if (specialMode == SpecialMode.Buff || specialMode == SpecialMode.Debuff)
        {
            if (Input.GetKeyDown(KeyCode.Escape)) CloseStepPanel();
            return;
        }

        if (specialMode == SpecialMode.Maze)
        {
            UpdateMazeTimer();
            return;
        }

        if (DiceRolled && DeterministicDice != null && DeterministicDice.diceSleeping)
        {
            DiceRoll = DeterministicDice.diceRoll;
            DiceRolled = false;
            AppendMoves(1, Mathf.Max(0, DiceRoll));
            if (Text != null) Text.SetText("Dice Rolled: " + DiceRoll);
        }

        UpdateStepMovement();
        if (specialMode != SpecialMode.None) return;

        if (!isMovingOneTile && pendingMoves.Count > 0)
            MoveMonkey1Step();

        if (!DiceRolled && pendingMoves.Count == 0 && !isMovingOneTile &&
            Input.GetMouseButtonDown(0) && Camera != null && Dice != null)
        {
            Vector3 mousePosition = Input.mousePosition;
            mousePosition.z = Camera.nearClipPlane;
            Ray ray = Camera.ScreenPointToRay(mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hitData, 1000, ~LayerMask))
            {
                Vector3 worldPosition = hitData.point;
                Force = ((Dice.transform.position - worldPosition) * -1) * Random.Range(4, 8);
                Torque = new Vector3(Random.Range(100, 1000), Random.Range(100, 1000), Random.Range(100, 1000));
                Rigidbody diceBody = Dice.GetComponent<Rigidbody>();
                if (diceBody != null && DeterministicDice != null)
                {
                    diceBody.AddForce(Force * Random.Range(5, 10));
                    diceBody.AddTorque(Torque * Random.Range(5, 100));
                    diceBody.WakeUp();
                    DeterministicDice.diceSleeping = false;
                    DiceRolled = true;
                }
            }
        }
    }
}
