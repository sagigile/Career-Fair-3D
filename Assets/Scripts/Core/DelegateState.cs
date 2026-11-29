using System;

// A state built from three methods, so a MonoBehaviour can make its states without a class for each.
public class DelegateState : IState
{
    private readonly Action enter;
    private readonly Action<float> tick;
    private readonly Action exit;

    public DelegateState(Action enter, Action<float> tick, Action exit = null)
    {
        this.enter = enter;
        this.tick = tick;
        this.exit = exit;
    }

    public void Enter()
    {
        enter?.Invoke();
    }

    public void Tick(float deltaTime)
    {
        tick?.Invoke(deltaTime);
    }

    public void Exit()
    {
        exit?.Invoke();
    }
}
