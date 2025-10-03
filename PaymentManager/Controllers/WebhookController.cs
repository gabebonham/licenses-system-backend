using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;
using PaymentManager.Models;
using PaymentManager.Services;
using Domain.Services;
using Domain.Models;
namespace PaymentManager.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WebhookController : ControllerBase
    {
        private readonly WebhookService _webhookService;
        private readonly SaleService _salesService;
        private readonly LicenseService _licensesService;
        private readonly UserService _userService;
        private readonly ProductService _productService;

        public WebhookController(WebhookService webhookService,SaleService salesService,LicenseService licensesService,UserService userService,ProductService productService)
        {
            _webhookService = webhookService;
            _salesService = salesService;
            _licensesService = licensesService;
            _userService = userService;
            _productService = productService;
        }

        [HttpPost("{id}")]
        public async Task<IActionResult> HandleWebhook(string id,[FromBody]WebhookPayload payload)
        {
            try
            {
                var product = await _productService.GetByLastLinkNameAsync(payload.Data.Products[0].Name);
                var userEmail = payload.Data.Buyer.Email;
                var user = await _userService.GetByEmailAsync(userEmail);
                var result = await _webhookService.HandleWebhookAsync(payload,Request.Headers,product,user);
                if (result)
                {
                    return Ok();
                }
                else
                {
                    return BadRequest();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Webhook processing error: " + ex.Message);
                return BadRequest(new { error = "Bad Request" });
            }
        }
    }
}
