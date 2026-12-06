I made a ShipBuilder which constructs all the ships stats. GameManager controls which ships are made.

GameManager needs to spawn enemy -> ShipBuilder sets the stats of that enemy and returns it to GameManager -> GameManager spawns the enemy at the correct place

I have a SaveData script that stores the position, rotation, and scale of the enemies. When the game is saved, a GameData class is created in the SaveManager to store all the current enemies' SaveData in a JSON file.
When the game is loaded, the SaveManager pulls all the SaveData written in the JSON file and uses the ObjectPool to recreate the appropriate enemies.
The score is saved using simple binary, writing and reading for an int32 in the binary file.

Save button: Enter
Load button: L