using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

public class OptionsMenu : MonoBehaviour
{
    [SerializeField] private GameObject optionsCanvas;
    [SerializeField] private TMP_Dropdown languageDropdown;
    [SerializeField] private GameObject creditsCanvas;

    private void Awake()
    {
        CloseCredits();
    }

    private const string LanguageKey = "SelectedLanguage";

    private readonly string[] languageCodes =
    {
        "en", "zh-Hans", "ja-JP", "es"
    };

    private IEnumerator Start()
    {
        optionsCanvas.SetActive(false);
        languageDropdown.interactable = false;

        languageDropdown.ClearOptions();
        languageDropdown.AddOptions(new List<string>
        {
            "English",
            "简体中文",
            "日本語",
            "Español"
        });

        yield return LocalizationSettings.InitializationOperation;

        string savedCode = PlayerPrefs.GetString(LanguageKey, "");

        if (!string.IsNullOrEmpty(savedCode))
        {
            var savedLocale =
                LocalizationSettings.AvailableLocales.GetLocale(savedCode);

            if (savedLocale != null)
                LocalizationSettings.SelectedLocale = savedLocale;
        }

        RefreshDropdown();

        languageDropdown.onValueChanged.AddListener(ChangeLanguage);
        languageDropdown.interactable = true;
    }

    public void OpenOptions()
    {
        CloseCredits();
        RefreshDropdown();
        optionsCanvas.SetActive(true);
    }

    public void CloseOptions()
    {
        optionsCanvas.SetActive(false);
    }

    public void OpenCredits()
    {
        if (creditsCanvas == null) return;

        CloseOptions();
        creditsCanvas.SetActive(true);

        var scrollRect = creditsCanvas.GetComponentInChildren<ScrollRect>();
        if (scrollRect != null)
        {
            Canvas.ForceUpdateCanvases();
            scrollRect.StopMovement();
            scrollRect.verticalNormalizedPosition = 1f;
        }
    }

    public void CloseCredits()
    {
        if (creditsCanvas != null)
            creditsCanvas.SetActive(false);
    }

    private void RefreshDropdown()
    {
        var currentLocale = LocalizationSettings.SelectedLocale;
        if (currentLocale == null)
            return;

        int index = System.Array.IndexOf(
            languageCodes, currentLocale.Identifier.Code);

        if (index >= 0)
            languageDropdown.SetValueWithoutNotify(index);
    }

    private void ChangeLanguage(int index)
    {
        if (index < 0 || index >= languageCodes.Length) return;

        var locale = LocalizationSettings.AvailableLocales.GetLocale(languageCodes[index]);

        if (locale == null) return;

        LocalizationSettings.SelectedLocale = locale;

        PlayerPrefs.SetString(LanguageKey, languageCodes[index]);
        PlayerPrefs.Save();
    }

    private void OnDestroy()
    {
        if (languageDropdown != null) languageDropdown.onValueChanged.RemoveListener(ChangeLanguage);
    }
}
