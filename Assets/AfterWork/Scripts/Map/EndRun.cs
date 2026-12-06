using System;
using UnityEngine;

public class EndRun : MonoBehaviour
{
    private Transform playerTransform;

    public event EventHandler<EventArgs> RunEnded;

    private void Awake()
    {
        enabled = false;
    }
    public void Init(Transform playerTransform)
    {
        this.playerTransform = playerTransform;

        enabled = true;
    }

    void Update()
    {
        if (playerTransform.position.x >= transform.position.x)
        {
            RunEnded?.Invoke(this, new EventArgs());
        }
    }
}
