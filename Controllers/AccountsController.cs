using ebank.entities.dto;
using ebank.services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ebank.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AccountsController : ControllerBase
    {
        private readonly IAccountService _accountService;

        public AccountsController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        [HttpGet]
        public async Task<ActionResult<PaginatedResponse<BankAccountDto>>> GetAll(
            [FromQuery] int page = 1,
            [FromQuery] int limit = 10,
            [FromQuery] string search = "")
        {
            var result = await _accountService.GetAllAsync(page, limit, search);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BankAccountDto>> GetById(string id)
        {
            try
            {
                var account = await _accountService.GetByIdAsync(id);
                return Ok(account);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<BankAccountDto>> Create([FromBody] CreateAccountRequest request)
        {
            try
            {
                var account = await _accountService.CreateAsync(request);
                return CreatedAtAction(nameof(GetById), new { id = account.Id }, account);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<BankAccountDto>> Update(string id, [FromBody] UpdateAccountRequest request)
        {
            try
            {
                var account = await _accountService.UpdateAsync(id, request);
                return Ok(account);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            try
            {
                await _accountService.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("{id}/deposit")]
        public async Task<ActionResult<BankAccountDto>> Deposit(string id, [FromBody] DepositRequest request)
        {
            try
            {
                var account = await _accountService.DepositAsync(id, request);
                return Ok(account);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("{id}/withdraw")]
        public async Task<ActionResult<BankAccountDto>> Withdraw(string id, [FromBody] WithdrawRequest request)
        {
            try
            {
                var account = await _accountService.WithdrawAsync(id, request);
                return Ok(account);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("transfer")]
        public async Task<ActionResult> Transfer([FromBody] TransferRequest request)
        {
            try
            {
                await _accountService.TransferAsync(request);
                return Ok(new { message = "Transfer completed successfully" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{id}/transactions")]
        public async Task<ActionResult<IEnumerable<TransactionDto>>> GetTransactions(string id)
        {
            try
            {
                var transactions = await _accountService.GetAccountTransactionsAsync(id);
                return Ok(transactions);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}
