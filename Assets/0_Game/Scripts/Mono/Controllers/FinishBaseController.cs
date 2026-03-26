using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FinishBaseController : MonoBehaviour
{
    [SerializeField] private Material _material;
    [SerializeField] private float _fillSpeed;
    private float _fillAmount;
    private static readonly float INITIAL_FILL_AMOUNT = 360f;

    private Tween _fillTween;

    private void Start()
    {
        _fillAmount = INITIAL_FILL_AMOUNT;
        _material.SetFloat("_Arc1", _fillAmount);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.parent.TryGetComponent(out HoleController hole))
        {

        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.transform.parent.TryGetComponent(out HoleController hole) && HoleManager.Instance.currentHoleIndex == hole.index)
        {
            _fillAmount -= _fillSpeed * Time.deltaTime;

            _material.SetFloat("_Arc1", _fillAmount);

            if (_fillAmount <= 0f)
            {
                enabled = false;
                GameManager.Instance.inGameEventChannel.RaiseNextLevelRequestEvent();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.transform.parent.TryGetComponent(out HoleController hole))
        {
            _fillAmount = INITIAL_FILL_AMOUNT;
            _material.SetFloat("_Arc1", _fillAmount);
        }
    }

    private void OnDestroy()
    {
        _fillAmount = INITIAL_FILL_AMOUNT;
        _material.SetFloat("_Arc1", _fillAmount);
    }
}
