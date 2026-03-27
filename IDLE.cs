using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.Events;


public class IDLE : BaseState
{
    public IDLE(StateManager manager, StateContext context, BaseState parent) : base(manager, context, parent) //constructor for the state, we need to pass in the context of the state manager to be able to access its data and functions. The base keyword is used to call the constructor of the base class, which is the abstract class we created earlier. This allows us to initialize the context variable in the base class with the value passed in when creating an instance of this state.
    {
    }
    public override bool TryHandle(out BaseState nextState)
    {
        if (context.toMoveState == PlayerController.MoveState.Walk)
        {
            nextState = manager.walk;
            return true;

        }
        if (context.toMoveState == PlayerController.MoveState.Sprint)
        {
            nextState = manager.sprint;
            return true;

        }

        nextState = null;
        return false;
    }
    public override void EnterState(StateManager manager) //The keyword override had to be included since each state will override and have separate functionality for each of these functions allowing behaviour to change between concrete states
    {
        stateEnterTime = Time.time;
        Debug.Log("CURRENTLY IDLE");
        //AddTransition(manager.walk, () => context.toMoveState == PlayerController.MoveState.Walk && !context.isStunned); //need to check how to pass on broadcasts to enable this. Mayeb use a bool return to verify whther broadcast was recieved?
                                                                                                   //AddTransition(manager.sprint, () => ); //need to check how to pass on broadcasts to enable this.

        //verify if you can have two state changes here.

        //AddTransition(manager.stun, () => context.isStunned); //OVERRIDES REGARDLESS OF CURRENT STATE, THERE IS NI STATE CHECK
    }

    public override void UpdateState(StateManager manager) //references the state manager which is going to pass on data from one state to the other.
                                                           //The fact that we added abstract to each of these functions indicates that we need to redefine their functionaity in each script that references them. Abstrcat functions must also be public because they are to be refernced externally
    {

        Debug.Log("IDLING");
    }

   

    
    public override void ExitState(StateManager manager)
    {
        ClearTransitions();
    }

    /* abstract void OnCollisionEntre()
    {

    } */

    private IEnumerator ChangeState(float delay)
    {
        yield return new WaitForSeconds(delay);

        //if (manager.currentState == state)
        //{
        //manager.SwitchState(manager.secondState);
        //}

    }
}
