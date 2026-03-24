using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using QuizAppProject.Interfaces;
using QuizAppProject.Models.DTOs;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


namespace QuizAppProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuizzesController : ControllerBase
    {
        private readonly IQuizService _svc;
        private readonly IConfiguration _configuration;

        public QuizzesController(IQuizService svc,IConfiguration configuration)
        {
            _svc = svc;
            _configuration = configuration;


        }

        // GET: api/quizzes
        [HttpGet]
        public async Task<ActionResult<List<QuizDto>>> List([FromQuery] Guid? categoryId = null)
        {
            try
            {
                var result = await _svc.GetAll(categoryId);
                return Ok(result);
            }
            catch(KeyNotFoundException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET: api/quizzes/{id}
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<QuizDto>> Get(Guid id)
        {
            var res = await _svc.Get(id);
            if (res == null)
                return NotFound();

            return Ok(res);
        }

        // POST: api/quizzes
       
        [HttpPost]
        public async Task<ActionResult<QuizDto>> Create([FromBody] QuizCreateDto dto)
        {
            // Since JWT removed, pass a dummy userId or adjust service accordingly
            //var userId = Guid.NewGuid();
            //var userId = Guid.Parse("");

            var res = await _svc.Add(dto.userId, dto);

            return CreatedAtAction(nameof(Get), new { id = res.QuizId }, res);
        }

        // PUT: api/quizzes/{id}
        [HttpPut("{id:guid}")]
        public async Task<ActionResult<QuizDto>> Update(Guid id, [FromBody] QuizUpdateDto dto)
        {
            var userId = Guid.NewGuid(); // remove ownership logic if not needed

            var res = await _svc.Update(id, dto, userId);
            return Ok(res);
        }

        // DELETE: api/quizzes/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var userId = Guid.NewGuid(); // remove ownership validation inside service if exists

            var ok = await _svc.Delete(id, userId);

            if (!ok)
                return NotFound();

            return NoContent();
        }


        private string GenerateToken(Guid userId, string userName, string email, string role)
        {
            var keyValue = _configuration["Jwt:Key"];
            if (string.IsNullOrWhiteSpace(keyValue))
                throw new InvalidOperationException("JWT Key is not configured.");


            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
        new Claim(ClaimTypes.Name, userName),
        new Claim(ClaimTypes.Email, email),
        new Claim(ClaimTypes.Role, role),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
    };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyValue));

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var durationValue = _configuration["Jwt:DurationInMinutes"];
            if (!double.TryParse(durationValue, out var expiryMinutes))
                expiryMinutes = 60;

            //var expiryMinutes =
            //    Convert.ToDouble(_configuration["Jwt:DurationInMinutes"]);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}


