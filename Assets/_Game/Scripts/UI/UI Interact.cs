using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class UIInteract : MonoBehaviour
{
    [SerializeField] InteractionSystem _system;
    [SerializeField] GameObject _visuel;
    void Start()
    {
        if (_visuel != null)
            _visuel.SetActive(false);
    }

    public void Bind(InteractionSystem system)
    {
        _system = system;

        if (_visuel != null && _system == null)
            _visuel.SetActive(false);
    }

    void Update()
    {
        if (_visuel == null)
            return;

        _visuel.SetActive(_system != null && _system._target != null);
    }
}
