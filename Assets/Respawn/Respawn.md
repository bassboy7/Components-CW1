# Respawn System

This is a fairly simple script that makes it so when your player character touches a certain trigger that you have set, it teleports said player back to an assigned checkpoint.

this is done as follows

``` 
public Transform respawnPoint;

private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player has entered the respawn trigger.");
            other.transform.position = respawnPoint.position;
        }
    }
```

this allows us to set a certain position in the world as the starting/respawn point, and then use the collider that this script is attached to to detect the player and send them back to said point if triggered

In additon, using this singleton pattern we can access this code from anywhere in the project
```
public static Respawn Instance;

private void Awake()
    {
        Instance = this;
    }
```

Making this code function is very straightforward
simply create a collider that you would like to become a hazard, for example attach a box collider to a mech or 3D Object _(Even an empty would work for use cases such as falling off the map or into water)_ and make sure to tick off ==Is Trigger==
Then create an empty which will function as the respawn point, and attach it onto the script component where it says _"Respawn Point"_
Finally, make sure to add the =="Player"== tag to your character and the script should function as intended!

Happy Respawning!

