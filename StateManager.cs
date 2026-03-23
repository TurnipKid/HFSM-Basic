using System.Collections;
using Unity.IO.LowLevel.Unsafe;
using Unity.VisualScripting;
using UnityEngine;

public class StateManager : MonoBehaviour
{
    /*public BaseState currentState; //holds a refernce to whichever state is currently active
    public StateA firstState = new StateA();
    public StateB secondState = new StateB(); //instantiates a single instance of each event listed, each with their own type of state */
   
    public StateContext context { get; private set; } //get setters are used to fetch the state context and then assign it locally as "context", in this case, privately.
    public static StateManager Instance { get; private set; }

    public StateA firstState;
    public StateB secondState; //Dont't centralise state refernces !
                                              //dunno whats up here tb
    public IDLE idle;
    public WALK walk; //declare all states first here
    public SPRINT sprint;
    public STUN stun;

    public bool isWalking = false;
    public bool isSprinting = false;
    public bool isIdle = true;

    public LocomotionState locomotionState;
    public GlobalState globalState; 
    private void Awake()
    {
        //declaration order is very important!
        context = new StateContext(); //context has to be declared first or youll end up with a bunch of null references for anything that attempts to access it beforehand
        
        globalState = new GlobalState(this, context);
        locomotionState = new LocomotionState(this, context);
        idle = new IDLE(this, context, locomotionState);
        walk = new WALK(this, context, locomotionState);
        sprint = new SPRINT(this, context, locomotionState);
        stun = new STUN(this, context, locomotionState);
        firstState = new StateA(this, context, locomotionState);
        secondState = new StateB(this, context, locomotionState);

        //Then initialise
        globalState.Initialise(this);
        locomotionState.Initialise(this);
        firstState.Initialise(this);
        secondState.Initialise(this);
        idle.Initialise(this);
        walk.Initialise(this);
        sprint.Initialise(this);
        stun.Initialise(this);


        if (Instance != null && Instance!= this)
        {
            Destroy(gameObject);
            return;

        }

        Instance = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        context.currentState = idle; //referncing works here because each concrete state inherits the type of the initial abstract state "BaseState" and thus we can assign it.

        context.currentState.EnterState(this); //enters the inital state whilst including any data passed by the context which is the state manager, which needs the context to be passed in as a parameter anyways.
    }

    // Update is called once per frame
    void Update()
    {
        context.currentState.UpdateState(this); //updates the state with the data provided by the context or manager
        //Runs the UpdateState() from the corresponding function in the current state, passing on the data of the manager and reiterates each frame
        context.currentState.Tick(); //calls tick each frame to verify if transition conditions have been met

        if (context == null)
        {
            Debug.LogWarning("CONTEXT NULL ON UPDATE");
        }

        BaseState checkingState = context.currentState;
        while (checkingState != null) //if currentstate is not null, we check if the TryHandle() function returns true, meaning that a viable transition on the child level exists...
        {
            if(checkingState.TryHandle(out BaseState next))
            {
                SwitchState(next); //switch to that state at the same level and return to main block. If not, we move up the hierarchy to the childs parent and check if nextState is assigned at the parent level, and so on and so forth until we either find a viable transition or we reach the top of the hierarchy where there are no more parents to check.
                return;

            }
            checkingState = checkingState.parent; //moves up hierarchy by accessing the parent of the currently active state/s
        }

    }

    public void SwitchState(BaseState state)
    {
         //switches the current state to the new state, allowing the data from the context to be passed on to the new state. This is important for when we want to transition to a new state and we want that state to have access to the data stored in the context manager, which is the state manager in this case. By switching the current state to the new state, we allow that new state to access the data stored in the context manager and use it for its own functionality.
        if (state == context.currentState)
        {
            return;
        }
        state.ExitState(this); //allows states to exit cleanly before transtioning to the enxt state 
        context.currentState = state;
        state.EnterState(this);

    }

    /*public void IsWalk() //these wrapper functions can probably be done much better because as they stand rn they arent very scalable and are prone to overlapping states being true at the same time
    {
        if (!isWalking) { isWalking = true; }//might need to modify this later because we have nothing returning it to false right now

        isIdle = false;
        isSprinting = false;

        // if (isWalking) { isWalking=false;  }
    }

    public void Idle()
    {
        if(isWalking) { isWalking = false;  }
        else if(isSprinting) { isSprinting = false; }

        isIdle = true;
    }

    public void isSprint()
    {
        if (isWalking) { isWalking = false; }
        else if (!isSprinting) { isSprinting = true; }

        isIdle = false ;
    } */

    public void SetIdle()
    {
        context.toMoveState = PlayerController.MoveState.Idle; //the state we want to move to next is stored in the context. When the event is raised and we want to assign a function, we call this instead so it is stored globally and we avoid needing to use flags to verify conditions
    }

    public void SetWalk()
    {
        context.toMoveState = PlayerController.MoveState.Walk;
    }

    public void SetSprint()
    {
        context.toMoveState = PlayerController.MoveState.Sprint;
    }

    public void Stun()
    {
        context.isStunned = true;
    }

    public IEnumerator StunTimer()
    {

        yield return new WaitForSeconds(context.StunDur);
        context.isStunned = false;
        context.moveSpeed = 250f;
    }
    public void IDCheck(int id)
    {
        context.currentState.HandleID(this, id); //IMPORTANT!! This is how we delegate the event handling to the states rather than the manager. By calling HandleID() and passing the data from the context manager, we prompt state A to check the ID
        
    }
    //preferably we want to keep transition conditions in the states themselves rather than in the manager. The manager should just be responsible for holding the current state, delegating events to it and execute state changes.
    //otherwise in more complex interactions the manager explodes with if statements and becomes a nightmare to maintain. 

    
}
