using System.Collections.Generic;
using NUnit.Framework;

public class StateMachineTests
{
    private enum Mood
    {
        Calm,
        Angry,
    }

    // Writes everything that happens into a shared log.
    private class LoggingState : IState
    {
        private readonly string name;
        private readonly List<string> log;

        public LoggingState(string name, List<string> log)
        {
            this.name = name;
            this.log = log;
        }

        public void Enter()
        {
            log.Add(name + ":enter");
        }

        public void Tick(float deltaTime)
        {
            log.Add(name + ":tick");
        }

        public void Exit()
        {
            log.Add(name + ":exit");
        }
    }

    private static StateMachine<Mood> Create(List<string> log)
    {
        var machine = new StateMachine<Mood>();
        machine.Add(Mood.Calm, new LoggingState("calm", log));
        machine.Add(Mood.Angry, new LoggingState("angry", log));
        return machine;
    }

    [Test]
    public void Start_enters_the_first_state()
    {
        var log = new List<string>();
        StateMachine<Mood> machine = Create(log);

        machine.Start(Mood.Calm);

        Assert.AreEqual(Mood.Calm, machine.Current);
        CollectionAssert.AreEqual(new[] { "calm:enter" }, log);
    }

    [Test]
    public void Tick_runs_the_current_state()
    {
        var log = new List<string>();
        StateMachine<Mood> machine = Create(log);
        machine.Start(Mood.Calm);

        machine.Tick(0.5f);

        CollectionAssert.AreEqual(new[] { "calm:enter", "calm:tick" }, log);
    }

    [Test]
    public void Changing_state_exits_the_old_one_and_enters_the_new_one()
    {
        var log = new List<string>();
        StateMachine<Mood> machine = Create(log);
        machine.Start(Mood.Calm);

        machine.ChangeTo(Mood.Angry);

        CollectionAssert.AreEqual(new[] { "calm:enter", "calm:exit", "angry:enter" }, log);
        Assert.AreEqual(Mood.Angry, machine.Current);
    }

    [Test]
    public void Changing_to_the_same_state_does_nothing()
    {
        var log = new List<string>();
        StateMachine<Mood> machine = Create(log);
        machine.Start(Mood.Calm);

        machine.ChangeTo(Mood.Calm);

        CollectionAssert.AreEqual(new[] { "calm:enter" }, log);
    }

    [Test]
    public void Time_in_state_counts_up_and_resets_on_change()
    {
        StateMachine<Mood> machine = Create(new List<string>());
        machine.Start(Mood.Calm);

        machine.Tick(0.5f);
        machine.Tick(0.25f);
        Assert.AreEqual(0.75f, machine.TimeInState, 0.0001f);

        machine.ChangeTo(Mood.Angry);
        Assert.AreEqual(0f, machine.TimeInState);
    }

    [Test]
    public void The_changed_event_gives_the_old_and_the_new_state()
    {
        StateMachine<Mood> machine = Create(new List<string>());
        machine.Start(Mood.Calm);
        Mood from = Mood.Angry;
        Mood to = Mood.Angry;
        machine.Changed += (a, b) =>
        {
            from = a;
            to = b;
        };

        machine.ChangeTo(Mood.Angry);

        Assert.AreEqual(Mood.Calm, from);
        Assert.AreEqual(Mood.Angry, to);
    }

    [Test]
    public void A_machine_that_was_not_started_ignores_ticks()
    {
        StateMachine<Mood> machine = Create(new List<string>());

        Assert.DoesNotThrow(() => machine.Tick(1f));
        Assert.IsFalse(machine.HasState);
    }
}
