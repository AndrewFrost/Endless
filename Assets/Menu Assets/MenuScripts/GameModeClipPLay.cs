using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.Video;

public class GameModeClipPLay : MonoBehaviour 

{



    //movie clips
    public VideoPlayer video_Player;
    public VideoClip FFAmovie;
    public VideoClip TDmovie;

    private GameObject Controller;
    private ControllerHandler CHS;

    private GameObject ETS;
    private ETSController zeScript;



	// Use this for initialization
	void Start ()
    {

        //ship rotation and bools
        Controller = GameObject.Find("ControllerHandler");
        CHS = Controller.GetComponent<ControllerHandler>();
 
        //Gets the game type
        ETS = GameObject.Find("ETSController");
        zeScript = ETS.GetComponent<ETSController>();


	}
	
    public void PlayMovie()
    {
        if (zeScript.ModeType.text == "GameType: FFA")
        {
            video_Player.clip = FFAmovie;
            video_Player.Play();
        }
        else if(zeScript.ModeType.text == "GameType: Team Deathmatch")
        {
            video_Player.clip = TDmovie;
            video_Player.Play();

        }

    }


}
