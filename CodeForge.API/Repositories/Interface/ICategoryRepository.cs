using CodeForge.API.Models.Domain;

namespace CodeForge.API.Repositories.Interface
{
	public interface ICategoryRepository
	{
		// Definition of create category method
		// Task which contains a domain model
		Task<Category> CreatAsync(Category category);

		Task<IEnumerable<Category>> GetAllAsync();

		Task<Category?> GetById(Guid id);

		Task <Category?> UpdateAsync(Category category);

		Task<Category?> DeleteAsync(Guid id);
	}
}

