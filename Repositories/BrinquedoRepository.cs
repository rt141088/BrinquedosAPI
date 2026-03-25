
using BrinquedosAPI.Data;
using BrinquedosAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BrinquedosAPI.Repositories;

public class BrinquedoRepository : IBrinquedoRepository
{
    private readonly AppDbContext _context;

    public BrinquedoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Brinquedo>> GetAll()
    {
        return await _context.Brinquedos.ToListAsync();
    }

    public async Task<Brinquedo?> GetById(int id)
    {
        return await _context.Brinquedos.FindAsync(id);
    }

    public async Task<Brinquedo> Add(Brinquedo brinquedo)
    {
        _context.Brinquedos.Add(brinquedo);
        await _context.SaveChangesAsync();
        return brinquedo;
    }

    public async Task Update(Brinquedo brinquedo)
    {
        _context.Entry(brinquedo).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task Delete(int id)
    {
        var brinquedo = await _context.Brinquedos.FindAsync(id);
        if (brinquedo != null)
        {
            _context.Brinquedos.Remove(brinquedo);
            await _context.SaveChangesAsync();
        }
    }
}
