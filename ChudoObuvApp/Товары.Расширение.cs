using System.Linq;

namespace ChudoObuvApp
{
    public partial class Товары
    {
        public int СкидкаПроцент { get; set; }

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
                if (ОбщееКоличество <= 5)
                    return "Мало";
                return "Много";
            }
        }

        public bool ТребуетПодсветки
        {
            get
            {
                return ОбщееКоличество <= 3;
            }
        }

        public int ЦенаСоСкидкой
        {
            get
            {
                return цена * (100 - СкидкаПроцент) / 100;
            }
        }

        public bool ЕстьСкидка
        {
            get
            {
                return СкидкаПроцент > 0;
            }
        }
    }
}
