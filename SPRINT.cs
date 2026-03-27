using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.Events;


public class SPRINT : BaseState
{
    public SPRINT(StateManager manager, StateContext context, BaseState parent) : base(manager, context, parent) //constructor for the state, we need to pass in the context of the state manager to be able to access its data and functions. The base keyword is used to call the constructor of the base class, which is the abstract class we created earlier. This allows us to initialize the context variable in the base class with the value passed in when creating an instance of this state.
    {
    }

    public override bool TryHandle(out BaseState nextState)
    {
        if (context.toMoveState == PlayerController.MoveState.Walk) //ordering of checks is important and is related to the priority they are given. If we check for idle before walk, the player will never be able to transition to walk since the idle check will always be true when the player is not sprinting. This is because the player will always be in either idle or walk state when not sprinting, so if we check for idle first, it will always return true and prevent the walk check from being reached. By checking for walk first, we ensure that the player can transition to walk state when they are not sprinting, and only transition to idle state when they are not walking or sprinting.
        {
            nextState = manager.walk;
            return true;

        }
        if (context.toMoveState == PlayerController.MoveState.Idle) //make sure to always put idle transitions second as it may cause the player to get stuck if the player is already idle and tries to move or transition to any of the other child states.
        {
            nextState = manager.idle;
            return true;

        }
        nextState = null;
        return false;
    }
    public override void EnterState(StateManager manager) //The keyword override had to be included since each state will override and have separate functionality for each of these functions allowing behaviour to change between concrete states
    {
        stateEnterTime = Time.time;
        Debug.Log("CURRENTLY SPRINTING");

        /*AddTransition(manager.idle, () => context.toMoveState == PlayerController.MoveState.Idle && !context.isStunned); //need to check how to pass on broadcasts to enable this. Mayeb use a bool return to verify whther broadcast was recieved?
        AddTransition(manager.walk, () => context.toMoveState == PlayerController.MoveState.Walk && !context.isStunned); //

        AddTransition(manager.stun, () => context.isStunned); //OVERRIDES REGARDLESS OF CURRENT STATE, THERE IS NI STATE CHECK
        */
        manager.context.moveSpeed = 1000f; //change the location or hosting of the moveSpeed var to the context allowing it to be accessed by multiple states without very tight dependencies.
    }

    public override void UpdateState(StateManager manager) //references the state manager which is going to pass on data from one state to the other.
                                                           //The fact that we added abstract to each of these functions indicates that we need to redefine their functionaity in each script that references them. Abstrcat functions must also be public because they are to be refernced externally
    {

        Debug.Log("SPRINTING");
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
