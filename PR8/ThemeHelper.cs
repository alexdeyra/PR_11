using System;
using System.Linq;
using System.Windows;

namespace PR8
{
    public static class ThemeHelper
    {
        private static readonly string[] _themePaths = {
            "/PR8;component/Styles/Colors/LightTheme.xaml",
            "/PR8;component/Styles/Colors/DarkTheme.xaml"
        };

        public static string CurrentTheme
        {
            get
            {
                try
                {
                    var theme = Properties.Settings.Default.ThemePath;
                    return string.IsNullOrEmpty(theme) ? _themePaths[0] : theme;
                }
                catch
                {
                    return _themePaths[0];
                }
            }
            set
            {
                try
                {
                    Properties.Settings.Default.ThemePath = value;
                    Properties.Settings.Default.Save();
                }
                catch { }
            }
        }

        public static void Apply(string themePath)
        {
            try
            {
                var newTheme = new ResourceDictionary { Source = new Uri(themePath, UriKind.Relative) };

                // Удаляем старые темы
                var dictionariesToRemove = Application.Current.Resources.MergedDictionaries
                    .Where(d => d.Source != null && _themePaths.Any(p => d.Source.OriginalString.Contains(p)))
                    .ToList();

                foreach (var dict in dictionariesToRemove)
                {
                    Application.Current.Resources.MergedDictionaries.Remove(dict);
                }

                // Добавляем новую тему
                Application.Current.Resources.MergedDictionaries.Add(newTheme);
                CurrentTheme = themePath;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка применения темы: {ex.Message}");
            }
        }

        public static void ApplySaved()
        {
            Apply(CurrentTheme);
        }

        public static void Toggle()
        {
            var newTheme = CurrentTheme == _themePaths[0] ? _themePaths[1] : _themePaths[0];
            Apply(newTheme);
        }
    }
}