using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GamePadController : Singleton<GamePadController>
{
    bool m_jump;
    bool m_fly;
    bool m_downStair;
    //public bool isOnMobile = false;
    public bool Jump { get => m_jump; set => m_jump = value; }
    public bool Fly { get => m_fly; set => m_fly = value; }
    public bool DownStair { get => m_downStair; set => m_downStair = value; }
    //public bool isOnMobile;

    [Header("Setting On Mobile")]
    private Vector2 touchStartPos;
    //private bool isHolding = false;
    //[SerializeField] float swipeThreshold = 100f;
    public override void Awake()
    {
        MakeSingleton(false);
    }
    private void Update()
    {
        if (!GameController.Ins.IsGameOver)
        {
            PCHandle();
            //}else 
            //MobileHandle();
        }
        void PCHandle()
        {
            m_jump = (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow));
            m_fly = (Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow));
            m_downStair = (Input.GetKeyDown(KeyCode.S) || Input.GetKey(KeyCode.DownArrow));
        }
        //void MobileHandle()
        //{
        //    m_jump = false;
        //    m_downStair = false;

        //    if (Input.touchCount == 0)
        //    {
        //        m_fly = false;
        //        return;
        //    }

        //    Touch touch = Input.GetTouch(0);

        //    switch (touch.phase)
        //    {
        //        case TouchPhase.Began:
        //            touchStartPos = touch.position;
        //            isHolding = true;


        //            if (Mathf.Abs(touch.position.y - touchStartPos.y) < swipeThreshold)
        //            {
        //                m_jump = true;  
        //                m_fly = true;  
        //            }
        //            break;

        //        case TouchPhase.Moved:
        //        case TouchPhase.Stationary:
        //            if (isHolding)
        //            {
        //                Vector2 delta = touch.position - touchStartPos;


        //                if (delta.y < -swipeThreshold && Mathf.Abs(delta.y) > Mathf.Abs(delta.x))
        //                {
        //                    m_downStair = true;   
        //                    m_fly = false;      
        //                    isHolding = false;   
        //                }
        //            }
        //            break;

        //        case TouchPhase.Ended:
        //        case TouchPhase.Canceled:
        //            m_fly = false; 
        //            isHolding = false; 
        //            break;
        //    }
        //}
    }
}
