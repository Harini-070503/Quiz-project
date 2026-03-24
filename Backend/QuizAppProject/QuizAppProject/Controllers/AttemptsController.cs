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
        public class AttemptsController : ControllerBase
        {
            private readonly IAttemptService _svc;

            public AttemptsController(IAttemptService svc)
            {
                _svc = svc;
            }

            // POST: api/attempts
            [HttpPost]
            public async Task<ActionResult<AttemptResultDto>> Submit([FromBody] AttemptSubmitDto dto)
            {
                // User ID must now come from the DTO or client request
                if (dto.UserId == Guid.Empty)
                    return BadRequest("UserId is required.");

                var res = await _svc.SubmitAttempt(dto.UserId, dto);
                return Ok(res);
            }

            // GET: api/attempts/mine?userId={userId}
            [HttpGet("mine")]
            public async Task<ActionResult<List<AttemptResultDto>>> Mine([FromQuery] Guid userId)
            {
                if (userId == Guid.Empty)
                    return BadRequest("UserId is required.");

                return Ok(await _svc.GetAttemptsByUser(userId));
            }

            // GET: api/attempts/{attemptId}
            [HttpGet("{attemptId:guid}")]
            public async Task<ActionResult<AttemptResultDto>> Get(Guid attemptId)
            {
                var a = await _svc.GetAttempt(attemptId);
                if (a == null) return NotFound();

                return Ok(a);
            }
        }
    }

