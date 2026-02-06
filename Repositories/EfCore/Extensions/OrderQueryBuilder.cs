using Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Dynamic.Core;

namespace Repositories.EfCore.Extensions
{
    //Sıralama, Tümü için genel sınıf
    public static class OrderQueryBuilder
    {
        public static String CreateOrderQuery<T>(String orderByQueryString)
        {
            var orderParams = orderByQueryString.Trim().Split(',');   //orderParams queryString'den gelen alanları alacak!

            var propertyInfos = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance); //Book Clası'nın proplarını aldık.

            var orderQueryBuilder = new StringBuilder();

            //1-Eşleştirme Geliyor!!!
            //2-foreach amacı title ascending, price descending, id ascending, son virgülde kalkacak
            foreach (var param in orderParams)
            {
                if (string.IsNullOrWhiteSpace(param))
                {
                    continue;
                }
                var propertyFromQueryName = param.Split(' ')[0];

                var objetProperty = propertyInfos.FirstOrDefault(pi => pi.Name.Equals(propertyFromQueryName,
                    StringComparison.InvariantCultureIgnoreCase));

                if (objetProperty is null)
                    continue;

                var direction = param.EndsWith(" desc") ? "descending" : "ascending";
                                                               //mesela int tarzı olabilir o yüzden çevirim
                orderQueryBuilder.Append($"{objetProperty.Name.ToString()} {direction},"); //virgül nesneleri ayırmak için
            }
            var orderQuery = orderQueryBuilder.ToString().TrimEnd(',', ' ');

            return orderQuery;
        }
    }
}