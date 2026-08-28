using UnityEngine;
using UnityEngine.Localization.Settings;
using System.Collections;

public class LanguageManager : MonoBehaviour
{
    private bool isChangingLanguage = false;

    public void SetJapanese()
    {
        if (!isChangingLanguage)
        {
            StartCoroutine(ChangeLanguage("ja"));
        }
    }

    public void SetEnglish()
    {
        if (!isChangingLanguage)
        {
            StartCoroutine(ChangeLanguage("en"));
        }
    }

    private IEnumerator ChangeLanguage(string localeCode)
    {
        isChangingLanguage = true;

        // Localizationの初期化完了を待つ
        yield return LocalizationSettings.InitializationOperation;

        var locale =
            LocalizationSettings.AvailableLocales.GetLocale(localeCode);

        if (locale != null)
        {
            LocalizationSettings.SelectedLocale = locale;

            // 選択言語を保存
            PlayerPrefs.SetString(
                "Language",
                localeCode
            );

            PlayerPrefs.Save();
        }

        isChangingLanguage = false;
    }
}
