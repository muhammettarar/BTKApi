namespace Entities.RequestFeatures
{
    public class BookParameters : RequestParameters
    {
        public uint MinPrice { get; set; } //uint pozitif sayılar yani ushort basında u var ise Pozitif
        public uint MaxPrice { get; set; } = 1000; //Default değeri 1000 ayarladık.
        public bool ValidPriceRange => MaxPrice > MinPrice; //Kontrol yaptk get yani readonly oldu
        public string? SearchTerm { get; set; }

        public BookParameters()
        {
            OrderBy = "id";
        }
    }
}