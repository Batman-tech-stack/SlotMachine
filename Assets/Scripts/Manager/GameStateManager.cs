
using UnityEngine;
using System;

public class GameStateManager : MonoBehaviour
{
    public GameState CurrentState { get; private set; }

    public event Action<GameState> OnStateChanged;

    private void Awake()
    {
        CurrentState = GameState.Idle;
    }

    public bool ChangeState(GameState newState)
    {
        if (!IsValidTransition(newState))
            return false;

        CurrentState = newState;

        OnStateChanged?.Invoke(CurrentState);

        return true;
    }

    private bool IsValidTransition(GameState newState)
    {
        switch (CurrentState)
        {
            case GameState.Idle:
                return newState == GameState.Spinning;

            case GameState.Spinning:
                return newState == GameState.Evaluating;

            case GameState.Evaluating:
                return newState == GameState.Result;

            case GameState.Result:
                return newState == GameState.Idle;

            default:
                return false;
        }
    }

    public bool IsIdle()
    {
        return CurrentState == GameState.Idle;
    }
}
