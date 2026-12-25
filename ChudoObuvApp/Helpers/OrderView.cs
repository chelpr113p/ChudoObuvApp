using System;

namespace ChudoObuvApp.Helpers
{
    public class OrderView
    {
        public int НомерЗаказа { get; set; }
        public DateTime ДатаЗаказа { get; set; }
        public string ФИОКлиента { get; set; }
        public int Сумма { get; set; }
        public string Заголовок
        {
            get
            {
                return $"Заказ №{НомерЗаказа} от {ДатаЗаказа:dd.MM.yyyy} — {ФИОКлиента} — {Сумма:N0} ₽";
            }
        }
    }
}
