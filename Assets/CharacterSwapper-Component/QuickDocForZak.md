# Quick Doc to Explain what is Going on

basically first thing I did was use the video I sent you which allows you to substitute the old input system with the new one, like what to do instead of `get key down`.

checked that and it worked, you can double check with the console, then I was scouring the internet for that forum we were looking at to see if I could get it working but then I found soemthing else which loooked like it could work way better so I pasted in the code and it worked.

only thing you need to do if you were setting it up yourself is put your characters on a parent like we did and place the script on that game object, an array should then show up like it did for us before, just put the characters in and that's literally it.

the only thing if you want to change what button you press, you have to it in the script in 

```.cs
 void Update()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            Debug.Log("Please");
            ModelSwitch();
        }
        
    }
```
for example if you want it to be the `b` key just change `Keyboard.current.eKey.wasPressedThisFrame` to `Keyboard.current.bKey.wasPressedThisFrame`.

it depends on what you put before Key. It explains it well in the video.

also I don't think you need to hide the objects in the inspector from the get go, it does it automatically when you press play

hope this helps you out, when I got home it was bothering me and then I had an idea so I had to try it

# GOOD LUCK