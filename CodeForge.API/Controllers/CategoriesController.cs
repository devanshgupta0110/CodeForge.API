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

	}
}













