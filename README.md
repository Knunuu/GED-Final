This is the GED final.

For sources used:
Unity Community Forums (for remembering code lines)
GED final project (reused code)

For the singleton, there are multiple.
There is a objecpool of all the projectiles, that if either the player or enemy shoots, will spawn a projectiles, and change its settings on where it will spawn, which direction it will move, and who it can hit

the factory is for the enemies, there are 2 enemies currently.
the factory decides which enemy spawns, how many spawn in a row, and at what apart.
the spawner chooses a random factory it is given, and spawns that in a row, up to 3 times.

the game manager listens to the player if they die (broken replaced with singleton) and reloads the scene.
it also updates lives text and keeps track of death
