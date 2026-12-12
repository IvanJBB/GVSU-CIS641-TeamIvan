# Software Requirements Specification (SRS)

# Overview

This Software Requirements Specification (SRS) defines the functional and non-functional requirements for **Platformer Hopper**, a 2D platforming game developed in Unity for Grand Valley State University's CIS 641 Systems Analysis and Design. Its purpose is to establish expected functionality and requirements and provide a reference for this project's final deliverable.

# Software Requirements

The sections below organize the functional and non-functional requirements for **Platformer Hopper** into two categories each, with five requirements per category (10 functional requirements and 10 non-functional requirements total).

## Functional Requirements

### Menu and Game Flow

| ID | Requirement |
| --- | --- |
| FR1 | The game shall display a main menu immediately upon launch from `MainMenu.unity`. |
| FR2 | The main menu shall provide options to start the game or exit the application. |
| FR3 | The game shall load active Level 1 gameplay when the start option is selected. |
| FR4 | The game shall display a pause menu when the designated pause key (`Tab`) is pressed during active gameplay. |
| FR5 | The game shall suspend gameplay while the pause menu is active. |

### Player Movement and Level Completion

| ID | Requirement |
| --- | --- |
| FR6 | The player character shall move left in response to left directional input (`A` or `Left Arrow`). |
| FR7 | The player character shall move right in response to right directional input (`D` or `Right Arrow`). |
| FR8 | The player character shall jump when a designated jump key (`W`, `Spacebar`, or `Up Arrow`) is pressed. |
| FR9 | The game shall track collected coins in Level 1 using a counter at the bottom of the screen and detect when all coins are collected. |
| FR10 | The game shall display a victory screen when Level 1 is completed. |

## Non-Functional Requirements

### Performance and Responsiveness

| ID | Requirement |
| --- | --- |
| NFR1 | The game shall maintain smooth gameplay without noticeable performance degradation during normal operation. |
| NFR2 | Player movement controls shall respond to user input without any substantial delay. |
| NFR3 | Jump and pause inputs shall trigger game state changes consistently without noticeable lag. |
| NFR4 | Coin collection counts and level-completion checks shall update reliably during active play. |
| NFR5 | Menus and gameplay views shall transition cleanly without freezing the application. |

### Compatibility and Usability

| ID | Requirement |
| --- | --- |
| NFR6 | The game shall run successfully on a Windows system without requiring anything additional beyond standard Unity runtime/editor support. |
| NFR7 | The project shall open and run cleanly from `unity-project/` in Unity. |
| NFR8 | The user interface (UI) shall be readable for menu navigation and gameplay coin tracking. |
| NFR9 | The user interface (UI) shall scale properly across menu views. |
| NFR10 | Controls and Level 1 progression shall remain clear to users without requiring external manuals. |

# Change Management Plan

I would introduce **Platformer Hopper** into a developer environment by requiring structured training so hesitant users and developers can use it effectively. For training, new users will receive clear setup and control documentation in `README.md` along with a brief guided walkthrough demonstrating how to launch `MainMenu.unity`, navigate menus, move (`A`/`D` or arrow keys), jump (`W`, `Spacebar`, or `Up Arrow`), pause (`Tab`), and collect all coins in Level 1. For integrating into the client's systems, the application is maintained under a clean `unity-project/` layout using standard Unity assets and scenes so engineers can open and run the project reliably alongside their existing development tools without custom local configuration. For resolving hidden issues such as any bugs, usability problems, or conflicts reported during development/deployment, issues will be documented with reproduction steps, prioritized by severity, and resolved through tracked updates pushed to the GitHub repository.

# Traceability Links

The tables below map your uploaded diagrams in `docs/` to the requirements (`TBD` marks items without a linked diagram; every listed artifact links to at least one requirement).

## Use Case Diagram Traceability

| Artifact ID | Artifact Name | Requirement ID |
| --- | --- | --- |
| UC1 | Start Game (`Use Case Diagrams.pdf`) | FR1, FR2, FR3 |
| UC2 | Movement (`Use Case Diagrams.pdf`) | FR6, FR7, NFR2 |
| UC3 | Jumping (`Use Case Diagrams.pdf`) | FR8, NFR3 |
| UC4 | Reach Goal (`Use Case Diagrams.pdf`) | FR9, FR10, NFR4, TBD |

## Class Diagram Traceability

| Artifact ID | Artifact Name | Requirement ID |
| --- | --- | --- |
| CD1 | Class & Object Diagrams (`Class & Object Diagrams.pdf`) | FR3, FR6, FR7, FR8, FR9, FR10, NFR2, NFR3, NFR4 |
| CD2 | Original Class Diagram (`Original Class Diagram.pdf`) | FR3, FR9, FR10, NFR4 |

## Activity Diagram Traceability

| Artifact ID | Artifact Name | Requirement ID |
| --- | --- | --- |
| AD1 | Level Gameplay & Goal Completion Flow (`Use Case Diagrams.pdf`) | FR3, FR6, FR7, FR8, FR9, FR10, NFR1, NFR4, NFR5, TBD |

# Software Artifacts

Links to project files and coursework artifacts in `docs/`:
- [README](../README.md)
- [Unity Project](../unity-project/)
- [Midterm SRS](srs.md)
- [CRC Card](CRC.pdf)
- [Class & Object Diagrams](Class%20%26%20Object%20Diagrams.pdf)
- [Original Class Diagram](Original%20Class%20Diagram.pdf)
- [Use Case & Activity Diagrams](Use%20Case%20Diagrams.pdf)
