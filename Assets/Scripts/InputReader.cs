using System;
using UnityEngine;

public class InputReader : MonoBehaviour
{
    private const KeyCode SwingKey = KeyCode.Space;
    private const KeyCode CatapultFireKey = KeyCode.E;
    private const KeyCode CatapultReloadKey = KeyCode.R;
    
    public event Action SwingPushed;
    public event Action CatapultFired;
    public event Action CatapultReloaded;
    
    private void Update()
    {
        CheckSwingInput();
        CheckCatapultInput();
    }
    
    private void CheckSwingInput()
    {
        if (Input.GetKeyDown(SwingKey))
        {
            SwingPushed?.Invoke();
        }
    }

    private void CheckCatapultInput()
    {
        if (Input.GetKeyDown(CatapultFireKey))
        {
            CatapultFired?.Invoke();
        }

        if (Input.GetKeyDown(CatapultReloadKey))
        {
            CatapultReloaded?.Invoke();
        }
    }
}
