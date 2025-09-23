using UnityEngine;

[RequireComponent(typeof(Animator))]

public class PlayerCombat2D : MonoBehaviour
{
    private Animator animator;
    public GameObject Hitbox; //Asignar en el inspector

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        Hitbox.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.J)) //Tecla J = ataque (puñetazo)
            Debug.Log("Se presionate la tecla J");
        {
            animator.SetTrigger("Attack");
        }
    }

    //Metodos para animation events
    public void EnableHitbox()
    {
        Hitbox.SetActive(true);
    }
    public void DisableHitbox()
    {
        Hitbox.SetActive(false);
    }
}
