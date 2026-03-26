using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputManager : Singleton<InputManager>
{
    public bool isActive = true;
    private void Update()
    {
        if (isActive)
        {
            if (Input.GetMouseButtonDown(0))
            {
                GameManager.Instance.inGameEventChannel.RaiseMouseDownEvent();
            }
        }
    }
}
