using ChudoObuvApp.Helpers;
using System.Collections.Generic;
using System.Windows;

namespace ChudoObuvApp
{
    public partial class App : Application
    {
        public static Пользователи CurrentUser { get; set; }

        public static List<OrderPosition> CurrentOrder { get; } = new List<OrderPosition>();

        public static string RoleName
        {
            get
            {
                if (CurrentUser == null)
                    return "Гость";
                if (CurrentUser.Роли == null)
                    return "Авторизованный пользователь";
                return CurrentUser.Роли.роль;
            }
        }

        public static bool IsManager
        {
            get
            {
                return RoleName == "Менеджер" || IsAdmin;
            }
        }

        public static bool IsAdmin
        {
            get
            {
                return RoleName == "Администратор";
            }
        }
    }
}
