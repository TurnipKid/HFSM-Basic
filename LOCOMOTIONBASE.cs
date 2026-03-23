using UnityEngine;

public class LocomotionState : BaseState
{
    public LocomotionState(StateManager manager, StateContext context, BaseState parent = null) : base(manager, context)
    {
    }

    public override bool TryHandle(out BaseState nextState)
    {
        if (context.isStunned)
        {
            nextState = manager.stun;
            return true;
        }
        nextState = null;
        return false;
    }

    public override void EnterState(StateManager manager)
    {
        
    }

    public override void ExitState(StateManager manager) {

    }

    public override void UpdateState(StateManager manager) {

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
