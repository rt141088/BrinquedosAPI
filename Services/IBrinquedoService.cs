
using BrinquedosAPI.Models;
using BrinquedosAPI.DTOs;

namespace BrinquedosAPI.Services;

public interface IBrinquedoService
{
    Task<List<Brinquedo>> GetAll();
    Task<Brinquedo?> GetById(int id);
    Task<Brinquedo> Create(BrinquedoDTO dto);
    Task Update(int id, BrinquedoDTO dto);
    Task Delete(int id);
}
