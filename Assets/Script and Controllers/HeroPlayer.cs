using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class HeroPlayer : MonoBehaviour
{
    public Animator animController;
    public int heroHealth = 100;
    public TextMeshProUGUI healthText;
    public GameObject hitEffect;
    public GameObject attackEffect;
    public UIManager uimanager;
    public RedKnight redKnight;
    public Image endPanelColor;

    public Slider heroHealthBar;
    public Slider enemyHealthBar;

    private bool gameOverStarted = false;

    void Start()
    {
        heroHealthBar.minValue = 0;
        heroHealthBar.maxValue = 100;
        heroHealthBar.value = heroHealth;

        enemyHealthBar.minValue = 0;
        enemyHealthBar.maxValue = 100;
        enemyHealthBar.value = redKnight.health;
    }

    void Update()
    {
        if (gameOverStarted)
        {
            return;
        }

        if (Keyboard.current.tKey.wasPressedThisFrame)
        {
            GetAttack();
        }

        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            GetAttack2();
        }

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            GetHurt();
        }
    }

    void UpdateHealthBars()
    {
        heroHealthBar.value = heroHealth;
        enemyHealthBar.value = redKnight.health;
    }

    public void GameOver()
    {
        if (gameOverStarted)
        {
            return;
        }

        gameOverStarted = true;
        StartCoroutine(GameOverDelay());
    }

    IEnumerator GameOverDelay()
    {
        yield return new WaitForSeconds(2f);

        uimanager.inGamePanel.SetActive(false);
        uimanager.gameOverPanel.SetActive(true);

        heroHealthBar.gameObject.SetActive(false);
        enemyHealthBar.gameObject.SetActive(false);

        healthText.gameObject.SetActive(false);
        redKnight.healthText.gameObject.SetActive(false);
    }

    // Hero hasar alır
    public void GetHurt()
    {
        if (gameOverStarted)
        {
            return;
        }

        animController.SetTrigger("Hurt");
        redKnight.controller.SetTrigger("Attack");

        heroHealth -= 20;
        heroHealth = Mathf.Max(heroHealth, 0);

        hitEffect.SetActive(true);

        healthText.text = "Hero Health: " + heroHealth;

        UpdateHealthBars();

        if (heroHealth <= 0)
        {
            animController.SetBool("Death", true);

            uimanager.gameOverText.text = "Game Over You Lose!";

            endPanelColor.color = new Color(1, 0, 0, 0.7f);

            GameOver();
        }
    }

    // Hero Attack 1
    public void GetAttack()
    {
        if (gameOverStarted)
        {
            return;
        }

        animController.SetTrigger("Attack 3");

        attackEffect.SetActive(true);

        redKnight.controller.SetTrigger("Hurt");

        redKnight.health -= 20;
        redKnight.health = Mathf.Max(redKnight.health, 0);

        redKnight.healthText.text = "RedKnight Health: " + redKnight.health;

        UpdateHealthBars();

        if (redKnight.health <= 0)
        {
            redKnight.controller.SetBool("Death", true);

            uimanager.gameOverText.text = "You Win!";

            endPanelColor.color = new Color(0, 1, 0, 0.7f);

            GameOver();
        }
    }

    // Hero Attack 2
    public void GetAttack2()
    {
        if (gameOverStarted)
        {
            return;
        }

        animController.SetTrigger("Attack 4");

        attackEffect.SetActive(true);

        redKnight.controller.SetTrigger("Hurt");

        redKnight.health -= 20;
        redKnight.health = Mathf.Max(redKnight.health, 0);

        redKnight.healthText.text = "RedKnight Health: " + redKnight.health;

        UpdateHealthBars();

        if (redKnight.health <= 0)
        {
            redKnight.controller.SetBool("Death", true);

            uimanager.gameOverText.text = "You Win!";

            endPanelColor.color = new Color(0, 0, 1, 0.7f);

            GameOver();
        }
    }

    public void HeroAttack1Button()
    {
        GetAttack();
    }

    public void HeroAttack2Button()
    {
        GetAttack2();
    }

    public void EnemyAttackButton()
    {
        GetHurt();
    }
}