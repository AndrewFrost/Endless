using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class ModeClicked : MonoBehaviour 
{


    /// <summary>
    /// Button Script that handles whether the game mode with be FFA or Team Deathmatch
    /// Sets the game mode in GameMenuManager gameObject
    /// </summary>

    public Button button;
    private GameObject GameMenuManager;
    private GameManager script;
    


    public void Start()
    {
        GameMenuManager = GameObject.Find("GameMenuManager");
        script = GameMenuManager.GetComponent<GameManager>();

    }

	public void OnClick()
    {

        if (button.GetComponentInChildren<Text>().text == "FFA")
        {
            
            script.setGameType("FFA");
           
        }
        else
        {
            //Debug.Log("Team Deathmatch Clicked");
            script.setGameType("Team Deathmatch");

        }
    
    }





}
