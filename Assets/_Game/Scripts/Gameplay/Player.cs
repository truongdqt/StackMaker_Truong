using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


public enum Move { Forward, Backward, Left, Right, None }
public class Player : MonoBehaviour
{
    public LayerMask layerBrick;
    public float speed = 20;

    public Transform playerBrickPrefab;
    public Transform brickHolder;
    public Transform playerSkin;

    private Vector3 mDown, mUp;
    private bool isMoving;
    private Vector3 moveNextPoint;

   // public GameObject brickPrefab;
    private List<Transform> playerBricks = new List<Transform>();

    // Start is called before the first frame update
    void Start()
    {
        OnInit();

    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.Instance.IsState(GameState.Gameplay) && !isMoving)
        {
            if (Input.GetMouseButtonDown(0))
            {
                mDown = Input.mousePosition;
            }

            if (Input.GetMouseButtonUp(0))
            {
                mUp = Input.mousePosition;
                Move move = GetMove(mDown, mUp);
                if(move != Move.None)
                {

                    moveNextPoint = GetNextPoint(move);
                    isMoving = true;
                }
            }
        }
        else if (isMoving)
        {
            if (Vector3.Distance(transform.position, moveNextPoint) < 0.01f)
            {
                isMoving = false;
                
            }
            transform.position = Vector3.MoveTowards(transform.position, moveNextPoint, Time.deltaTime * speed);
        }

    }

    public void OnInit()
    {
        isMoving = false;

        ClearBrick();
        playerSkin.localPosition = Vector3.zero;
    }

    private Move GetMove(Vector3 mUp, Vector3 mDown)
    {
        Move move = Move.None;
        float deltaX = mUp.x - mDown.x;
        float deltaY = mUp.y - mDown.y;

        if(Vector3.Distance(mDown, mUp) <100)
        {
            move = Move.None ;
        }
        else
        {
            if(Mathf.Abs(deltaY) > Mathf.Abs(deltaX))
            {
                if( deltaY > 0)
                    move = Move.Backward ;
                else
                    move = Move.Forward ;
            }
            else
            {
                if (deltaX > 0)
                    move = Move.Left;
                else
                    move = Move.Right;
            }   
        }
        return move;
    }

    private Vector3 GetNextPoint(Move move)
    {
        RaycastHit hit;
        Vector3 nextPoint = transform.position;
        Vector3 mov = Vector3.zero;

        switch (move)
        {
            case Move.Forward:
                mov = Vector3.forward;
                break;

            case Move.Backward:
                mov = Vector3.back;
                break;

            case Move.Left:
                mov = Vector3.left;
                break;

            case Move.Right:
                mov = Vector3.right;
                break;

            case Move.None:
                break;
            default:
                break;
        }

        for (int i = 1; i < 100; i++)
        {
            if (Physics.Raycast(transform.position + mov * i + Vector3.up * 2, Vector3.down, out hit, 10f, layerBrick)) 
            { 
                nextPoint = hit.collider.transform.position; 
            } 
            else 
            { 
                break; 
            }
        }
        return nextPoint;

    }

    public void AddBrick()
    {
        int index = playerBricks.Count;

        Transform playerBrick = Instantiate(playerBrickPrefab, brickHolder);
        playerBrick.localPosition = Vector3.down + index * 0.25f * Vector3.up;
        playerBricks.Add(playerBrick);
        playerSkin.localPosition = playerSkin.localPosition + Vector3.up * 0.25f;
    }

    public void RemoveBrick()
    {
        int index = playerBricks.Count - 1;

        if( index >= 0 )
        {
            Transform playerBrick = playerBricks[index];
            playerBricks.RemoveAt(index);
            Destroy(playerBrick.gameObject);
            playerSkin.localPosition = playerSkin.localPosition - Vector3.up * 0.25f;
        }
        else
        {
            isMoving = false;
            GameManager.Instance.ChangeState(GameState.MainMenu);
            LevelManager.Instance.RetryLevel();
        }
    }

    public void ClearBrick()
    {
        for(int i = 0; i < playerBricks.Count; i++)
        {
            Destroy(playerBricks[i].gameObject);
        }
        playerBricks.Clear();
    }
}
