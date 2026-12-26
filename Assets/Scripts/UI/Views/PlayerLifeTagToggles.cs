using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerLifeTagToggles : MonoBehaviour
{
    [SerializeField] private Toggle cityToggle;
    [SerializeField] private Toggle townToggle;
    [SerializeField] private Toggle seaToggle;
    [SerializeField] private Toggle sewingToggle;

    public event Action Changed;

    private void Awake()
    {
        cityToggle.onValueChanged.AddListener(OnToggleChanged);
        townToggle.onValueChanged.AddListener(OnToggleChanged);
        seaToggle.onValueChanged.AddListener(OnToggleChanged);
        sewingToggle.onValueChanged.AddListener(OnToggleChanged);
    }

    public void SetTags(List<PlayerLifeTag> tags)
    {
        cityToggle.SetIsOnWithoutNotify(tags.Contains(PlayerLifeTag.Ciudad));
        townToggle.SetIsOnWithoutNotify(tags.Contains(PlayerLifeTag.Pueblo));
        seaToggle.SetIsOnWithoutNotify(tags.Contains(PlayerLifeTag.Mar));
        sewingToggle.SetIsOnWithoutNotify(tags.Contains(PlayerLifeTag.Costura));
    }

    public List<PlayerLifeTag> GetTags()
    {
        List<PlayerLifeTag> tags = new List<PlayerLifeTag>();

        if(cityToggle.isOn) tags.Add(PlayerLifeTag.Ciudad);
        if(townToggle.isOn) tags.Add(PlayerLifeTag.Pueblo);
        if(seaToggle.isOn) tags.Add(PlayerLifeTag.Mar);
        if(sewingToggle.isOn) tags.Add(PlayerLifeTag.Costura);

        return tags;
    }

    private void OnToggleChanged(bool isOn)
    {
        Changed?.Invoke();
    }
}
