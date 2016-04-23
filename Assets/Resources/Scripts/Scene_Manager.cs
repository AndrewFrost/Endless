using UnityEngine;

public class Scene_Manager : MonoBehaviour
{
	private bool in_Game;
	public static int number_Of_Levels_Loaded = 0;

//	public static void load_Scene(string scene_Name)
//	{
//		Application.LoadLevel(scene_Name);
//		UnityEngine.SceneManagement.SceneManager.LoadScene(scene_Name);
//	}

	void OnLevelWasLoaded(int level_Loaded)
	{
		if(level_Loaded != 0)
		{
			if(this.in_Game == false)
			{
				this.in_Game = true;
//				this.gameObject.GetComponent<PhotonView>().RPC("player_Loaded_Level", PhotonTargets.MasterClient);
//				GameObject player_Ship = PhotonNetwork.Instantiate("LockON Prototype v4", new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity, 0);
//				if(PhotonNetwork.isMasterClient == true)
//				{
//					this.gameObject.GetComponent<PhotonView>().RPC("buffered_Photon_Network_Instantiate", PhotonTargets.AllBuffered, "LockON Prototype v4", new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity, 0);
//				}
				//			player_Ship.GetComponent<PhotonView>().viewID = PhotonNetwork.AllocateViewID();
//				player_Ship.GetComponentInChildren<Camera>().gameObject.SetActive(true);
//				player_Ship.GetComponent<Ship_Controls>().enabled = true;
//				player_Ship.GetComponent<Shield_Statistics>().enabled = true;
//				player_Ship.GetComponent<ParticlesOnOff>().enabled = true;
			}
			else
			{
				Debug.Log("The player should already be in a game. The level loaded was " + level_Loaded);
			}
		}
		else
		{
			Ship_Controls.active_Ships_List.Clear();
			this.in_Game = false;
		}
	}

	[PunRPC]
	void player_Loaded_Level()
	{
		Scene_Manager.number_Of_Levels_Loaded = Scene_Manager.number_Of_Levels_Loaded + 1;
	}

	[PunRPC]
	void buffered_Photon_Network_Instantiate(Vector3 initial_Position, Quaternion initial_Rotation, int group_Index, int owner_Index)
	{
		if(PhotonNetwork.playerList[owner_Index] == PhotonNetwork.player)
		{
			GameObject player_Ship = PhotonNetwork.Instantiate(GameObject.Find("GameMenuManager").GetComponent<GameManager>().returnNameofShip(), new Vector3(Random.Range(-500, 500), owner_Index * 125.0f, 0.0f), Quaternion.identity, 0);
			player_Ship.GetComponent<PhotonView>().TransferOwnership(PhotonNetwork.playerList[owner_Index]);
		}
//		player_Ship.GetComponentInChildren<Health_Statistics>().owner = PhotonNetwork.playerList[owner_Index];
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
