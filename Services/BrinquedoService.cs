
using BrinquedosAPI.Models;
using BrinquedosAPI.Repositories;
using BrinquedosAPI.DTOs;

namespace BrinquedosAPI.Services;

public class BrinquedoService : IBrinquedoService
{
    private readonly IBrinquedoRepository _repo;

    public BrinquedoService(IBrinquedoRepository repo)
    {
        _repo = repo;
    }

    public Task<List<Brinquedo>> GetAll() => _repo.GetAll();

    public Task<Brinquedo?> GetById(int id) => _repo.GetById(id);

    public async Task<Brinquedo> Create(BrinquedoDTO dto)
    {
        var brinquedo = new Brinquedo
        {
            Nome = dto.Nome,
            Tipo = dto.Tipo,
            Classificacao = dto.Classificacao,
            Tamanho = dto.Tamanho,
            Preco = dto.Preco
        };

        return await _repo.Add(brinquedo);
    }

    public async Task Update(int id, BrinquedoDTO dto)
    {
        var brinquedo = new Brinquedo
        {
            Id = id,
            Nome = dto.Nome,
            Tipo = dto.Tipo,
            Classificacao = dto.Classificacao,
            Tamanho = dto.Tamanho,
            Preco = dto.Preco
        };

        await _repo.Update(brinquedo);
    }

    public Task Delete(int id) => _repo.Delete(id);
}
