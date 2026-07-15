using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum PowerUpType
{
    Meteor,
    SummonHelpers
}

public class PowerUpButtonUI : MonoBehaviour
{
    public Button button;
    public TMP_Text cooldownText;
    public Image cooldownFill;
    public PowerUpType powerUpType;
    public PowerUpManager manager;

    private void Reset()
    {
        button = GetComponent<Button>();
    }

    private void OnEnable()
    {
        if (button == null)
        {
            button = GetComponent<Button>();
        }

        if (button != null)
        {
            button.onClick.AddListener(HandleClick);
        }

        UpdateCooldownUI();
    }

    private void OnDisable()
    {
        if (button != null)
        {
            button.onClick.RemoveListener(HandleClick);
        }
    }

    private void Update()
    {
        UpdateCooldownUI();
    }

    private void HandleClick()
    {
        if (manager == null)
        {
            return;
        }

        if (powerUpType == PowerUpType.Meteor)
        {
            manager.ActivateMeteor();
        }
        else if (powerUpType == PowerUpType.SummonHelpers)
        {
            manager.ActivateSummonHelpers();
        }
    }

    private void UpdateCooldownUI()
    {
        float remaining = GetRemainingCooldown();
        float progress = GetCooldownProgress();
        bool ready = remaining <= 0f;

        if (button != null)
        {
            button.interactable = ready && manager != null;
        }

        if (cooldownText != null)
        {
            cooldownText.text = ready ? string.Empty : Mathf.CeilToInt(remaining).ToString();
        }

        if (cooldownFill != null)
        {
            cooldownFill.fillAmount = progress;
        }
    }

    private float GetRemainingCooldown()
    {
        if (manager == null)
        {
            return 0f;
        }

        if (powerUpType == PowerUpType.Meteor && manager.meteorPowerUp != null)
        {
            return manager.meteorPowerUp.RemainingCooldown;
        }

        if (powerUpType == PowerUpType.SummonHelpers && manager.summonHelpersPowerUp != null)
        {
            return manager.summonHelpersPowerUp.RemainingCooldown;
        }

        return 0f;
    }

    private float GetCooldownProgress()
    {
        if (manager == null)
        {
            return 0f;
        }

        if (powerUpType == PowerUpType.Meteor && manager.meteorPowerUp != null)
        {
            return manager.meteorPowerUp.CooldownProgress;
        }

        if (powerUpType == PowerUpType.SummonHelpers && manager.summonHelpersPowerUp != null)
        {
            return manager.summonHelpersPowerUp.CooldownProgress;
        }

        return 0f;
    }
}
