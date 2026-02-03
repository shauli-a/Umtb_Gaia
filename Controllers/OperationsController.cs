using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Umtb_Gaia.Data;
using Umtb_Gaia.Models;
using Umtb_Gaia.Services;

namespace Umtb_Gaia.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OperationsController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly DynamicEvaluator _evaluator;
        private readonly ILogger<OperationsController> _logger;

        public OperationsController(AppDbContext db, DynamicEvaluator evaluator, ILogger<OperationsController> logger)
        {
            _db = db;
            _evaluator = evaluator;
            _logger = logger;
        }

        // GET /api/operations
        [HttpGet]
        public async Task<IActionResult> GetOperations()
        {
            var ops = await _db.Operations
                .AsNoTracking()
                .Select(o => new { o.Id, o.Name })
                .ToListAsync();

            return Ok(ops);
        }

        // POST /api/operations/calculate
        [HttpPost("calculate")]
        public async Task<IActionResult> Calculate([FromBody] CalculateRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.OperationName))
            {
                return BadRequest("OperationName is required.");
            }

            var operation = await _db.Operations.FirstOrDefaultAsync(o => o.Name == req.OperationName);

            if (operation == null)
            {
                return NotFound($"Operation '{req.OperationName}' not found.");
            }

            string result;
            try
            {
                result = await _evaluator.RunScriptAsync(operation.Script, req.FieldA, req.FieldB);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error running script for operation {Operation}", req.OperationName);
                return BadRequest(new { error = ex.Message });
            }

            var history = new OperationHistory
            {
                OperationName = req.OperationName,
                FieldA = req.FieldA,
                FieldB = req.FieldB,
                Result = result,
                ExecutionDate = DateTime.Now
            };

            _db.OperationHistory.Add(history);
            await _db.SaveChangesAsync();

            return Ok(new { result });
        }

        // Returns the last 3 executions for the specified operation (most recent).
        [HttpGet("{operationName}/history")]
        public async Task<IActionResult> GetLastThreeHistory(string operationName)
        {
            if (string.IsNullOrWhiteSpace(operationName))
            {
                return BadRequest("operationName is required.");
            }

            var history = await _db.OperationHistory
                .AsNoTracking()
                .Where(h => h.OperationName == operationName)
                .OrderByDescending(h => h.ExecutionDate)
                .Take(3)
                .Select(h => new HistoryEntry
                {
                    FieldA = h.FieldA,
                    FieldB = h.FieldB,
                    Result = h.Result,
                    ExecutionDate = h.ExecutionDate
                })
                .ToListAsync();

            return Ok(history);
        }

        // Returns the count of executions for the specified operation since the start of the current month.
        [HttpGet("{operationName}/statistic")]
        public async Task<IActionResult> GetMonthlyStatistics(string operationName)
        {
            if (string.IsNullOrWhiteSpace(operationName))
            {
                return BadRequest("operationName is required.");
            }

            var currentDate = DateTime.Now;
            var startOfMonth = new DateTime(currentDate.Year, currentDate.Month, 1, 0, 0, 0, DateTimeKind.Local);

            var count = await _db.OperationHistory
                .AsNoTracking()
                .Where(h => h.OperationName == operationName && h.ExecutionDate >= startOfMonth)
                .CountAsync();

            var stats = new Statistics
            {
                OperationName = operationName,
                CountThisMonth = count,
                Since = startOfMonth
            };

            return Ok(stats);
        }
    }
}
