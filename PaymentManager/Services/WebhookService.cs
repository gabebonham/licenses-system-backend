using System.Security.Cryptography;
using System.Text;
using Domain.Models;
using Domain.Services;
using PaymentManager.Models;

namespace PaymentManager.Services
{
    public class WebhookService 
    {
        private readonly SaleService _salesService;
        private readonly LicenseService _licensesService;
        private readonly UserService _userService;
        private readonly ProductService _productService;

        public WebhookService(SaleService salesService,LicenseService licensesService,UserService userService,ProductService productService)
        {
            _salesService = salesService;
            _licensesService = licensesService;
            _userService = userService;
            _productService = productService;
        }


        public async Task<bool> HandleWebhookAsync(WebhookPayload payload, IHeaderDictionary header, Product product, User user)
        {
            if (header.TryGetValue("x-lastlink-token", out var headerValue))
            {
                if (!product.WebHookToken.Equals(headerValue)) return false;
            }

            if (user.Sales.Any(l => l.ProductId == product.Id))
            {
                var targetSale = user.Sales.First(l => l.ProductId == product.Id);
                var updatedSale = new SalePatchRequest(Status: payload.Event, Expiration: null);
                await _salesService.UpdateAsync(updatedSale, targetSale.Id);
            }
            else
            {
                var createdSale = new SaleRequest(Status: payload.Event, Expiration: payload.Data.Subscriptions[0].ExpiredDate, ProductId: (Guid)product.Id, UserId: user.Id);
                await _salesService.CreateAsync(createdSale);
            }
            if (user.Licenses.Any(l => l.ProductId == product.Id))
            {
                var targetLicense = user.Licenses.First(l => l.ProductId == product.Id);
                var updatedLicense = new LicensePatchRequest(Status: payload.Event == "Purchase_Order_Confirmed" ? "Ativo" : "Inativo");
                await _licensesService.UpdateAsync(updatedLicense, targetLicense.Id);
            }
            else
            {
                var createdLicense = new License { ProductId = (Guid)product.Id, Status = payload.Event == "Purchase_Order_Confirmed" ? "Ativo" : "Inativo", UserId = user.Id };
                await _licensesService.CreateAsync(createdLicense);
            }
            return true;
        }

        private static byte[] HexStringToByteArray(string hex)
        {
            if (hex.Length % 2 != 0) throw new ArgumentException("Invalid hex string");
            var bytes = new byte[hex.Length / 2];
            for (int i = 0; i < bytes.Length; i++)
                bytes[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            return bytes;
        }
    }
}
