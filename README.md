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






