using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Healht : MonoBehaviour
{

    [SerializeField] Slider healhtSlider;
    [SerializeField] float maxHealth = 100f;
    Animator animator;
    [SerializeField] Movement movement;



    float currenHealh;
    bool IsDead = false;


    [SerializeField] GameObject fonPanel;


    void Start()
    {
        currenHealh = maxHealth;

        healhtSlider.minValue = 0;
        healhtSlider.maxValue = maxHealth;

        UpdateHUD();

        animator = GetComponent<Animator>();
        fonPanel.SetActive(false);

    }
    public void TakeDamege(float damege)
    {
        if (IsDead) return;
        currenHealh -= damege;
        UpdateHUD();
        if (currenHealh < 0) {
            Die();
        }
    }
    public void addHeal(float heal)
    {
        currenHealh += heal;
        UpdateHUD();
    }

    void Update()
    {

    }


    void UpdateHUD()
    {
        healhtSlider.value = currenHealh;
    }

    void Die()
    {
        IsDead = true;
        Debug.Log("player is dead");
        animator.SetBool("IsDead", true);
        movement.enabled = false;
        fonPanel.SetActive(true);
    }
    public void GameRestart() 
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void GameExit()
    {
        Application.Quit();




    }

}
