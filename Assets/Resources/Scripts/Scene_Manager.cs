using UnityEngine;

public class Scene_Manager : MonoBehaviour
{
	public static ExitGames.Client.Photon.Hashtable kills = new ExitGames.Client.Photon.Hashtable();	//Not reliably local player kills
	public static ExitGames.Client.Photon.Hashtable deaths = new ExitGames.Client.Photon.Hashtable();	//Should always contain local player deaths after launch
	public static ExitGames.Client.Photon.Hashtable team = new ExitGames.Client.Photon.Hashtable();		//Should always contain the local player's team after launch
	public static ExitGames.Client.Photon.Hashtable red_Team_Score = new ExitGames.Client.Photon.Hashtable();	//Not reliably team kills
	public static ExitGames.Client.Photon.Hashtable blue_Team_Score = new ExitGames.Client.Photon.Hashtable();	//Not reliably team kills

	void OnLevelWasLoaded(int level_Loaded)
	{
		if(level_Loaded == 0)
		{
			Ship_Controls.active_Ships_List.Clear();
		}
	}

	[PunRPC]
	void buffered_Photon_Network_Instantiate(Vector3 initial_Position, Quaternion initial_Rotation, int group_Index, int owner_Index)
	{
		if(PhotonNetwork.playerList[owner_Index] == PhotonNetwork.player)
		{
			Scene_Manager.kills["Kills"] = 0;
			Scene_Manager.deaths["Deaths"] = 0;
			Scene_Manager.team["Team"] = GameObject.Find("GameMenuManager").GetComponent<GameManager>().team;
			PhotonNetwork.player.SetCustomProperties(Scene_Manager.kills);
			PhotonNetwork.player.SetCustomProperties(Scene_Manager.deaths);
			PhotonNetwork.player.SetCustomProperties(Scene_Manager.team);
			GameObject player_Ship = PhotonNetwork.Instantiate(GameObject.Find("GameMenuManager").GetComponent<GameManager>().returnNameofShip(), Respawn_Manager.find_Best_Respawn_Location(), Quaternion.identity, 0);
			player_Ship.GetComponent<PhotonView>().TransferOwnership(PhotonNetwork.playerList[owner_Index]);
		}
	}

	public void delay_Launch_Level_Public()
	{
		this.StartCoroutine(delay_Launch_Level_Local());
	}

	private System.Collections.IEnumerator delay_Launch_Level_Local()
	{
		Debug.Log("Waiting for 3 seconds...");
		yield return new WaitForSeconds(3);
		Debug.Log("Number of players " + PhotonNetwork.playerList.Length);
		for(int i = 0; i < PhotonNetwork.playerList.Length; i++)
		{
			Debug.Log("Instantiating a ship.");
			Object.FindObjectOfType<Scene_Manager>().gameObject.GetComponent<PhotonView>().RPC("buffered_Photon_Network_Instantiate", PhotonTargets.AllBuffered, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity, 0, i);
		}
	}
}
