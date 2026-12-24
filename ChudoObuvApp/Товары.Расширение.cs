using System.Linq;

namespace ChudoObuvApp
{
    public partial class Товары
    {
        public int ОбщееКоличество
        {
            get
            {
                if (Товары_на_складе == null)
                    return 0;
                return Товары_на_складе.Sum(t => t.количество_на_складе);
            }
        }

        public string НаличиеТекст
        {
            get
            {
                if (ОбщееКоличество <= 3)
                    return "Мало";
                else
                    return "Много";
            }
        }
    }
}
