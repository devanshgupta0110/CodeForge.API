using CodeForge.API.Data;
using CodeForge.API.Models.Domain;
using CodeForge.API.Models.DTO;
using CodeForge.API.Repositories.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CodeForge.API.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class CategoriesController : ControllerBase
	{
		private readonly ICategoryRepository categoryRepository;

		// Communication with the DB has to be done through the repository
		public CategoriesController(ICategoryRepository categoryRepository)
		{
			this.categoryRepository = categoryRepository;
		}

		[HttpPost]
		public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryRequestDto request)
		{
			// Map DTO to Domain Model
			var category = new Category
			{
				Id = Guid.NewGuid(),
				Name = request.Name,
				UrlHandle = request.UrlHandle
			};
			// We are abstracting the implementation to the repository
			await categoryRepository.CreatAsync(category);
			// Domain model to DTO
			var response = new CategoryDto
			{
				Id = category.Id,
				Name = category.Name,
				UrlHandle = category.UrlHandle
			};

			return Ok(response);
		}

		// GET: https://localhost:7242/api/Categories
		[HttpGet]
		public async Task<IActionResult> GetAllCategories()
		{
			var categories = await categoryRepository.GetAllAsync();

			// Map Domain Models to DTOs

			var response = new List<CategoryDto>();
			foreach (var category in categories)
			{
				response.Add(new CategoryDto
				{
					Id = category.Id,
					Name = category.Name,
					UrlHandle = category.UrlHandle
				});
			}
			return Ok(response);
		}

		// GET: https://localhost:7242/api/Categories/{id} 

		// Guid type is used for unique identifiers, and it is suitable for scenarios where you need to generate unique IDs across different systems or databases. In this case, we are using Guid as the identifier for categories.
		[HttpGet("{id}")]
		public async Task<IActionResult> GetCategoryById(Guid id)
		{
			var existingCategory = await categoryRepository.GetById(id);
			if (existingCategory == null)
			{
				return NotFound();
			}
			var response = new CategoryDto
			{
				Id = existingCategory.Id,
				Name = existingCategory.Name,
				UrlHandle = existingCategory.UrlHandle
			};
			return Ok(response);
		}

		// Put method for updateing the Id
		// PUT: https://localhost:7242/api/Categories/{id} 
		[HttpPut]
		[Route("{id:Guid}")]
		public async Task<IActionResult> EditCategory([FromRoute] Guid id, UpdateCategoryRequestDto request)
		{
			// Convert DTO to Domain Model
			var category = new Category
			{
				Id = id,
				Name = request.Name,
				UrlHandle = request.UrlHandle
			};


			category = await categoryRepository.UpdateAsync(category);

			if (category == null)
			{
				return NotFound();
			}

			// Convert Domain Model to DTO
			var response = new CategoryDto
			{
				Id = category.Id,
				Name = category.Name,
				UrlHandle = category.UrlHandle
			};
			return Ok(response);
		}


		// DELETE: https://localhost:7226/api/categories/{id}
		[HttpDelete]
		[Route("{id:Guid}")]
		public async Task<IActionResult> DeleteCategory([FromRoute] Guid id)
		{
			// Call the repository and make delete happen
			var category = await categoryRepository.DeleteAsync(id);

			if (category is null)
			{
				// 404
				return NotFound();
			}

			// Convert Domain model to DTO
			var response = new CategoryDto
			{
				Id = category.Id,
				Name = category.Name,
				UrlHandle = category.UrlHandle
			};

			// Return OK response : 200
			return Ok(response);
		}
	}
}


























