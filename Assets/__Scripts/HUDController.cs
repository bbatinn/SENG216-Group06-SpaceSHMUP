using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Displays Score, High Score, Shield Level, Active Weapon, and Game Over status on the HUD.
/// </summary>
public class HUDController : MonoBehaviour
{
    public Text scoreText;
    public Text statusText;
    public Text gameOverText;

    void Update()
    {
        if (scoreText != null)
        {
            scoreText.text = $"SCORE: {Main.SCORE:N0}\nHIGH:  {Main.HIGH_SCORE:N0}";
        }

        if (statusText != null)
        {
            if (Hero.S != null)
            {
                int shield = Mathf.Clamp(Mathf.FloorToInt(Hero.S.shieldLevel), 0, 4);
                string shieldBar = new string('■', shield) + new string('□', 4 - shield);
                eWeaponType wt = Hero.S.GetActiveWeaponType();
                int count = Hero.S.GetActiveWeaponCount();
                statusText.text = $"SHIELD: [{shieldBar}] ({shield}/4)\nWEAPON: {wt.ToString().ToUpper()} x{count}";
            }
            else
            {
                statusText.text = "SHIELD: [□□□□] (0/4)\nWEAPON: OFFLINE";
            }
        }

        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(Main.IS_GAME_OVER);
        }
    }
}
