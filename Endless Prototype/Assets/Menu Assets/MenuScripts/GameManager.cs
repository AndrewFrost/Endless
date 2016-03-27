using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class GameManager : MonoBehaviour 
{
    
    /// <summary>
    /// Main Game Information Object. Collects User Inforamtion Data
    /// </summary>


    public GameObject Canvas;
    public Text UsernameText;
    public Text GameModeTypeText;
    public bool inRoom;
    

    ///manage IMPORTANT user information across the whole menu system
    private string Username = "";
    private string GameMode = "";
    //private string Up = "";
    //private string Down = "";
    //private string Fire = "";


	// Use this for initialization
	void Start () 
    {
        Username = "EndlessPilotX1";
        //Up = "U";
        //Down = "D";
        //Fire = "F";

        Debug.Log("Username is =  " + Username);

        SetInRoomFalse();
        //Debug.Log("Start is being called");
	}
	


    // Update is called once per frame
	public void Update () 
    {
        ///Debug.Log("In Updated");
        if (UsernameText != null)
        {
            UsernameText.GetComponent<Text>().text = "Username: " + Username;
        }

        if(GameModeTypeText != null)
        {
            GameModeTypeText.GetComponent<Text>().text = "GameType: " + GameMode;

        }




	}

    // Set Game Type
    public void setGameType(string gametype)
    {
        GameMode = gametype;

    }

    public string returnGameType()
    {
        return GameMode;
    }
    public string returnUserName()
    {
        return Username;
    }

    ///Updates Username
    public void setUsername(string updated)
    {

        Username = updated;
        Debug.Log("Username Updated to " + updated);

    }
    public void SetInRoomTrue()
    {
        inRoom = true;
    }
    public void SetInRoomFalse()
    {
        inRoom = false;
    }

    //to save the user from having an empty string as a username
    public void setDefaultUsername()
    {
        if (Username == "")
        {
            Username = "EndlessPilotX1";
        }

    }


    

}
