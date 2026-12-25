using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ChudoObuvApp.Helpers
{
    public static class CatalogHelper
    {
        /// <summary>
        /// Загружает каталог и применяет скидку 25% к моделям без заказов в предыдущем календарном месяце.
        /// </summary>
        public static List<Товары> LoadProducts(ChudoObuvEntities db, DateTime? onDate = null)
        {
            DateTime date = onDate ?? DateTime.Today;
            DateTime monthStart = new DateTime(date.Year, date.Month, 1).AddMonths(-1);
            DateTime monthEnd = new DateTime(date.Year, date.Month, 1);

            List<Товары> products = db.Товары
                .Include("Категории")
                .Include("Производства")
                .Include("Товары_на_складе.Размеры")
                .ToList();

            List<int> orderedStockIds = db.Состав_заказа
                .Where(s => s.Заказы.дата_заказа >= monthStart && s.Заказы.дата_заказа < monthEnd)
                .Select(s => s.id_товара_на_складе)
                .Distinct()
                .ToList();

            foreach (Товары product in products)
            {
                bool hasOrders = product.Товары_на_складе.Any(s => orderedStockIds.Contains(s.id_товара_на_складе));
                product.СкидкаПроцент = hasOrders ? 0 : 25;
            }
            return products;
        }

    
        public static int GetUnitPrice(ChudoObuvEntities db, Товары product, DateTime date)
        {
            DateTime monthStart = new DateTime(date.Year, date.Month, 1).AddMonths(-1);
            DateTime monthEnd = new DateTime(date.Year, date.Month, 1);

            List<int> stockIds = db.Товары_на_складе
                .Where(s => s.id_товара == product.id_товара)
                .Select(s => s.id_товара_на_складе)
                .ToList();

            bool hasOrders = db.Состав_заказа.Any(s => stockIds.Contains(s.id_товара_на_складе)
                && s.Заказы.дата_заказа >= monthStart
                && s.Заказы.дата_заказа < monthEnd);

            int discount = hasOrders ? 0 : 25;
            return product.цена * (100 - discount) / 100;
        }

        public static int NextOrderId(ChudoObuvEntities db)
        {
            return (db.Заказы.Max(z => (int?)z.id_заказа) ?? 0) + 1;
        }

        public static int NextOrderItemId(ChudoObuvEntities db)
        {
            return (db.Состав_заказа.Max(s => (int?)s.id_товара_в_заказе) ?? 0) + 1;
        }
    }
}
