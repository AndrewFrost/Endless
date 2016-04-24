using UnityEngine;
using System.Collections;

public class Blip : MonoBehaviour {

    public Transform Target;

    MiniMap map;
    RectTransform myRectTransform;




	// Use this for initialization
	void Start () 
    {
        map = GetComponentInParent<MiniMap>();
        myRectTransform = GetComponent<RectTransform>();
	
	}
	
	// Update is called once per frame
	void Update () 
    {

        if (Target != null)
        {
            Vector2 newPosition = map.TransformPosition(Target.position);

            myRectTransform.localPosition = newPosition;
        }
     

	
	}
}
