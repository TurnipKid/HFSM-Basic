using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseState //abstract classes cannot be instantiated but can be inherted type wise
{
    protected StateManager manager;
    protected StateContext context;

    public BaseState parent; //refernce to parent state/s

    public float stateEnterTime;
    public float cooldownTime = 0f;

    private List<Transition> transitions = new List<Transition>() ; //stores all transitions which can occur FROM this state. A transiton here is basically an object which stores the current active state, to state to transition to and the condition for that transition to occur.
    public void Initialise(StateManager manager)
    {
        this.manager = manager; //allows for a decoupled reference to the manager without direct linking. 
        this.context = manager.context; //link it to context set in manager not itself! Otherwise you get a null refernce bug.
    }
    
    public BaseState (StateManager manager, StateContext context, BaseState parent = null)
    {
        this.manager = manager;
        this.context = context;
        this.parent = parent; //reference assigned here
    }

    public virtual bool TryHandle(out BaseState nextState) //keyword "out" here means that nextState is defined and stored before the functions returns a value
    {
        nextState = null; //very important to include as without it your leaving an edge case. If no viable transition is available and there is no state to transition to at this level, then it assigns it null rather than leaving it empty
        return false;  //parental logic: returns whether there should be an active transition currently, and returns that state on call
    }
    protected void AddTransition (BaseState targetState, System.Func<bool> condition) //adds transition rule to this state. targetState is the state to switch to. condition is the function which returns true or false, or esentially the "when" of the switch
    {
        transitions.Add(new Transition(targetState, condition)); //creates a new Transition object and adds it to the list. 
        //System.Func<bool> is a delegate or function reference that returns a bool
        //unrelated example; deadState, ()=> health <= 0 , with health <= 0 being the condition we are verifying with the function were calling which returns true or false
    }

    public virtual void Tick() //called every frame to check if we should transition
    {
        if(Time.time < stateEnterTime + cooldownTime) //if the time elapsed is less than the stateenter time plus the cooldown, we exit and return to the main block without entering the foreach loop to check for transition conditions to prevent spamming. 
        {
            return; //moving the cooldown check here rather than passing the float with the creation of a new transition object allows this to actually work as before it was neglecting the cooldown since the creation of a new object eachtime was resetting the timer.
        }
        foreach( var transition in transitions ) //for each transition in the list
        {
            if (transition.Condition()) //if the condition called returns true...
                //changed from transition.Condition() to this since we expanded the functionality using the CanTransition() function which checks if the condition is met or/and the cooldown is over before returning the bool which can be used here
            {
                //transition.MarkTrig(); //stamps the time at which it which the event was triggered
                manager.SwitchState(transition.TargetState); //switch to the targetState referenced by the Transition object.
                return;
            }
        }
    }

    protected void ClearTransitions()
    {
        transitions.Clear(); //Clears the transition list
    }
    public abstract void EnterState(StateManager manager);
    //for abstract functions, you get rid of the {} because they are meant to be placeholders for functions in the concrete states which will then define the functionality of that function. Here you are just declaring the function name, not implementing. This is the job of the child derived from the base state

    public abstract void UpdateState(StateManager manager); //references the state manager which is going to pass on data from one state to the other.
                                                            //The fact that we added abstract to each of these functions indicates that we need to redefine their functionaity in each script that references them. Abstrcat functions must also be public because they are to be refernced externally
    public virtual void ExitState(StateManager manager) //optional function that can be used if we want to have some code run when exiting a state, but it doesnt have to be included in every state. If we wanted to make it mandatory for all states to have an exit state function we would make it abstract instead of virtual and force the definition of the function in each concrete state.
    {
        //code here will run when exiting a state, but its not necessary for every state to have this functionality so we can leave it as virtual and only override it in states where we want this functionality. 
    }

    /* abstract void OnCollisionEntre()
    {

    } */

    public virtual void HandleID( StateManager manager, int id) //virtual functions can be overridden but dont necessarily have to be in other derived concrete states. They can be used as a default function that can be used by all states without the need to redefine them in each state, but they can also be overridden if a specific state needs to change the functionality of that function.
    {
        
        //no need to define functionality here unless you want a default behaviour. If we wanted it to have a definition by force in all concrete states wed use the override keyword instead of virtual and make it abstract.
        //We can put code here to define how a state would behave when the function is called without needing to redefine, however we can also ovveride this function between states if we want to modify the behaviour of this function in a specific state. 
    }

    public virtual void Enter()
    {

    }
}
