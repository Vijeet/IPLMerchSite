using IplMerchStore.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;

namespace IplMerchStore.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FranchisesController : ControllerBase
{
    private readonly AppDbContext _db;

    public FranchisesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetFranchises()
    {
        var franchises = await Task.Run(() => _db.Franchises.OrderBy(f => f.Name).Select(f => new
        {
            f.Id,
            f.Name,
            f.Abbreviation,
            f.LogoUrl
        }).ToList());
        return Ok(franchises);
    }
}
