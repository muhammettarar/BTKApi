using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.RequestFeatures
{
    public class PagedList<T> : List<T>
    {
        public MetaData MetaData { get; set; }
        public PagedList(List<T> items, int count, int pageNumber, int PageSize)
        {
            MetaData = new MetaData()
            {
                TotalCount = count, //Toplam Kayıt Sayısı 
                PageSize = PageSize, //Veri Sayısı Sayfa Bazında 
                CurrentPage = pageNumber, //Hangi Sayfadayız?
                TotalPage = (int)Math.Ceiling(count / (double)PageSize) //Toplam Kaç Sayfa var
            };
            AddRange(items);
        }
        public static PagedList<T> ToPagedList(IEnumerable<T> source, int pageNumber, int pageSize)
        {
            var count = source.Count();
            var items = source
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();
            return new PagedList<T>(items, count, pageNumber, pageSize);
        }
    }
}