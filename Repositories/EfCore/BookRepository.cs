using Entities.Models;
using Entities.RequestFeatures;
using Microsoft.EntityFrameworkCore;
using Repositories.Contracts;
using Repositories.EfCore.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.EfCore
{
    public sealed class BookRepository : RepositoryBase<Book>, IBookRepository
    {
        public BookRepository(RepositoryContext repositoryContext) : base(repositoryContext)
        {

        }

        public void CreateOneBook(Book book) => Create(book);

        public void DeleteOneBook(Book book) => Delete(book);

        public async Task<PagedList<Book>> GetAllBooksAsync(BookParameters bookParameters, bool trackChanges)
        {
            var books = await
            //FindByCondition(b =>
            //((b.Price >= bookParameters.MinPrice) && (b.Price <= bookParameters.MaxPrice)), trackChanges)
            FindAll(trackChanges)
            .FilterBooks(bookParameters.MinPrice, bookParameters.MaxPrice)
            .Search(bookParameters.SearchTerm)
            .Sort(bookParameters.OrderBy)
            .ToListAsync();
            return PagedList<Book> //static oldugu icin dogrudan erisim Ctor değil BU!
                .ToPagedList(books, bookParameters.PageNumber, bookParameters.PageSize);
        }


        public async Task<Book> GetOneBookByIdAsync(int id, bool trackChanges) =>
           await FindByCondition(b => b.Id.Equals(id), trackChanges)
            .FirstOrDefaultAsync();


        public void UpdateOneBook(Book book) => Update(book);

    }
}