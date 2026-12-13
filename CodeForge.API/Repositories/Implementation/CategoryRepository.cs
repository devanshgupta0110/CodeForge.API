using CodeForge.API.Data;
using CodeForge.API.Models.Domain;
using CodeForge.API.Repositories.Interface;

namespace CodeForge.API.Repositories.Implementation
{
	public class CategoryRepository : ICategoryRepository
	{
		// Private readonly field to hold the instance of ApplicationDbContext, which is used for database operations
		private readonly ApplicationDbContext _dbContext;
		public CategoryRepository(ApplicationDbContext dbContext)
		{
			this._dbContext = dbContext;
		}
		// Class is implementing the interface ICategoryRepository, but the method CreatAsync is not yet implemented. It currently throws a NotImplementedException.
		public async Task<Category> CreatAsync(Category category)
		{
			_dbContext.Categories.Add(category);
			await _dbContext.SaveChangesAsync();
			return category;
		}
	}
}

