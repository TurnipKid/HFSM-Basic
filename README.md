*Hierarchical Finite State Machine:*

This small project focuses on developing a basic finite state machine primarily designed for character movement using a scalable and clean state management based architecture.

*Overview*

Project implements a hierarchical finite state machine (HFSM) in Unity, predominately designed to handle changes in behaviour between different movement states for a character whilst also accomodating global overrides such as a stun state when colliding with another objects
in the scene. Input handling, state logic and centralised data are all modular enabling scalability and maintainability for simple or moderately complex mechanics. 

*Key Features*

-Hierarchical state system (Child to parent transition handling)

-Event Driven Input handling

-Centralised State Management

-Shared context class for data flow

-Global override state (such as stun)



*System Architecture*

The diagram below outlines the core loops, logic, input handling, context updates, and general runtime flow of the HFSM:



<img width="2391" height="1125" alt="HFSM MAIN" src="https://github.com/user-attachments/assets/3e000350-dd07-40a8-a1d3-527dcb6c7088" />


*Flow Summary*

1) Player input is processed in **PlayerController**
2) Input Updates the **StateContext**
3) **StateManager** evaluates transition conditions every frame
4) States will attempt to handle valid transitions using the **TryHandle()** function
5) If no valid transition is found between the states, system will check for a valid condition under the parent state.
6) If a valid transition is found, transition will trigger a state change. If not, the loop repeats with the next parent until the top of the hierarchy is reached or until a valid transiton is found.

*State Hierarchy Tree*

This FSM uses a hierarchal structure in order to prioritse the order in which state changes and transitions are handled. This can be summarised in the diagram below:

<img width="632" height="513" alt="HIERARCHY drawio" src="https://github.com/user-attachments/assets/219f440d-c36a-4c09-a2dc-c2173f3d7836" />

*Hierarchy Structure*

**Locomotion Tier**

-Idle

-Walk

-Sprint

**Global Layer**

-Handles overrides such as stun

*Transition Flow*

Transitions are generally evaluated from the ground up (currentState upwards):

1) currentState attempts transition.
2) If no valid transition is found to another state at the same level --> pass to parent umbrella (Locomotion).
3) If none found again --> pass to Global umbrella.
4) Global will handle high priority transitions which interrupt locomotive states.

*Core System Componenets*

**StateManager**

-Controls active state
-Evaluates transitions per frame
-Handles safe state switching and appropriate checks

**BaseState**

-Defines shared structure and behaviour for each state

-Provides lifecycle methods including EnterState(), ExitState() and UpdateState().

-Implements TryHandle() logic.

**StateContext**

-Stores shared data and declared global variables which can be accessed by any state and other components of the system if set and intialised appropriately.

-Currently hosts currentState, moveSpeed, toMoveState and information regarding Stun duration and it's respective flag.

**PlayerController**

-Handles basic player movement

-Allows input to raise events and update context accourdingly

*Design descisions*

The production of a hierarchical FSM rather than a single tiered FSM allows for prioritisation in terms of state occupations and transitioning for a monostate system and also avoids duplicate transition logic
The presence of a basic StateContext global container also allows multiple states and components to access static and dynamic varies from a common location without having to worry about referncing so much proivded that the BaseState and StateManager initialise the statecontext and assign it appropriately and in the correct order. Thes two core features increase the HFSM's scalability and modularity for a varity of different functions outside of the example provided.

*Limitations*

While this system is solid at a small scale, it is not optimised for systems which require multiple active states at once, where the architecture here does not particularly support this and could lead to conflicting behaviour without further development to accomodate for a potential combat system, layered animations and so on. Additionally it is not designed with parallel processing in mind, hence the above. The transitions themselves are also more dependent on code based triggers rather than data based ones.

*Potential Improvements and Further Expansion*

Additional functionality that could be added to this basic structure in the future may include layering of multiple FSM's for overlapping state dependent systems such as both movement and combat, integration of Unity's animator to work in tandem with the FSM, as well as data driven transtions over hardcoded ones.


