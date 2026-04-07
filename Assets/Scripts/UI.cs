using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UI : MonoBehaviour
{
    public PlayerMovement movement;

    public void OnLeftDown() => movement.SetMove(-1);
    public void OnRightDown() => movement.SetMove(1);
    public void OnRelease() => movement.SetMove(0);

    public void OnJump() => movement.SetJump(true);

    private float move;
    private bool jump;
    
    private void Update()
    {
        move = 0;
        jump = false;

        if (Input.touchCount > 0)
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);

                if (touch.phase == TouchPhase.Began || touch.phase == TouchPhase.Moved)
                {
                    if (touch.position.x < Screen.width * 0.5f)
                    {
                        move = -1f + (touch.position.x / (Screen.width * 0.5f)) * 2f;
                    }
                    else
                    {
                        jump = true;
                    }
                }
            }
            
            movement.SetMove(move);

            if (jump)
            {
                movement.SetJump(true);
            }
        }
    }
}
