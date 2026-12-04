using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.AI;
using TMPro;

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

    private bool isMovingOneTile;
    private int targetTileIndex;
    private Vector3 targetWorldPosition;
    private float stepMoveSpeed = 4f;

    void ButtonClick()
    {
        if (DiceRolled || stepsleft > 0 || isMovingOneTile) return;
        Force = new Vector3(Random.Range(-100, 100), Random.Range(100, 200), Random.Range(-100, 100));
        Torque = new Vector3(Random.Range(100, 1000), Random.Range(100, 1000), Random.Range(100, 1000));
        Dice.GetComponent<Rigidbody>().AddForce(Force * Random.Range(5, 10));
        Dice.GetComponent<Rigidbody>().AddTorque(Torque * Random.Range(5, 100));
        Dice.GetComponent<Rigidbody>().WakeUp();
        DeterministicDice.diceSleeping = false;
        DiceRolled = true;
    }

    public void CalculatePosition(int currentPostion)
    {
        newPosition = currentPosition + 1;
        currentPosition = newPosition >= maxPosition ? newPosition - maxPosition : newPosition;
    }

    public void MoveMonkey1Step()
    {
        if (ChessBoard == null || ChessBoard.Count == 0 || Monkey == null)
        {
            StopOnRouteError("Route blocked: the Monkey or grid route is missing.");
            return;
        }

        targetTileIndex = (currentPosition + 1) % ChessBoard.Count;
        currentChessBoard = ChessBoard[targetTileIndex];
        if (currentChessBoard == null)
        {
            StopOnRouteError("Route blocked: the next grid tile is missing.");
            return;
        }

        // ChessBoard is the ordered list of black-and-white route squares. Move only
        // between consecutive tile centers, so tan floor tiles can never become a target.
        Vector3 tilePosition = currentChessBoard.transform.position;
        targetWorldPosition = new Vector3(tilePosition.x, Monkey.transform.position.y, tilePosition.z);
        isMovingOneTile = true;
    }

    private void StopOnRouteError(string message)
    {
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
            stepsleft = Mathf.Max(0, stepsleft - 1);
            isMovingOneTile = false;
            if (Text != null) Text.SetText("Dice: " + DiceRoll + "  Steps left: " + stepsleft);
        }
    }

    void Start()
    {
        MonkeyAgent = Monkey.GetComponent<NavMeshAgent>();
        if (MonkeyAgent != null)
        {
            // The dice game moves the Monkey through explicit grid centers, not by free navigation.
            Rigidbody monkeyBody = Monkey.GetComponent<Rigidbody>();
            if (monkeyBody != null)
            {
                monkeyBody.isKinematic = true;
                monkeyBody.useGravity = false;
            }
            stepMoveSpeed = Mathf.Max(0.1f, MonkeyAgent.speed);
            MonkeyAgent.enabled = false;
        }

        if (Monkey != null && ChessBoard != null && ChessBoard.Count > 0)
        {
            currentPosition = ((currentPosition % ChessBoard.Count) + ChessBoard.Count) % ChessBoard.Count;
            GameObject startTile = ChessBoard[currentPosition];
            if (startTile != null)
            {
                Vector3 start = startTile.transform.position;
                Monkey.transform.position = new Vector3(start.x, Monkey.transform.position.y, start.z);
                currentChessBoard = startTile;
            }
        }
        DeterministicDice = Dice.GetComponent<DeterministicDice>();
        Button btn = Button.GetComponent<Button>();
        btn.onClick.AddListener(ButtonClick);
        Camera = Camera.main;
        if (maxPosition <= 0) maxPosition = ChessBoard.Count;
    }

    void Update()
    {
        if (DiceRolled && DeterministicDice.diceSleeping)
        {
            DiceRoll = DeterministicDice.diceRoll;
            Text.SetText("Dice Rolled: " + DiceRoll);
            DiceRolled = false;
            stepsleft = Mathf.Max(0, DiceRoll);
        }

        UpdateStepMovement();

        if (!isMovingOneTile && stepsleft > 0)
        {
            MoveMonkey1Step();
        }

        if (!DiceRolled && stepsleft == 0 && !isMovingOneTile && Input.GetMouseButtonDown(0))
        {
            Vector3 mousePosition = Input.mousePosition;
            mousePosition.z = Camera.main.nearClipPlane;
            Ray ray = Camera.main.ScreenPointToRay(mousePosition);
            RaycastHit hitData;
            if (Physics.Raycast(ray, out hitData, 1000, ~LayerMask))
            {
                Vector3 worldPosition = hitData.point;
                Force = ((Dice.transform.position - worldPosition) * -1) * Random.Range(4, 8);
                Torque = new Vector3(Random.Range(100, 1000), Random.Range(100, 1000), Random.Range(100, 1000));
                Dice.GetComponent<Rigidbody>().AddForce(Force * Random.Range(5, 10));
                Dice.GetComponent<Rigidbody>().AddTorque(Torque * Random.Range(5, 100));
                Dice.GetComponent<Rigidbody>().WakeUp();
                DeterministicDice.diceSleeping = false;
                DiceRolled = true;
            }
        }
    }
}
