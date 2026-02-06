using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.RequestFeatures
{
    public class MetaData
    {
        public int CurrentPage { get; set; } //Hangi Sayfadayız?
        public int TotalPage { get; set; } //Toplam Kaç Sayfa Var
        public int PageSize { get; set; } //Her sayfada Gösterilecek Kayıt
        public int TotalCount { get; set; } //Toplam Kayıt Sayısı


        //Logic -- readonly ifade dedi hoca bir de buraya
        public bool HasPrevious => CurrentPage > 1; //Bundan Önce Bir Sayfa Var mı?
        public bool HasPage => CurrentPage < TotalPage; //Bundan Sonrakinde Sayfa Var mı?
    }
}