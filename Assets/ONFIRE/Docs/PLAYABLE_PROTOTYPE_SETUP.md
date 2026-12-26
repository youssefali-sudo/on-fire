# ON FIRE — Playable Prototype Wiring

This milestone adds a follow camera, a touch joystick component, and a local match countdown. These are foundations, not a finished multiplayer game.

## Player
1. Create a Player GameObject.
2. Add a CharacterController, OnFirePlayerMotor, OnFireHealth, and OnFireLoadout.
3. Add a child camera target if desired; assign the Main Camera transform to the motor's camera field.
4. Add OnFireCameraFollow to the Main Camera and assign the Player as Target.

## Touch joystick
1. Create a Canvas with a left-side joystick background Image and a child handle Image.
2. Add OnFireMobileJoystick to the background.
3. Assign the handle RectTransform and Player's OnFirePlayerMotor.
4. Add an EventSystem to the scene. Use an input module compatible with the project's active Unity input handling setting.

## Match
1. Add an empty GameObject named MatchDirector.
2. Add OnFireMatchDirector.
3. Keep Auto Start enabled for a local timed practice session.
4. Subscribe a HUD to PhaseChanged and TimerChanged to display the countdown and match status.

## Important
- The touch joystick component only handles movement. Sprint and jump buttons still need UI pointer-down/up adapters.
- This milestone does not include weapon mechanics, bot opponents, LAN synchronization, online matchmaking, or final art.
- Compile and test in the chosen Unity Editor before treating these scripts as production-ready.
