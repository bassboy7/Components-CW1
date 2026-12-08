# Player Controller Script 2.5D

	 Player controller with intergrated animations


This package includes a player controller script that was made to work with a 2D sprite operating in a 3D environment using the new unity input system.

While most of the code is written quite similarly to your tradional player controler, there are some key differences with the setup which makes it work better in a 2.5D setting.

To begin setting up this script, the user must first **create an imput system component**

After that create a new map, calling it **Player** , and within the actions, rename it to *move* and change the action type to **pass through** and the control type to **Vector2** which is what we will need to control our sprite.

Instead of creating the keybinds individualy, **right click** the Move action and press **Create Up/Down/Left/Right Composite** deleting the preade one as we wont be needing it.
Within the new 2D Vector list that we just created, navigate to **Binding** and through **Path** set specific bindings you want to use for movement, other bindings can be made for other contorl schemes.

 ==**Make sure that the Input System has generated it C# Class**== if it has not done so on it own or it isnt present in your project, you can do so manually by clicking the Input System, and ticking Generate C# class in the inspector then pressing *Apply*. Not doing this will result in a compiler error.

 Now that we've set up our Input System, the code is basically plug and play if you have your assets set up!

 I will explain what the code does below, in addition to what your player character needs in order for it to fully function!

 To actually use this script, attach it to your player character, making sure you already have a **Rigidbody** component attached to your player.

 Your Sprite Renderer and Animator should be attached to a child of the player character component, and then dragged into their relative spots on the script after they have been set up with the assets of your choosing

 In order to properly set up the animations on your character, you should first create a ==**Bool** named "IsWalk"== within the parameters of the animator, at this point you should have two animations  and make sure to set that bool as the condition of the transition between your idle animation and your walk animation.

 Alterantively, you could also change the name of the "IsWalk" Bool into whatever you are using in the project in this section of the script! 

 ```.cs   
 private const string IS_WALK_PARAM = "IsWalk";
 ```




