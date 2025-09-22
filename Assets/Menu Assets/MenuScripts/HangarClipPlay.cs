using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.Video;

//[RequireComponent(typeof(AudioSource))]

public class HangarClipPlay : MonoBehaviour 
{




    //public VideoClip movie;
    public VideoPlayer video_Player;
    public VideoClip MechaMovie;
    public VideoClip JupiterMovie;
    public VideoClip SoulMovie;
    public VideoClip LockOnMovie;
    public VideoClip ArbiterMovie;
    public VideoClip ClankMovie;
    //private AudioSource audio;

    //clips
    private GameObject ControlShips;
    private ShipRotation SR;

	// Use this for initialization
	void Start () 
    {
        //ship rotation
        ControlShips = GameObject.Find("ControlShips");
        SR = ControlShips.GetComponent<ShipRotation>();
        //StartCoroutine(WaitAndLoadShip());

	}

    public void PlayMovie()
    {
//        Debug.Log("Hangar movie is playing");
        video_Player.Play();
//        video_Player.targetMaterialRenderer = GetComponent<Renderer>();
//        video_Player.targetMaterialProperty = "_MainTex";
//        video_Player.isLooping = true;
//        ActiveMovie.Play();
//        ActiveMovie.isLooping = true;
    
    }

    public void StopPlayingMovie()
    {
        video_Player.Stop();
    }
    public void LockAndLoadShip()
    {
        
       

        if (GameManager.game_Manager_Reference.returnNameofShip().Equals("Lock On"))
        {
            Debug.Log("Lock on is active");
            video_Player.clip = LockOnMovie;
            PlayMovie();
        }
        else if (GameManager.game_Manager_Reference.returnNameofShip().Equals("Arbiter"))
        {
            Debug.Log("Arbiter is active");
            video_Player.clip = ArbiterMovie;
            PlayMovie();
        }
        else if (GameManager.game_Manager_Reference.returnNameofShip().Equals("Mecha"))
        {
            Debug.Log("Mecha is active");
            video_Player.clip = MechaMovie;
            PlayMovie();
            
        }
        else if (GameManager.game_Manager_Reference.returnNameofShip().Equals("Jupiter"))
        {
            Debug.Log("Jupiter is active");
            video_Player.clip = JupiterMovie;
            PlayMovie();
        }
        else if (GameManager.game_Manager_Reference.returnNameofShip().Equals("SoulEater"))
        {
            Debug.Log("SoulEater is active");
            video_Player.clip = SoulMovie;
            PlayMovie();
        }
        else if (GameManager.game_Manager_Reference.returnNameofShip().Equals("Clank R7"))
        {
            Debug.Log("Clank is Active");
            video_Player.clip = ClankMovie;
            PlayMovie();
        }
    
    
    
    }

     IEnumerator WaitAndLoadShip()
    {
        yield return new WaitForSeconds(2.0f);

        if (SR.returnCurrentShipName().Equals("Lock On"))
        {
            Debug.Log("Lock on is active");
            video_Player.clip = LockOnMovie;
            PlayMovie();
            //LockOnMovie.Play();

        }
        else if (SR.returnCurrentShipName().Equals("Arbiter"))
        {
            Debug.Log("Arbiter is active");
            video_Player.clip = ArbiterMovie;
            PlayMovie();
            //ArbiterMovie.Play();
        }
        else if (SR.returnCurrentShipName().Equals("Mecha"))
        {
            Debug.Log("Mecha is active");
            video_Player.clip = MechaMovie;
            PlayMovie();
            //MechaMovie.Play();
        }
        else if (SR.returnCurrentShipName().Equals("Jupiter"))
        {
            Debug.Log("Jupiter is active");
            video_Player.clip = JupiterMovie;
            PlayMovie();
            //JupiterMovie.Play();

        }
        else if (SR.returnCurrentShipName().Equals("SoulEater"))
        {
            Debug.Log("SoulEater is active");
            video_Player.clip = SoulMovie;
            PlayMovie();
            //SoulMovie.Play();

        }
        else if (SR.returnCurrentShipName().Equals("Clank R7"))
        {
            Debug.Log("Clank is Active");
            video_Player.clip = ClankMovie;
            PlayMovie();
            //SoulMovie.Play();

        }



    }

    



}
