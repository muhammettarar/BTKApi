
namespace Entities.RequestFeatures
{
    //ORTAK ÖZELLİKLER SINIFI! PAGİNATİON - FİLTERİNG 
    public abstract class RequestParameters
    {
        const int maxPageSize = 50; //Maksimum kullanıcıya 50 değer göstericez const ile sabiltedik!
        //Auto-implemnted property 
        public int PageNumber { get; set; } //Sayfa No

        //fullprop 
        private int _pageSize;
        public int s44; // Property olunca api'de değer bekliyor.
        public int PageSize //Sayfadaki Veri Sayısı (Max 50)
        {
            get { return _pageSize; }
            set { _pageSize = value > maxPageSize ? maxPageSize : value; }
        }

        public string? OrderBy { get; set; }

    }
}