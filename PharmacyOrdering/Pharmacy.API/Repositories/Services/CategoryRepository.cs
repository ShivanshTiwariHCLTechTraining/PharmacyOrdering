using Microsoft.EntityFrameworkCore;
using Pharmacy.API.Data;
using Pharmacy.API.Models;
using Pharmacy.API.Repositories.Interfaces;

namespace Pharmacy.API.Repositories.Services
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly PharmacyDbContext _context;

        public CategoryRepository(PharmacyDbContext context)
        {
            _context = context;
        }

        public async Task<List<Category>> GetAllAsync()
        {
            return await _context.Categories
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _context.Categories.FindAsync(id);
        }

        public async Task<Category?> GetByNameAsync(string name)
        {
            string lowerName = name.Trim().ToLower();
            return await _context.Categories
                .FirstOrDefaultAsync(c => c.Name.ToLower() == lowerName);
        }

        public async Task<bool> HasMedicinesAsync(int categoryId)
        {
            return await _context.Medicines
                .AnyAsync(m => m.CategoryId == categoryId);
        }

        public async Task<Category> AddAsync(Category category)
        {
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return category;
        }

        public async Task UpdateAsync(Category category)
        {
            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Category category)
        {
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
        }
    }
}
