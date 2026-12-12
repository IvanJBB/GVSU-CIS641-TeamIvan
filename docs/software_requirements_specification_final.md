# Final Software Requirements Specification (SRS) — Platformer Hopper

## Overview
This Software Requirements Specification (SRS) defines the functional and non-functional requirements for **Platformer Hopper**, a 2D platforming game developed in Unity for Grand Valley State University's CIS 641 (Systems Analysis and Design). This document serves as a reference for the project's implemented functionality and requirements as of final submission.

## Functional Requirements

### Main Menu
- **FR1:** The game shall display a main menu immediately upon launch.
- **FR2:** The main menu shall provide options to start the game or exit the application.

### Player Movement
- **FR3:** The player character shall move left and right in response to directional inputs.
- **FR4:** The player character shall jump when the designated jump key is pressed.

### Pause Menu
- **FR5:** The game shall display a pause menu when TAB is pressed during active gameplay.
- **FR6:** The game shall suspend gameplay while the pause menu is active.

### Goal Completion
- **FR7:** The game shall detect when the player has collected all gold coins
- **FR8:** The game shall display a victory/completion screen when a level is completed.

## Non-Functional Requirements

### Performance
- **NFR1:** The game shall maintain smooth gameplay without noticeable performance degradation during normal operation.

### Responsiveness
- **NFR2:** Player movement controls shall respond to user input without substantial delay.

### Compatibility
- **NFR3:** The game shall run on Windows without requiring additional external dependencies beyond standard runtime files.

### Usability
- **NFR4:** The user interface (UI) shall remain readable and properly scaled across menu navigation, based on testing performed within the Unity Editor (full multi-resolution/build testing was limited by time constraints).
