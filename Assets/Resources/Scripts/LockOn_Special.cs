using UnityEngine;
using System.Collections;

public class LockOn_Special : MonoBehaviour {

    public Ship_Controls shipControls;

    public float maxChargeTime;

    private float damageMod;
    private float damageBase;
    private float secondsSinceFire;
    private bool fired1, fired2;

	// Use this for initialization
	void Start ()
    {
        shipControls = (Ship_Controls)GetComponent("Ship_Controls");
        damageBase = 0;
        damageMod = 0;
        secondsSinceFire = 0;
        fired1 = fired2 = false;
	}
	
	// Update is called once per frame
	void Update ()
    {
        if (fired1)
        {
            fired1 = false;
            shipControls.primary_Projectile_Settings.projectile_Damage = damageBase;
            damageMod = 0;
            secondsSinceFire = 0;
        }
        if(fired2)
        {
            fired2 = false;
            shipControls.secondary_Projectile_Settings.projectile_Damage = damageBase;
            damageMod = 0;
            secondsSinceFire = 0;
        }
        if(shipControls.next_Fire_Available < Time.fixedTime)
        {
            if(Input.GetAxis("Fire1") > 0)
            {
                fired1 = true;
                damageBase = shipControls.primary_Projectile_Settings.projectile_Damage;
                damageMod = secondsSinceFire / maxChargeTime;
                shipControls.primary_Projectile_Settings.projectile_Damage = damageBase + (damageBase * damageMod);
            }
            else if(Input.GetAxis("Fire2") > 0)
            {
                damageBase = shipControls.secondary_Projectile_Settings.projectile_Damage;
                damageMod = secondsSinceFire / maxChargeTime;
                shipControls.secondary_Projectile_Settings.projectile_Damage = damageBase + (damageBase * damageMod);
            }
            else
            {
                secondsSinceFire += Time.deltaTime;
            }
        }
	}
}
