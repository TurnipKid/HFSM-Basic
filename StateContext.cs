using UnityEngine;

public class StateContext 
{
   //we can use a context state in order to centralise global variables, so that the system becomes more decoupled and things dont break if the manager is modified in some way, as currently the states depend on the manager refernce to fetch variables such as states.
    public BaseState currentState; //holds a refernce to whichever state is currently active

    public float moveSpeed;
    public PlayerController.MoveState toMoveState; //move future state to state context 

    public bool isStunned;
    public float StunDur = 3f;
}
