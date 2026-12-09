using RestWithASPNET10.Data.DTO.V1;
using RestWithASPNET10.Model;

namespace RestWithASPNET10.Services
{
    public interface IBookService
    {
        BookDTO Create(BookDTO book);

        BookDTO FindById(long id);

        List<BookDTO> FindAll();

        BookDTO Update(BookDTO book);

        void Delete(long id);
    }
}
