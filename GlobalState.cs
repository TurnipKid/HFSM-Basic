using UnityEngine;

public class GlobalState : BaseState
{
    public GlobalState(StateManager manager, StateContext context) : base(manager, context) //constructor for the state, we need to pass in the context of the state manager to be able to access its data and functions. The base keyword is used to call the constructor of the base class, which is the abstract class we created earlier. This allows us to initialize the context variable in the base class with the value passed in when creating an instance of this state.
    {
    } //anything placed in the global state will be evaluated last after the locomotive states and thus is a tier above it in the hierarchy. If no valid transition is found between one locomotive state and the other, the global state evaluates it again and makes the necessary transition

    public override void EnterState(StateManager manager)
    {
        throw new System.NotImplementedException();
    }

    public override bool TryHandle(out BaseState nextState)
    {
        if(context.isStunned && context.currentState != manager.stun) //guard which prevents switching to the same state twice.
        {
            nextState = manager.stun;
            return true;
        }

        nextState = null;
        return false;
    }

    public override void UpdateState(StateManager manager)
    {
        //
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
