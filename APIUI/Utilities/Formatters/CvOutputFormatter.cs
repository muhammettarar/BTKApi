using Entities.DataTransferObjects;
using Entities.Models;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.Net.Http.Headers;
using System.Text;

namespace APIUI.Utilities.Formatters
{
    // 1. CvOutputFormatter sınıfı, TextOutputFormatter sınıfından türetilmiştir. 
    // Bu sınıf, veriyi CSV formatında dışa aktarmak için özel bir formatlayıcı sağlar.
    public class CvOutputFormatter : TextOutputFormatter
    {
        // 2. CvOutputFormatter yapıcısı (constructor) formatlayıcının desteklediği medya türlerini ve kodlamaları tanımlar.
        public CvOutputFormatter()
        {
            // 3. SupportedMediaTypes listesine "text/csv" medya türü ekleniyor.
            // Bu, gelen isteğin CSV formatında olduğunu belirler.
            SupportedMediaTypes.Add(MediaTypeHeaderValue.Parse("text/csv"));

            // 4. Desteklenen kodlama türlerine UTF-8 ekleniyor.
            SupportedEncodings.Add(Encoding.UTF8);

            // 5. Desteklenen kodlama türlerine Unicode ekleniyor.
            SupportedEncodings.Add(Encoding.Unicode);
        }

        // 6. CanWriteType metodu, hangi türlerin yazılabileceğini kontrol eder.
        protected override bool CanWriteType(Type? type)
        {
            // 7. Eğer verilen tür (type), BookDto türünden veya BookDto türünden türetilmiş bir türse (veya BookDto listesi/collection'u ise), 
            // base sınıfın CanWriteType metoduna geçilir.
            if (typeof(BookDto).IsAssignableFrom(type) || typeof(IEnumerable<BookDto>).IsAssignableFrom(type))
            {
                return base.CanWriteType(type);
            }
            // 8. Aksi halde, false döndürülür ve bu türün yazılamayacağı anlamına gelir.
            return false;
        }

        // 9. FormatCsv adlı statik bir metot tanımlanmıştır. Bu metot, verilen BookDto nesnesini CSV formatında bir satır olarak formatlar.
        private static void FormatCsv(StringBuilder buffer, BookDto book)
        {
            // 10. BookDto'nun Id, Title ve Price alanları CSV formatında bir satır olarak buffer'a eklenir.
            buffer.AppendLine($"{book.Id},{book.Title},{book.Price}");
        }

        // 11. WriteResponseBodyAsync metodu, HTTP cevabına CSV formatındaki veriyi yazar.
        public override async Task WriteResponseBodyAsync(OutputFormatterWriteContext context, Encoding selectedEncoding)
        {
            // 12. HTTP yanıtı (response) alınır.
            var response = context.HttpContext.Response;

            // 13. StringBuilder nesnesi, CSV verilerini biriktirmek için kullanılır.
            var buffer = new StringBuilder();

            // 14. Eğer context.Object, BookDto nesnelerinin bulunduğu bir koleksiyon ise:
            if (context.Object is IEnumerable<BookDto>)
            {
                // 15. Her bir BookDto nesnesi için FormatCsv metodu çağrılır ve bu nesneler CSV formatında buffer'a eklenir.
                foreach (var book in (IEnumerable<BookDto>)context.Object)
                {
                    FormatCsv(buffer, book);
                }
            }
            else
            // 16. Eğer context.Object tek bir BookDto nesnesi ise:
            {
                // 17. Bu tek nesne CSV formatında buffer'a eklenir.
                FormatCsv(buffer, (BookDto)context.Object);
            }

            // 18. Biriktirilen tüm veriler, HTTP yanıtına yazılır.
            await response.WriteAsync(buffer.ToString());
        }
    }
}
