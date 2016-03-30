using UnityEngine;
using System.Collections;

public class ParticlesOnOff : MonoBehaviour {

	protected bool letPlay = true;

	public ParticleSystem recharger;

	public ParticleSystem shieldLvl1, shieldLvl2, shieldLvl3, shieldLvl4;

	public ParticleSystem DamageBurst1, DamageBurst2, DamageBurst3;
	//Damage Burst has varied intensities depending on how long it plays.
	//At 0.0 500 particles 0.15 1k particles 0.30 2k particles
	//Each teir is used together for different severities of hit.

	float shieldPercentage;

	public void Start(){
		
	}

	public void Update()
	{

		print (Time.deltaTime*10);

		if(Input.GetKeyDown(KeyCode.P))
		{
			letPlay = !letPlay;
		}

		if(letPlay)
		{
			if (shieldPercentage < 100)
				shieldPercentage = shieldPercentage + Time.deltaTime * 3;
			else {
				shieldPercentage = 100;
			}
		}else{
			if(shieldPercentage > 0)
				shieldPercentage = shieldPercentage - Time.deltaTime * 3;
			if (shieldPercentage < 0)
				shieldPercentage = 0;
		}

		sheilds (shieldPercentage);
	}

	public void sheilds(float precentage)
	{
		int level = 0;
		print (precentage);

		float delay = 0;
		if (precentage < 33) {
			delay = 4;
		}
		if (precentage < 66 && precentage > 33) {
			delay = 3;
		}
		if (precentage < 100 && precentage > 66) {
			delay = 2;
		}
		if (precentage == 100) {
			delay = 1;
		}

		rechargerSpeed (delay, precentage);

		//Sheild States
		if (precentage < 10 && precentage > 0) {
			level = 0;
		}
		if (precentage < 25 && precentage >= 11) {
			level = 1;
		}
		if(precentage < 27 && precentage >= 25){
			//Shield Burst
			if (DamageBurst1.isStopped)
				DamageBurst1.Play ();
		}
		if (precentage < 50 && precentage >= 27) {
			level = 2;
		}
		if (precentage < 52 && precentage >= 50) {
			//Shield Burst
			if (DamageBurst2.isStopped)
				DamageBurst2.Play ();
		}
		if (precentage < 75 && precentage >= 52) {
			level = 3;
		}
		if (precentage < 77 && precentage > 75) {
			//Shield Burst
			if (DamageBurst3.isStopped)
				DamageBurst3.Play ();
		}
		if (precentage < 101 && precentage >= 77) {
			level = 4;
		}

		displayShields (level);

	}

	public void shieldBurst()
	{
		
	}

	public void rechargerSpeed(float delay, float precentage)
	{
		if ((precentage % delay) > 0 && (precentage % delay) <= (delay/2)) {
			if (recharger.isStopped)
				recharger.Play ();
		} else {
			if (recharger.isPlaying)
				recharger.Stop ();	
		}
	}

	public void displayShields (int shieldLvl)
	{
		switch (shieldLvl) {

		case 0:
			if(shieldLvl1.isPlaying)
				shieldLvl1.Stop ();
			if(shieldLvl2.isPlaying)
				shieldLvl2.Stop ();
			if(shieldLvl3.isPlaying)
				shieldLvl3.Stop ();
			if(shieldLvl4.isPlaying)
				shieldLvl4.Stop ();
			break;

		case 1:
			if (shieldLvl1.isStopped)
				shieldLvl1.Play ();

			if(shieldLvl2.isPlaying)
				shieldLvl2.Stop ();
			if(shieldLvl3.isPlaying)
				shieldLvl3.Stop ();
			if(shieldLvl4.isPlaying)
				shieldLvl4.Stop ();
			break;
		case 2:
			if (shieldLvl1.isStopped)
				shieldLvl1.Play ();
			if (shieldLvl2.isStopped)
				shieldLvl2.Play ();
			
			if(shieldLvl3.isPlaying)
				shieldLvl3.Stop ();
			if(shieldLvl4.isPlaying)
				shieldLvl4.Stop ();
			break;
		case 3:
			if (shieldLvl1.isStopped)
				shieldLvl1.Play ();
			if (shieldLvl2.isStopped)
				shieldLvl2.Play ();
			if (shieldLvl3.isStopped)
				shieldLvl3.Play ();

			if(shieldLvl4.isPlaying)
				shieldLvl4.Stop ();
			break;
		case 4:
			if (shieldLvl1.isStopped)
				shieldLvl1.Play ();
			if (shieldLvl2.isStopped)
				shieldLvl2.Play ();
			if (shieldLvl3.isStopped)
				shieldLvl3.Play ();
			if (shieldLvl4.isStopped)
				shieldLvl4.Play ();
			break;
		}
	}
}
