using System.Collections;
using UnityEngine;

public abstract class Initializer : MonoBehaviour
{
    [SerializeField] private bool autoInit = false;
    [SerializeField] private CMSEntityPfb model;

    private void Awake()
    {
        if (!autoInit || model == null) return;
        Debug.Log((autoInit, model != null));

        Init(model.AsEntity());
    }
    public abstract void Init(CMSEntity model);
}
