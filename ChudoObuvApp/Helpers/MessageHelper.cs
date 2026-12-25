using System.Windows;

namespace ChudoObuvApp.Helpers
{
    public static class MessageHelper
    {
        public static void ShowInfo(string message)
        {
            MessageBox.Show(message, "Чудо Обувь — Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public static void ShowError(string message)
        {
            MessageBox.Show(message, "Чудо Обувь — Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        public static void ShowWarning(string message)
        {
            MessageBox.Show(message, "Чудо Обувь — Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        public static bool Confirm(string message)
        {
            return MessageBox.Show(message, "Чудо Обувь — Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes;
        }
    }
}
