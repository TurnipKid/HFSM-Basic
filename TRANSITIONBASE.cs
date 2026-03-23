using UnityEngine;
using System;

public class Transition
{
    public BaseState TargetState;
    public Func<bool> Condition; //Func<> are basically types of Actions or delegates which return a value. In this case each "condition" will retune true or false. These store functions 
    //Condition stores a function which returns a bool and takes no parameters

    

    public Transition (BaseState targetState, Func<bool> condition, float cooldown= 0f)
    {
        TargetState = targetState;
        Condition = condition;
        
    }

    /*public bool CanTransition() //if condition is not true, we return false, and also return false if the lastTriggered time and the cooldown are more than the untiy clock
    {
        if (!Condition())
        {
            return false;
        }

        if (UnityEngine.Time.time < lastTriggered + cooldownDur) //cannot transition if the time elapsed since the last transition is less than the cooldown plus the time it was last triggered
        {
            return false;
        }

        Debug.Log("transition check passed");
        return true;
    */

    /*public void MarkTrig()
    {
        lastTriggered = UnityEngine.Time.time; //records time of state transition or activation
        Debug.Log("logging time");
    } */
}
