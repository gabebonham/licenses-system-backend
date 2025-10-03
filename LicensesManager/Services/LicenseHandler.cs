using Domain.Repositories;
using LicensesManager.Utils;

namespace LicensesManager.Services
{
    public class LicenseHandler
    {
        private readonly ILicenseRepository _repo;
        public LicenseHandler(ILicenseRepository repo)
        {
            _repo = repo;
        }

        public async Task<int> GetMaxVolume(int numberAccount, string expertName)
        {
            var licenses = await _repo.GetAllAsync();
            var license = LicenseUtil.GetValidLicense(licenses.ToList(), numberAccount, expertName);
            if (license==null)
                return 0;

            return license.Product.MaxVolume;
        }
    }
}
