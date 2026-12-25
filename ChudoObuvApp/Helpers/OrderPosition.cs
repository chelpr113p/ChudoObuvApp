namespace ChudoObuvApp.Helpers
{
    public class OrderPosition
    {
        public int КодСклада { get; set; }
        public string Наименование { get; set; }
        public string Производство { get; set; }
        public decimal Размер { get; set; }
        public int ЦенаЗаПару { get; set; }
        public int Количество { get; set; }
        public int Доступно { get; set; }
        public int Сумма
        {
            get
            {
                return Количество * ЦенаЗаПару;
            }
        }
        public string НазваниеПозиции
        {
            get
            {
                return $"{Наименование} ({Производство}), размер {Размер:0.##}";
            }
        }
    }
}
