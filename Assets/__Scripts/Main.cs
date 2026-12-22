using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Main game controller for Space SHMUP: enemy spawning, weapon dictionary, PowerUp drops, scoring, and restart (Chapters 31 & 32).
/// </summary>
public class Main : MonoBehaviour
{
    static private Main S;
    static private Dictionary<eWeaponType, WeaponDefinition> WEAP_DICT;

    [Header("Inscribed")]
    public bool spawnEnemies = true;
    public GameObject[] prefabEnemies;
    public float enemySpawnPerSecond = 0.5f;
    public float enemyInsetDefault = 1.5f;
    public float gameRestartDelay = 2f;
    public GameObject prefabPowerUp;
    public WeaponDefinition[] weaponDefinitions;
    public eWeaponType[] powerUpFrequency = new eWeaponType[]
    {
        eWeaponType.blaster, eWeaponType.blaster,
        eWeaponType.spread,  eWeaponType.phaser,
        eWeaponType.shield
    };

    [Header("Dynamic")]
    public int score = 0;
    public int highScore = 0;
    public bool isGameOver = false;

    private BoundsCheck bndCheck;

    void Awake()
    {
        S = this;
        bndCheck = GetComponent<BoundsCheck>();
        highScore = PlayerPrefs.GetInt("SpaceSHMUP_HighScore", 0);

        Invoke(nameof(SpawnEnemy), 1f / enemySpawnPerSecond);

        WEAP_DICT = new Dictionary<eWeaponType, WeaponDefinition>();
        if (weaponDefinitions != null)
        {
            foreach (WeaponDefinition def in weaponDefinitions)
            {
                WEAP_DICT[def.type] = def;
            }
        }
    }

    void Update()
    {
#if ENABLE_INPUT_SYSTEM
        Keyboard kb = Keyboard.current;
        if (kb != null && kb.rKey.wasPressedThisFrame)
        {
            Restart();
        }
        if (kb != null && kb.escapeKey.wasPressedThisFrame)
        {
            Application.Quit();
        }
#else
        if (Input.GetKeyDown(KeyCode.R))
        {
            Restart();
        }
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
#endif
    }

    public void SpawnEnemy()
    {
        if (!spawnEnemies || prefabEnemies == null || prefabEnemies.Length == 0)
        {
            Invoke(nameof(SpawnEnemy), 1f / enemySpawnPerSecond);
            return;
        }

        int ndx = Random.Range(0, prefabEnemies.Length);
        GameObject go = Instantiate<GameObject>(prefabEnemies[ndx]);

        float enemyInset = enemyInsetDefault;
        BoundsCheck enemyBnd = go.GetComponent<BoundsCheck>();
        if (enemyBnd != null)
        {
            enemyInset = Mathf.Abs(enemyBnd.radius);
        }

        Vector3 pos = Vector3.zero;
        float xMin = -bndCheck.camWidth + enemyInset;
        float xMax = bndCheck.camWidth - enemyInset;
        pos.x = Random.Range(xMin, xMax);
        pos.y = bndCheck.camHeight + enemyInset;
        go.transform.position = pos;

        Invoke(nameof(SpawnEnemy), 1f / enemySpawnPerSecond);
    }

    void DelayedRestart()
    {
        isGameOver = true;
        Invoke(nameof(Restart), gameRestartDelay);
    }

    void Restart()
    {
        SceneManager.LoadScene("_Scene_0");
    }

    static public void HERO_DIED()
    {
        if (S != null)
        {
            S.DelayedRestart();
        }
    }

    static public WeaponDefinition GET_WEAPON_DEFINITION(eWeaponType wt)
    {
        if (WEAP_DICT != null && WEAP_DICT.ContainsKey(wt))
        {
            return WEAP_DICT[wt];
        }
        return new WeaponDefinition();
    }

    static public void SHIP_DESTROYED(Enemy e)
    {
        if (S == null) return;

        S.score += e.score;
        if (S.score > S.highScore)
        {
            S.highScore = S.score;
            PlayerPrefs.SetInt("SpaceSHMUP_HighScore", S.highScore);
        }

        if (S.prefabPowerUp != null && S.powerUpFrequency != null && S.powerUpFrequency.Length > 0)
        {
            if (Random.value <= e.powerUpDropChance)
            {
                int ndx = Random.Range(0, S.powerUpFrequency.Length);
                eWeaponType pUpType = S.powerUpFrequency[ndx];

                GameObject go = Instantiate<GameObject>(S.prefabPowerUp);
                PowerUp pUp = go.GetComponent<PowerUp>();
                pUp.SetType(pUpType);
                pUp.transform.position = e.transform.position;
            }
        }
    }

    static public int SCORE => S != null ? S.score : 0;
    static public int HIGH_SCORE => S != null ? S.highScore : 0;
    static public bool IS_GAME_OVER => S != null && S.isGameOver;
}
