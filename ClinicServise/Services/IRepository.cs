using ClinicServise.Models;

namespace ClinicServise.Services
{
    public interface IRepository<T, TId>
    {
        int Create(T item);
        int Update(T item);
        int Delete(TId id);

        T GetById(TId id);
        List<Client> GetAll();

    }
}
