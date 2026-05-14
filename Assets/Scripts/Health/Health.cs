using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] public float startingHealth;
    public float currentHealth { get; private set; }
    private Animator anim;
    private bool dead;
    private Rigidbody2D rb;
    [SerializeField] private Behaviour[] components;


    private void Awake()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

        // If SavedHealth is -1, it's the start of the game, so use startingHealth
        if (GameData.SavedHealth < 0)
        {
            currentHealth = startingHealth;
            GameData.SavedHealth = currentHealth; // Initialize the vault
        }
        else
        {
            // Otherwise, take the health we had in the previous scene!
            currentHealth = GameData.SavedHealth;
        }
    }
    public void TakeDamage(float _damage)
    {
        currentHealth = Mathf.Clamp(currentHealth - _damage, 0, startingHealth);
        GameData.SavedHealth = currentHealth; // Save to vault immediately
        if (currentHealth > 0)
        {
            anim.SetTrigger("hurt"); 
        }
        else
        {
            if(!dead)
            {
                anim.SetBool("grounded", true);
                anim.SetBool("run", false);
                anim.ResetTrigger("hurt");
                anim.SetTrigger("die");
                if (GetComponent<PlayerMovement>() != null)
                {
                    GetComponent<PlayerMovement>().enabled = false;
                }
                if (rb != null)
                {
                    // Zero out all active sliding forces instantly
                    rb.linearVelocity = Vector2.zero;

                    // Change to Static so gravity and momentum stop affecting them entirely
                    rb.bodyType = RigidbodyType2D.Static;
                }
                dead = true;
                Invoke("CallRespawn", 2f);
            }

        }
    }
    public void AddHealth(float _heart)
    {
        currentHealth = Mathf.Clamp(currentHealth + _heart, 0, startingHealth);
        GameData.SavedHealth = currentHealth; // Save to vault immediately
    }

    public void Respawn()
    {
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Dynamic;
        }
        dead = false;
        AddHealth(startingHealth);
        anim.ResetTrigger("die");
        anim.Play("Idle");

        //baisclaly activate all attached component classes agian
        foreach (Behaviour component in components)
        {
            if (component != null)
                component.enabled = true;
        }

       
    }
    private void CallRespawn()
    {
        GetComponent<PlayerRespawn>().Respawn();
    }

}
