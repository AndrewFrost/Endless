using UnityEngine;

public class Shield_Statistics : MonoBehaviour {

    [Header("Damage Modifiers")]
    public float shield_Damage_Resistance;
    private float projectile_Damage_Modifier;

    [Header("Shield Settings")]
    public float maximum_Shield_Strength;
    public float shield_Strength;
    public float shield_Regeneration_Rate;

    [Header("On-hit particle and sound effects")]
    public GameObject[] shield_Active_Effects;
    public GameObject[] on_Shield_Regenerating_Effects;
    public GameObject[] on_Shield_Reached_Max_Effects;
    public GameObject[] on_Shield_Hit_Effects;
    public GameObject[] on_Shield_Depleted_Effects;
    public GameObject[] on_Shield_Beginning_Regeneration_Effects;

    [Header("Time handlers")]
    public float shield_Regeneration_Delay;
    private float shield_Next_Collision_Time;

    public bool regenActive = true;

    private void FixedUpdate()
    {
        if (regenActive)
        {
            this.shield_Strength = Mathf.Min(this.shield_Strength + this.shield_Regeneration_Rate * Time.fixedDeltaTime, this.maximum_Shield_Strength);
        }

        else if (!regenActive)
        {
            if (Time.fixedTime >= shield_Next_Collision_Time)
            {
                //print(shield_Next_Collision_Time);
                //print(Time.fixedTime);
                regenActive = true;
            }
        }

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {

        shield_Next_Collision_Time = Time.fixedTime + shield_Regeneration_Delay;

        regenActive = false;
        if (collision.gameObject.tag != "Bullet" && collision.gameObject.tag != "Plasma" && collision.gameObject.tag != "Explosive")
        {
            float relative_Velocity_Magnitude = collision.relativeVelocity.magnitude;
            float inverse_Relative_Mass = 1.0f;     //Used to reduce damage on heavy objects, but is capped at 1 to avoid dealing extra damage to the lighter object. If no rigid body is present in either object, a value of 1 is used.

            if (collision.gameObject.GetComponentInParent<Rigidbody2D>() != null && this.gameObject.GetComponentInParent<Rigidbody2D>() != null)
            {
                inverse_Relative_Mass = Mathf.Min(collision.gameObject.GetComponentInParent<Rigidbody2D>().mass / this.gameObject.GetComponentInParent<Rigidbody2D>().mass, 1.0f);
            }

            this.shield_Strength = this.shield_Strength - relative_Velocity_Magnitude * inverse_Relative_Mass;

            if(this.shield_Strength < 0)
            {
                this.shield_Strength = 0;
            }
        }
        else
        {
            Projectile projectile = collision.gameObject.GetComponent<Projectile>();

            if (projectile.tag == "Plasma")
            {
                this.projectile_Damage_Modifier = .25f;
            }
            else if (projectile.tag == "Explosive")
            {
                this.projectile_Damage_Modifier = -.75f;
            }

            if (projectile.tag != "Bullet")
            {
                this.shield_Strength = this.shield_Strength - (projectile.damage - projectile.damage * this.shield_Damage_Resistance + projectile.damage * this.projectile_Damage_Modifier);
                if(this.shield_Strength < 0)
                {
                    this.shield_Strength = 0;
                }
                this.projectile_Damage_Modifier = 0;
            }
        }
    }
}
