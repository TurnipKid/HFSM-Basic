using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.Events;
using Unity.VisualScripting;


public class STUN : BaseState
{
    public STUN(StateManager manager, StateContext context, BaseState parent) : base(manager, context, parent) //constructor for the state, we need to pass in the context of the state manager to be able to access its data and functions. The base keyword is used to call the constructor of the base class, which is the abstract class we created earlier. This allows us to initialize the context variable in the base class with the value passed in when creating an instance of this state.
    {
    }

    public override bool TryHandle(out BaseState nextState)
    {
        if (context.toMoveState == PlayerController.MoveState.Walk && !context.isStunned)
        {
            nextState = manager.walk;
            return true;

        }
        if (context.toMoveState == PlayerController.MoveState.Sprint &&!context.isStunned)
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

        context.moveSpeed = 0f;
        manager.StartCoroutine(manager.StunTimer()); //VERY IMPORTANT: WHEN CALLING COROUTINES FROM A NON MONOBEHAVIOUR SCRIPT WE NEED TO REFERNCE THE HOST FRO THE COROUTINE DEFINITION TWICE, ONCE WHEN REFERENCING THE STARTCOROUTINE() AND TWICE WHEN ACTUALLY REDEFINING THE COROUTINE NAME SINCE IT IS NOT HOSTED INSIDE THE STATE.
      

        Debug.Log("STUNNING");

        /*AddTransition(manager.idle, ()=> !context.isStunned && context.toMoveState ==PlayerController.MoveState.Idle); //transitions out of the stunned state are required otherwise theyll get stuck in 2 states, where the bool flag passed to allow a state transition but never really exits the previous, so these need to be properly defined
        AddTransition(manager.walk, () => !context.isStunned && context.toMoveState == PlayerController.MoveState.Walk);
        AddTransition(manager.sprint, () => !context.isStunned && context.toMoveState == PlayerController.MoveState.Sprint);
        //AddTransition(manager.walk, () => context.toMoveState == PlayerController.MoveState.Walk); //need to check how to pass on broadcasts to enable this. Mayeb use a bool return to verify whther broadcast was recieved?
        //AddTransition(manager.sprint, () => ); //need to check how to pass on broadcasts to enable this.
        */
        //verify if you can have two state changes here.

    }

    public override void UpdateState(StateManager manager) //references the state manager which is going to pass on data from one state to the other.
                                                           //The fact that we added abstract to each of these functions indicates that we need to redefine their functionaity in each script that references them. Abstrcat functions must also be public because they are to be refernced externally
    {

        Debug.Log("STUNNED");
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
