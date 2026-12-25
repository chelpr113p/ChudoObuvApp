namespace ChudoObuvApp.Helpers
{
    public class SizeOption
    {
        public int КодСклада { get; set; }
        public decimal Размер { get; set; }
        public int Остаток { get; set; }
        public string Надпись
        {
            get
            {
                return $"Размер {Размер:0.##} — доступно {Остаток} пар";
            }
        }
    }
}
