using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public enum TimeState{
    Day,
    Night
}

public class TimeManager : MonoBehaviour
{
    public int DaysCount { get; private set; }

    public event Action OnRaidTime;
    public event Action OnDaySwitch;

    [SerializeField]
    private TextMeshProUGUI _timerText;
    [SerializeField]
    private Image _timeIconUI;
    [SerializeField]
    private Sprite[] _timeIcons;
    [SerializeField]
    private float _dayTime = 180f;
    [SerializeField]
    private float _nightTime = 120f;
    private float _remainingTime;

    [SerializeField]
    private SpriteRenderer _dayBackgroundSprite;
    [SerializeField]
    private SpriteRenderer[] _lightSprites;

    private TimeState _timeState;

    private bool _isSummoned = false;

    private void Start()
    {
        DaysCount = 1;
        _timeState = TimeState.Day;
        _remainingTime = _dayTime;
    }

    private void Update()
    {
        _remainingTime -= Time.deltaTime;

        ChangeBackground();

        if (_remainingTime <= 0)
        {
            _remainingTime = 0;

            SwitchDayNight();
        }

        SetupTimer();

        if(_timeState == TimeState.Night)
        {
            if (!_isSummoned)
            {
                OnRaidTime?.Invoke();
                _isSummoned = true;
            }
        }
    }

    private void SwitchDayNight()
    {
        if (_timeState == TimeState.Day)
        {
            _timeState = TimeState.Night;
            _remainingTime += _nightTime;
            _timeIconUI.sprite = _timeIcons[1];
        }
        else
        {
            _timeState = TimeState.Day;
            _remainingTime += _dayTime;
            _timeIconUI.sprite = _timeIcons[0];
            DaysCount++;
            _isSummoned = false;
        }

        OnDaySwitch?.Invoke();
    }

    private void SetupTimer()
    {
        int minutes = Mathf.FloorToInt(_remainingTime / 60);
        int seconds = Mathf.FloorToInt(_remainingTime % 60);
        _timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    private void ChangeBackground()
    {
        var color = _dayBackgroundSprite.color;

        if (_timeState == TimeState.Day)
        {
            if (_remainingTime < _dayTime/3)
            {
                color.a = _remainingTime / (_dayTime/3);
            }
        }
        else
        {
            if(_remainingTime < _nightTime/3)
            {
                color.a = ((_nightTime/3) - _remainingTime) / (_nightTime/3);
            }
        }

        _dayBackgroundSprite.color = color;

        //light applied
        foreach (SpriteRenderer light in _lightSprites)
        {
            light.color = color;
        }
    }

    public TimeState GetDayState()
    {
        return _timeState;
    }
}
