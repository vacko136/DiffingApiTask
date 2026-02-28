using DiffApi.Api.Models;
using DiffApi.Application.Exceptions;
using DiffApi.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace DiffApi.Api.Controllers
{
    [ApiController]
    [Route("v1/diff")]
    public class DiffController : ControllerBase
    {
        private readonly DiffService _service;
        public DiffController(DiffService service)
        {
            _service = service;
        }

        [HttpPut("{id}/left")]
        public IActionResult SetLeft(string id, [FromBody] DiffRequest request)
        {
            var bytes = Decode(request.Data);
            _service.SetLeft(id, bytes);
            return Created("", null);
        }

        [HttpPut("{id}/right")]
        public IActionResult SetRight(string id, [FromBody] DiffRequest request)
        {
            var bytes = Decode(request.Data);
            _service.SetRight(id, bytes);
            return Created("", null);
        }

        [HttpGet("{id}")]
        public IActionResult Get(string id)
        {
            var result = _service.GetDiff(id);

            var response = new DiffResponse
            {
                DiffResultType = result.DiffResultType.ToString(),
                Diffs = result.Diffs
            };

            return Ok(response);
        }

        private byte[] Decode(string? base64)
        {
            if (string.IsNullOrWhiteSpace(base64))
            {
                throw new BadRequestException("Data cannot be null");
            }

            try
            {
                return Convert.FromBase64String(base64);
            }
            catch
            {
                throw new BadRequestException("Invalid base64 string");
            }
        }
    }
}
