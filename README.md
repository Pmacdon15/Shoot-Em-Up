# Shoot 'Em Up

## Table of Contents
- [overview](#overview)
- [features](#features)
- [installation](#installation)
- [usage](#usage)
- [license](#license)

## Overview
**Shoot 'Em Up** is a 2D shooting game developed using C# and Windows Forms. The game features a player-controlled character, enemies with suicide vests that explode on impact and obstacles. The objective is to score as many points as possible by shooting enemies while avoiding them and navigating through obstacles.

## Features
- Player character with shooting capabilities
- Enemies that move towards the player wearing suicide vests
- New enemies spawn periodically after others are shot
- Obstacles that the player must avoid
- Explosions when enemies are hit
- High score tracking and display
- Damage inflicted to player when within radius of explosions

## Installation
1. Clone the repository to your local machine.
2. Open the project in Visual Studio.

## Usage
1. Run the project from Visual Studio.
2. On the home screen, enter your player name and click "Start Game" to begin.
3. Use the arrow keys to move the player character and the space bar to shoot.
4. Avoid obstacles and shoot enemies to score points.
5. View top scores by clicking the "Top Scores" button on the home screen.

## Database
-The game uses a database hosted on Azure to store and retrieve the top scores
- The connection string is not stored in the repository. Set the `SHOOT_EM_UP_CONNECTION_STRING` environment variable (or fill in the connection string in your local `App.config`, without committing it) to enable top scores. Without it the game still runs, but scores are not saved or shown.

## License
This project is licensed under the MIT License.
