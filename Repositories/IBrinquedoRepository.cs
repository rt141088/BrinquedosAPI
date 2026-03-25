
using BrinquedosAPI.Models;

namespace BrinquedosAPI.Repositories;

public interface IBrinquedoRepository
{
    Task<List<Brinquedo>> GetAll();
    Task<Brinquedo?> GetById(int id);
    Task<Brinquedo> Add(Brinquedo brinquedo);
    Task Update(Brinquedo brinquedo);
    Task Delete(int id);
}
