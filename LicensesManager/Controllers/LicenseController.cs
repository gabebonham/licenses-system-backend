using LicensesManager.Models;
using LicensesManager.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace LicensesManager.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class LicenseController : ControllerBase
    {
        private readonly LicenseHandler _licenseService;
        public LicenseController(LicenseHandler licenseService)
        {
            _licenseService = licenseService;
        }

        [HttpPost]
        public async Task<ActionResult<LicenseRes>> VerifyLicenseAsync([FromBody] LicenseReq body)
        {
            var maxVolume = await _licenseService.GetMaxVolume(body.AccountNumber, body.ExpertName);
            var res = new LicenseRes
            {
                IsValid = maxVolume > 0,
                MaxVolume = maxVolume,
            };
            return Ok(res);
        }
    }
}
