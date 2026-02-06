using AutoMapper;
using Entities.DataTransferObjects;
using Entities.Exceptions;
using Entities.Models;
using Entities.RequestFeatures;
using NLog;
using Repositories.Contracts;
using Services.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Reflection.Metadata.BlobBuilder;

namespace Services
{
    public class BookManager : IBookService
    {
        private readonly IRepositoryManager _manager;
        private readonly ILoggerService _logger;
        private readonly IMapper _mapper;
        private IRepositoryManager repositoryManager;
        private ILoggerService logger;



        public BookManager(IRepositoryManager manager, ILoggerService logger, IMapper mapper)
        {
            _manager = manager;
            _logger = logger;
            _mapper = mapper;
        }

        public Book CreateOneBook(Book book)
        {
            _manager.Book.CreateOneBook(book);
            _manager.Save();
            return book;
        }

        public void DeleteOneBook(int id, bool trackChanges)
        {
            var entity = _manager.Book.GetOneBookByIdAsync(id, trackChanges);
            if (entity is null)
            {
                string message = $"The book with id {id} could not found";
                _logger.LogInfo(message);
                throw new Exception(message);
            }

            _manager.Save();
        }

        public async Task<(IEnumerable<Book> books, MetaData metaData)> GetAllBooks(BookParameters bookParameters, bool trackChanges)
        {
            if (!bookParameters.ValidPriceRange)
                throw new PriceOutofRangeBadRequestException();
            
                var booksWithMetaData = await _manager.Book.GetAllBooksAsync(bookParameters, trackChanges);
                return (booksWithMetaData, booksWithMetaData.MetaData);
        }

        public async Task<Book> GetOneBookbYID(int id, bool trackChanges)
        {
            return await _manager.Book.GetOneBookByIdAsync(id, trackChanges);
        }

        public async void UpdateOneBook(int id, BookDtoForUpdate book, bool trackChanges)
        {
            var values = await _manager.Book.GetOneBookByIdAsync(id, trackChanges);

            //values.Price = book.Price;
            //values.Title = book.Title;
            //Böyle tek tek değer ataması yapmaktansa mapper ile direkt
            //tek bir satırda atamasını yaptık WOWWWW! YENİ FARK ETTİM!
            values = _mapper.Map<Book>(book);

            _manager.Book.Update(values);
            _manager.Save();
        }
    }
}
