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
    private int pathRequestFrame;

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
        if (ChessBoard == null || ChessBoard.Count == 0 || MonkeyAgent == null || !MonkeyAgent.isOnNavMesh)
        {
            StopOnRouteError("猴子不在 NavMesh 上，无法移动。");
            return;
        }

        targetTileIndex = (currentPosition + 1) % ChessBoard.Count;
        currentChessBoard = ChessBoard[targetTileIndex];
        if (currentChessBoard == null || !MonkeyAgent.SetDestination(currentChessBoard.transform.position))
        {
            StopOnRouteError("无法设置下一格的移动目标。");
            return;
        }

        pathRequestFrame = Time.frameCount;
        isMovingOneTile = true;
    }

    private void StopOnRouteError(string message)
    {
        stepsleft = 0;
        isMovingOneTile = false;
        if (MonkeyAgent != null && MonkeyAgent.isOnNavMesh) MonkeyAgent.ResetPath();
        if (Text != null) Text.SetText(message);
        Debug.LogError(message);
    }

    private void UpdateStepMovement()
    {
        if (!isMovingOneTile || MonkeyAgent == null) return;
        if (Time.frameCount <= pathRequestFrame || MonkeyAgent.pathPending) return;

        if (MonkeyAgent.remainingDistance <= Mathf.Max(MonkeyAgent.stoppingDistance + 0.1f, 0.15f)
            && MonkeyAgent.velocity.sqrMagnitude <= 0.04f)
        {
            currentPosition = targetTileIndex;
            stepsleft = Mathf.Max(0, stepsleft - 1);
            isMovingOneTile = false;
            if (Text != null) Text.SetText("骰子: " + DiceRoll + "  剩余步数: " + stepsleft);
            return;
        }

        if (!MonkeyAgent.hasPath || MonkeyAgent.pathStatus != NavMeshPathStatus.PathComplete)
        {
            StopOnRouteError("路线有缺口：第 " + currentPosition + " 格无法连到第 " + targetTileIndex + " 格。");
        }
    }

    void Start()
    {
        MonkeyAgent = Monkey.GetComponent<NavMeshAgent>();
        MonkeyAgent.autoBraking = true;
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
