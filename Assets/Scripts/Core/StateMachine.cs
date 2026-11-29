using System;
using System.Collections.Generic;

// One state of a state machine. The machine calls Enter once, Tick every frame, and Exit once.
public interface IState
{
    void Enter();

    void Tick(float deltaTime);

    void Exit();
}

// A small state machine. Each state is an object that knows how to behave; the machine only keeps
// the current one and switches. The state keys are usually an enum.
public class StateMachine<TKey> where TKey : struct, Enum
{
    private readonly Dictionary<TKey, IState> states = new Dictionary<TKey, IState>();
    private IState currentState;

    // Raised after every change, with the old and the new key.
    public event Action<TKey, TKey> Changed;

    public TKey Current { get; private set; }

    public float TimeInState { get; private set; }

    public bool HasState => currentState != null;

    public void Add(TKey key, IState state)
    {
        states[key] = state;
    }

    public void Start(TKey key)
    {
        Current = key;
        currentState = states[key];
        TimeInState = 0f;
        currentState.Enter();
    }

    public void ChangeTo(TKey key)
    {
        if (currentState != null && EqualityComparer<TKey>.Default.Equals(key, Current))
        {
            return;
        }

        TKey old = Current;
        currentState?.Exit();
        Current = key;
        currentState = states[key];
        TimeInState = 0f;
        currentState.Enter();
        Changed?.Invoke(old, key);
    }

    public void Tick(float deltaTime)
    {
        if (currentState == null)
        {
            return;
        }

        TimeInState += deltaTime;
        currentState.Tick(deltaTime);
    }
}
