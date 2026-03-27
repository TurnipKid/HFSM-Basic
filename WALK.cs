using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.Events;
using System.Runtime.InteropServices.WindowsRuntime;


public class WALK : BaseState
{
    public WALK(StateManager manager, StateContext context, BaseState parent) : base(manager,context, parent) //constructor for the state, we need to pass in the context of the state manager to be able to access its data and functions. The base keyword is used to call the constructor of the base class, which is the abstract class we created earlier. This allows us to initialize the context variable in the base class with the value passed in when creating an instance of this state.
    {
    }

    public override bool TryHandle(out BaseState nextState)
    {
        if(context.toMoveState == PlayerController.MoveState.Sprint)
        {
            nextState = manager.sprint;
            return true;

        }
        if (context.toMoveState == PlayerController.MoveState.Idle)
        {
            nextState = manager.idle;
            return true;

        } //verify if this actually needs to be here.
        nextState = null;
        return false;
    }
    public override void EnterState(StateManager manager) //The keyword override had to be included since each state will override and have separate functionality for each of these functions allowing behaviour to change between concrete states
    {
        stateEnterTime = Time.time;
        Debug.Log("CURRENTLY WALKING");

        /*AddTransition(manager.idle, () => context.toMoveState == PlayerController.MoveState.Idle && !context.isStunned); //need to check how to pass on broadcasts to enable this. Mayeb use a bool return to verify whther broadcast was recieved?
        //we verify if the state we want to switch to matches the idle state, which will only be true if the wrapper function is called when the event is detected 
        AddTransition(manager.sprint, () => context.toMoveState == PlayerController.MoveState.Sprint && !context.isStunned); //need to check how to pass on broadcasts to enable this. Mayeb use a bool return to verify whther broadcast was recieved?
        //transition guards added. If we just set the moveSpeed to 0, the states are still changing when recieving input. By changing the transition conditions to check the flag as well will prevent the states from changing while stunned. 
        AddTransition(manager.stun, () => context.isStunned); //OVERRIDES REGARDLESS OF CURRENT STATE, THERE IS NI STATE CHECK
        */
        manager.context.moveSpeed = 250f;

    }

    public override void UpdateState(StateManager manager) //references the state manager which is going to pass on data from one state to the other.
                                                           //The fact that we added abstract to each of these functions indicates that we need to redefine their functionaity in each script that references them. Abstrcat functions must also be public because they are to be refernced externally
    {

        Debug.Log("WALKING");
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
