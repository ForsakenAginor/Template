using System;
using Lean.Localization;
using Source.Scripts.DI.Services.Boot;

namespace Source.Scripts.Localization
{
    public sealed class LanguageChanger
    {
        private readonly LeanLocalization _localization;
        private readonly SaveDataProvider _provider;

        public LanguageChanger(LeanLocalization localization, SaveDataProvider provider)
        {
            _localization = localization;
            _provider = provider;
        }

        public void ApplySavedLanguage()
        {
            string language = _provider.PlayerSavedData.GameSettings.SelectedLanguage;

            SetLanguage(language switch
            {
                nameof(LanguageType.Russian) => LanguageType.Russian,
                nameof(LanguageType.Turkish) => LanguageType.Turkish,
                _ => LanguageType.English
            });
        }

        public void SetLanguageByCode(string code)
        {
            string language = code?.Trim().ToLowerInvariant();
            int separator = language?.IndexOf('-') ?? -1;

            if (separator > 0)
                language = language.Substring(0, separator);

            SetLanguage(language switch
            {
                "ru" or "be" or "kk" or "uz" or "uk" => LanguageType.Russian,
                "tr" => LanguageType.Turkish,
                _ => LanguageType.English
            });
        }

        public void SetLanguage(LanguageType type)
        {
            string language = type switch
            {
                LanguageType.English => nameof(LanguageType.English),
                LanguageType.Russian => nameof(LanguageType.Russian),
                LanguageType.Turkish => nameof(LanguageType.Turkish),
                _ => throw new ArgumentOutOfRangeException(nameof(type))
            };

            _localization.SetCurrentLanguage(language);
            LeanLocalization.UpdateTranslations();
            _provider.PlayerSavedData.GameSettings.SelectedLanguage = language;
        }
    }
}
