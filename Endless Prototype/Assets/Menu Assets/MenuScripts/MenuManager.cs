using UnityEngine;
using System.Collections;

public class MenuManager : MonoBehaviour 
{

     

    public Menu CurrentMenu;

    
    /// shows the current menu uses ShowMenu
    public void Start()
    {

        ShowMenu(CurrentMenu);

    }


    ///allows us to map a button in the menumanager to different menu with the smallest bit of code available
    ///returns a unity object
    ///can invoke in the inspector
    public void ShowMenu(Menu menu)
    {

        if (CurrentMenu != null)
            CurrentMenu.IsOpen = false;

        CurrentMenu = menu;
        CurrentMenu.IsOpen = true;

        

    }

    ///for sound controller
    public void soundController(float currentVolume)
    {
        GetComponent<AudioSource>().volume = currentVolume;

    }

    





}
