using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuizAppProject.Interfaces;
using QuizAppProject.Models.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QuizAppProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _svc;

        public CategoriesController(ICategoryService svc)
        {
            _svc = svc;
        }

        // GET: api/categories
        [HttpGet]
        public async Task<ActionResult<List<CategoryDto>>> List()
            => Ok(await _svc.GetAll());

        // GET: api/categories/{id}
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<CategoryDto>> Get(Guid id)
        {
            var c = await _svc.Get(id);
            if (c == null) return NotFound();
            return Ok(c);
        }

        // POST: api/categories
        [HttpPost]
        public async Task<ActionResult<CategoryDto>> Create([FromBody] CategoryCreateDto dto)
        {
            var res = await _svc.Add(dto);
            return CreatedAtAction(nameof(Get), new { id = res.CategoryId }, res);
        }

        // PUT: api/categories/{id}
        [HttpPut("{id:guid}")]
        public async Task<ActionResult<CategoryDto>> Update(Guid id, [FromBody] CategoryCreateDto dto)
        {
            var res = await _svc.Update(id, dto);
            return Ok(res);
        }

        // DELETE: api/categories/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var ok = await _svc.Delete(id);
            return ok ? NoContent() : NotFound();
        }
    }
}


