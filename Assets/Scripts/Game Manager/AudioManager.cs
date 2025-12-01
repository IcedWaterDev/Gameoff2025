using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField]
    private TimeManager _timeManager;
    [SerializeField]
    private AudioSource _dayBGMSource;
    [SerializeField]
    private AudioSource _nighBGMSource;

    private void Start()
    {
        _timeManager.OnDaySwitch += SwitchBGM;
    }

    private void OnDestroy()
    {
        _timeManager.OnDaySwitch -= SwitchBGM;
    }

    private void SwitchBGM()
    {
        if(_timeManager.GetDayState() == TimeState.Day)
        {
            _dayBGMSource.Play();
            _nighBGMSource.Stop();
        }
        else
        {
            _dayBGMSource.Stop();
            _nighBGMSource.Play();
        }
    }
}
