using CodeForge.API.Data;
using CodeForge.API.Models.Domain;
using CodeForge.API.Repositories.Interface;
using Microsoft.EntityFrameworkCore;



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

		public async Task<Category?> DeleteAsync(Guid id)
		{
			var existingCategory = await _dbContext.Categories.FirstOrDefaultAsync(x => x.Id == id);

			if (existingCategory is null)
			{
				return null;
			}

			_dbContext.Categories.Remove(existingCategory);
			await _dbContext.SaveChangesAsync();
			return existingCategory;
		}


		public async Task<IEnumerable<Category>> GetAllAsync()
		{
			return await _dbContext.Categories.ToListAsync();
		}

		// Method to retrieve a category by its ID. It returns a Task that contains a Category object or null if not found.
		public async Task<Category?> GetById(Guid id)
		{
			return await _dbContext.Categories.FirstOrDefaultAsync(x => x.Id == id);
		}

		// Implementation of the DeleteAsync method from the ICategoryRepository interface. It takes a Guid id as a parameter, which is used to find and delete a category from the database.
		public async Task<Category?> UpdateAsync(Category category)
		{
			var existingCategory = await _dbContext.Categories.FirstOrDefaultAsync(x => x.Id == category.Id);

			if (existingCategory != null)
			{
				// Update the category to the DB
				_dbContext.Entry(existingCategory).CurrentValues.SetValues(category);
				await _dbContext.SaveChangesAsync();
				return category;
			}

			return null;
		}
	}
}


