using UnityEngine;

public enum PlayerState { idle, walk }

public class PlayerStateMachine : MonoBehaviour
{
    public PlayerState currentState = PlayerState.idle;
    public Animator myAnim;

    void Update()
    {
        switch (currentState)
        {
            case PlayerState.idle:   HandleIdle();   break;
            case PlayerState.walk: HandleMoving(); break;
        }
    }

    void HandleIdle()
    {
        myAnim.SetFloat("speed", 0f);

        if (Input.GetAxis("Horizontal") != 0 || Input.GetAxis("Vertical") != 0)
            ChangeState(PlayerState.walk);
    }

    void HandleMoving()
    {
        Debug.Log("in walk state");
        myAnim.SetFloat("speed", 1f);

        if (Input.GetAxis("Horizontal") == 0 && Input.GetAxis("Vertical") == 0)
            ChangeState(PlayerState.idle);
    }

    void ChangeState(PlayerState newState)
    {
        currentState = newState;
    }
}
