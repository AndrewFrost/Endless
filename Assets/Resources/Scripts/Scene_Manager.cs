using UnityEngine;

public class Scene_Manager : MonoBehaviour
{
	public static ExitGames.Client.Photon.Hashtable scores = new ExitGames.Client.Photon.Hashtable();
	public static ExitGames.Client.Photon.Hashtable team_Scores = new ExitGames.Client.Photon.Hashtable();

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
			Scene_Manager.scores["Kills"] = 0;
			Scene_Manager.scores["Deaths"] = 0;
			Scene_Manager.scores["Team"] = GameObject.Find("GameMenuManager").GetComponent<GameManager>().team;
			PhotonNetwork.player.SetCustomProperties(Scene_Manager.scores);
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
