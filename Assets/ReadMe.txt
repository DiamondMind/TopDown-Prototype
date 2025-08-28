------------------------- TOP-DOWN PROTOTYPE ------------------------- 
Author: Oluwaseun Rabiu
Email: rabiuoluwaseundev@gmail.com

---------- Core Features ----------
1. Player 
	- Movement: 4-directional movement using WASD / Arrow Keys (New Input System).
	-  Dash Ability: Short burst of speed with cooldown. Purpose is to quickly escape or attack nearby enemies.
	- Camera: Top-down camera follow with zooming(Mouse Scroll Wheel) and ScreenShake for feedback.
	- Implemented using a state machine pattern.
2. Enemy AI
	- Chaser: Actively pursues the player. When in range of player, it dashes at the player to attack it.
	- Shooter: Maintains a certain distance from the player and fires projectiles to attack it.
	- Implemented using a state machine pattern.
	- Enemies die if player dashes at them once.
	- NOTE: Unemies can unintentionally attack or shoot each other. 
	- Enemy Spawner spawns enemies at random locations in the level and maintains a range of minimum and maximum active enemies so there aren't too few or too many enemies at a time.
3. Player PowerUp System
	- Three collectible powerups are spawned randomly in the level.
	- Powerups include speed boost(green), shield(blue) and double dash(yellow)
	- Powerups are stackable and empower the player for predefined durations.
	- Stackable + ExtendDuration = extends duration.
	- Stackable + !ExtendDuration = restart powerup timer.
	- Not stackable = ignore if already active.
4. Game Manager
	- Singleton type Game Manager used to handle game flow and score tracking.
5. Player HUD
	- UI available to display necessary information such as player health, dash cooldown, score display, game difficulty and active enemies count.
6. Difficulty Scaling
	- Difficulty is scaled as the maximum active enemies increases as time advances.
7. Score Tracking
	- Survival Time: Player earns points as long as they stay alive. (+1 point every second).
	- Enemy Defeats: Player earns points for each enemy defeated. (+10 points for Chaser, +15 points for Shooter)

---------- Code & Architecture ----------
1. Events: Used for input gathering and communication between systems.
2. Scriptable Objects: Used for defining powerup data.
3. Object Pooling: Projectiles, enemies and powerups are reusable instead of endless instantiation and destroy.
4. Namespaces: Classes are grouped using namespaces for organized code, access control and maintainability.
5. Static Strings:  All strings values(e.g. tags, prefab names, input action names) are stored in a central location 'StaticStrings.cs'. This will allow easy modification and help avoid string matching errors.
6. Encapsulation: All important variables and methods are encapsulated (set to private, serialized private, and public properties with private getters) to ensure they are closed to external modification or tampering.
7. Configurable Values: Several variables are configurable in the inspector to enable easy tweaking of game parameters.

---------- Enemy FSM Transitions ----------
1. Chaser
	 Idle => Chase [If player is detected]
	Chase => Idle [If player escapes]
	Chase => Dash Attack [If player is within attack range]
	DashAttack => Chase [After attacking the player]
	DashAttack => Idle [After attacking the player and player escapes]
2. Shooter
	Idle => Move [If player is detected]
	Move => Idle [If player escapes]
	Move => Shooter [If player is within attack range]
	Shooter => Move [ If player is outside attack range. This is to reach a suitable attack distance]
	Shooter => Idle [If player escapes]

---------- Design Patterns Used ----------
1. State Machine (Player, Enemy AI).
2. Event driven design.
3. Object pooling.

---------- Player Controls ----------
1. WASD / Arrow Keys => Move.
2. Mouse Movement => Rotate player.
3. Spacebar => Dash.
4. Hold Spacebar => Double dash if powerup is active

---------- Notes ----------
1. This project is a prototype (not a full game) built in three days.
2. Project files are organized for easy navigation.
3. This prototype uses only Unity primitives (no external models, sprites or art assets are used).
4. Sound effects are gotten for free from royalty free websites.

See if you can beat my highest score(975)

---------- THANK YOU FOR READING :) ----------
