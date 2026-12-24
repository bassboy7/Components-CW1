# Character Swapper

Using this script you can introduce a system into your game that makes it possible to swithc between seperate player charcters!

To begin setting this script up, we must first organise all three of our characters, so after setting them up as you would like controls and customisation wise, add all three of them under one parent object, I usually name mine ==PlayerManager== to easily differentiate between it and other object in the inspector.
You must then add this script to the Player Manager parent object. Inside, you will see that an array has appeared, here you must drag in all your player characters into the array.

After that the Script is pretty much plug and play! As all it really does is facilliate the swapping, all other features will be tied to your player characters

## Customisation options and built in controls

Now you may be wondering how to _actually_ swap between the attached objects. Built into this script it is set to kyeaborad input 'E'

```
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            ModelSwitch();
        }  
```

If you would like to change this simply change ==eKey== into whatever keybind you would like. For example if you want it to be the `b` key just change `Keyboard.current.eKey.wasPressedThisFrame` to `Keyboard.current.bKey.wasPressedThisFrame`. This can even be a non keyboard input such as ==if (Gamepad.current.buttonSouth.wasPressedThisFrame)== for a controller input!
Controller input can also be added to the script exremely easily using this method, by simply adding this script in addition to the keyboard input already provided
```
if (Gamepad.current.buttonSouth.wasPressedThisFrame) 
        }
            ModelSwitch();
        }  
```

Now after pressing this buttion, youll see that the models cycle in order, and will all remain in the same location!

this is done through this section of the script

```
    void ModelSwitch()
    {
        Vector3 position = modelArray[modelNumber].transform.position;
        modelArray[modelNumber].SetActive(false);
        modelNumber = (modelNumber + 1) % modelArray.Length;
        modelArray[modelNumber].SetActive(true);
        modelArray[modelNumber].transform.position = position;
    }
```
This both cycles through the active gameobjects and disables the others, and changes the position of the recent object to match the one before it!