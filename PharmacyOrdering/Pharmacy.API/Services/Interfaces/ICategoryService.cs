using Pharmacy.API.DTOs.Category;

namespace Pharmacy.API.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<List<CategoryDto>> GetAllAsync();
        Task<CategoryDto> GetByIdAsync(int id);
        Task<CategoryDto> CreateAsync(CategoryRequestDto dto);
        Task<CategoryDto> UpdateAsync(int id, CategoryRequestDto dto);
        Task DeleteAsync(int id);
    }
}
