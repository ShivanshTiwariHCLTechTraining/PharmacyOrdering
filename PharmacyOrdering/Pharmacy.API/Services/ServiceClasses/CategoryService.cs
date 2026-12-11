using Pharmacy.API.DTOs.Category;
using Pharmacy.API.Models;
using Pharmacy.API.Repositories.Interfaces;
using Pharmacy.API.Services.Interfaces;

namespace Pharmacy.API.Services.ServiceClasses
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly ILogger<CategoryService> _logger;

        public CategoryService(ICategoryRepository categoryRepository, ILogger<CategoryService> logger)
        {
            _categoryRepository = categoryRepository;
            _logger = logger;
        }

        public async Task<List<CategoryDto>> GetAllAsync()
        {
            var categories = await _categoryRepository.GetAllAsync();

            return categories.Select(c => new CategoryDto
            {
                CategoryId = c.CategoryId,
                Name = c.Name,
                Description = c.Description
            }).ToList();
        }

        public async Task<CategoryDto> GetByIdAsync(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                throw new KeyNotFoundException($"Category with ID {id} not found.");
            }

            return new CategoryDto
            {
                CategoryId = category.CategoryId,
                Name = category.Name,
                Description = category.Description
            };
        }

        public async Task<CategoryDto> CreateAsync(CategoryRequestDto dto)
        {
            var existing = await _categoryRepository.GetByNameAsync(dto.Name);
            if (existing != null)
            {
                throw new InvalidOperationException($"Category '{dto.Name}' already exists.");
            }

            var newCategory = new Category
            {
                Name = dto.Name.Trim(),
                Description = dto.Description?.Trim()
            };

            var created = await _categoryRepository.AddAsync(newCategory);
            _logger.LogInformation("Category created with ID {CategoryId}", created.CategoryId);

            return new CategoryDto
            {
                CategoryId = created.CategoryId,
                Name = created.Name,
                Description = created.Description
            };
        }

        public async Task<CategoryDto> UpdateAsync(int id, CategoryRequestDto dto)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                throw new KeyNotFoundException($"Category with ID {id} not found.");
            }

            var existing = await _categoryRepository.GetByNameAsync(dto.Name);
            if (existing != null && existing.CategoryId != id)
            {
                throw new InvalidOperationException($"Another category named '{dto.Name}' already exists.");
            }

            category.Name = dto.Name.Trim();
            category.Description = dto.Description?.Trim();

            await _categoryRepository.UpdateAsync(category);
            _logger.LogInformation("Category {CategoryId} updated", id);

            return new CategoryDto
            {
                CategoryId = category.CategoryId,
                Name = category.Name,
                Description = category.Description
            };
        }

        public async Task DeleteAsync(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                throw new KeyNotFoundException($"Category with ID {id} not found.");
            }

            bool hasMedicines = await _categoryRepository.HasMedicinesAsync(id);
            if (hasMedicines)
            {
                throw new InvalidOperationException("Cannot delete this category because medicines are linked to it.");
            }

            await _categoryRepository.DeleteAsync(category);
            _logger.LogInformation("Category {CategoryId} deleted", id);
        }
    }
}
