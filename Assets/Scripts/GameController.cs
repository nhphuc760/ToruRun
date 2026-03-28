using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameController : Singleton<GameController>
{
    // Start is called before the first frame update
    public GameObject[] playerPrefabs;
    public Transform curPlayer;
    public static float magnetCoolDown;
    public static float cloverCoolDown;
    bool m_isGameOver = false;
    bool m_magnetActive = false;
    bool m_cloverActive = false;
    int m_score;
    float m_gameSpeed = 5f;

    enum State
    {
        TOROWHITE,
        TOROBLUE,
        TOROGREY
    };
    State m_state;

    [Header("Clover")]
    public GameObject CloverUI;
    public LayerMask maskObstacle;
    public Image timeBarClover;
    public GameObject ProtectShield;

    [Header("Magnet")]
    public float magnetRadius = 5f;
    public float magnetSuction = 5f;
    public GameObject MagnetUI;
    public Image timeBarMagnet;
    public GameObject magnetSuctionVFX;


    public LayerMask maskSoot;
    

    public bool IsGameOver { get => m_isGameOver; set => m_isGameOver = value; }
    public bool MagnetActive { get => m_magnetActive; set => m_magnetActive = value; }
    public bool CloverActive { get => m_cloverActive; set => m_cloverActive = value; }
    public int Score { get => m_score; set => m_score = value; }
    public float GameSpeed { get => m_gameSpeed; set => m_gameSpeed = value; }
    public int Tmp { get => tmp; set => tmp = value; }

    public override void Awake()
    {
        MakeSingleton(false);
        Application.targetFrameRate = 60;
    }
    int tmp;
    public override void Start()
    {
       
        if (playerPrefabs != null && playerPrefabs.Length > 0)
        {
            GameObject player = Instantiate(playerPrefabs[0]);
            curPlayer = player.transform;
        }
        m_score = 0;
        tmp = 0;
    }
    // Update is called once per frame
    void Update()
    {
        if(tmp == 50)
        {
            m_gameSpeed += 0.1f;
            tmp = 0;
        }
        if (m_score == 100 && m_state == State.TOROWHITE)
        {        
            m_gameSpeed += 0.5f;
            Vector3 pos = curPlayer.position;
            Vector2 velocity = curPlayer.gameObject.GetComponent<Rigidbody2D>().velocity;
            Destroy(curPlayer.gameObject);
            GameObject toroBlue = Instantiate(playerPrefabs[1]);
            toroBlue.transform.position = pos;
            toroBlue.GetComponent<Rigidbody2D>().velocity = velocity;
            curPlayer = toroBlue.transform;
            m_state = State.TOROBLUE;
        }
        if (m_score == 500 && m_state == State.TOROBLUE)
        {
            m_gameSpeed += 0.5f;
            Vector3 pos = curPlayer.position;
            Vector2 velocity = curPlayer.gameObject.GetComponent<Rigidbody2D>().velocity;
            Destroy(curPlayer.gameObject);
            GameObject toroGrey = Instantiate(playerPrefabs[2]);
            toroGrey.transform.position = pos;
            toroGrey.GetComponent<Rigidbody2D>().velocity = velocity;
            curPlayer = toroGrey.transform;
            m_state = State.TOROGREY;
        }
        if (m_cloverActive)
        {
            cloverCoolDown -= Time.deltaTime;
            ProtectShield.transform.position = curPlayer.transform.position;
            if (cloverCoolDown <= 0f)
            {
                CloverUI.SetActive(false);
                ProtectShield.SetActive(false);
                m_cloverActive = false;
                return;
            }       
            timeBarClover.fillAmount = cloverCoolDown/Clover.coolDown;
            Collider2D obstacle = Physics2D.OverlapCircle(curPlayer.position, 1.05f, maskObstacle);
            if (obstacle != null)
            {
                obstacle.gameObject.transform.SetParent(null);
                ObjectPoolManager.Ins.ReturnToPool(obstacle.gameObject);
            }
        }
        if (m_magnetActive)
        {
            magnetCoolDown -= Time.deltaTime;
            magnetSuctionVFX.transform.position = curPlayer.transform.position;
            if(magnetCoolDown <= 0f)
            {
                magnetSuctionVFX.SetActive(false);
                MagnetUI.SetActive(false);
                m_magnetActive = false;
            }
            timeBarMagnet.fillAmount = magnetCoolDown / Magnet.coolDown;
            Collider2D[] soot = Physics2D.OverlapCircleAll(curPlayer.position, magnetRadius, maskSoot);
            foreach (var item in soot)
            {
                Vector3 direction = (curPlayer.position - item.transform.position).normalized;
                item.transform.position += direction * magnetSuction * Time.deltaTime;
            }
        }
    }
    
}
