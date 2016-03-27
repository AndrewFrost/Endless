using UnityEngine;
using System.Collections;

public class LogoutClick : MonoBehaviour {

	// Use this for initialization
	void Start () 
    {
	
	}
	
	// Update is called once per frame
	void Update () 
    {
	
	}

    /// <summary>
    /// Handles Disconnecting to Server
    /// </summary>
    public void OnClick()
    {



        PhotonNetwork.Disconnect();

        ///display log for debugging
        switch (PhotonNetwork.connectionState)
        {
            case ConnectionState.Disconnected:
                Debug.Log("Not Connected");
                break;
            default:
                Debug.Log("Connecting.." + PhotonNetwork.connectionStateDetailed);
                break;
        }

    
    
    
    }
}
