using UnityEngine;

public class Scene_Manager : MonoBehaviour
{
	public void load_Scene(string scene_Name)
	{
		Application.LoadLevel(scene_Name);
	}
}
