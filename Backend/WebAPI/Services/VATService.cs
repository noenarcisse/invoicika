using WebAPI.Models;
using WebAPI.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace WebAPI.Services
{
    public interface IVATService
    {
        Task<IEnumerable<VAT>> GetVATsAsync();
        Task<VAT> GetVATByIdAsync(Guid id);
        Task AddVATAsync(VAT vat);
        Task UpdateVATAsync(VAT vat);
        Task DeleteVATAsync(Guid id);
    }

    public class VATService : IVATService
    {
        private readonly InvoicikaDbContext _context;

        public VATService(InvoicikaDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<VAT>> GetVATsAsync()
        {
            return await _context.VATs.ToListAsync();
        }

        public async Task<VAT> GetVATByIdAsync(Guid id)
        {
            return await _context.VATs.FirstOrDefaultAsync(v => v.VatId == id);
        }

        public async Task AddVATAsync(VAT vat)
        {
            if (await _context.VATs.AnyAsync(v => v.Percentage == vat.Percentage))
            {
                throw new VATAlreadyExistsException("VAT percentage already exists.");
            }

            _context.VATs.Add(vat);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "IX_VATs_Percentage" })
            {
                throw new VATAlreadyExistsException("VAT percentage already exists.", ex);
            }
        }

        public async Task UpdateVATAsync(VAT vat)
        {
            if (await _context.VATs.AnyAsync(v => v.Percentage == vat.Percentage && v.VatId != vat.VatId))
            {
                throw new VATAlreadyExistsException("VAT percentage already exists.");
            }

            _context.VATs.Update(vat);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "IX_VATs_Percentage" })
            {
                throw new VATAlreadyExistsException("VAT percentage already exists.", ex);
            }
        }

        public async Task DeleteVATAsync(Guid id)
        {
            var vat = await GetVATByIdAsync(id);
            if (vat != null)
            {
                _context.VATs.Remove(vat);
                await _context.SaveChangesAsync();
            }
        }
    }
}
