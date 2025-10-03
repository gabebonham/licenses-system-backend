using Domain.Models;

namespace LicensesManager.Utils
{
    public static class LicenseUtil
    {
        public static License? GetValidLicense(List<License> licenses, int numberAccount, string expertName)
        {
            return licenses.FirstOrDefault(l =>
                l.Status == "Ativo" &&
                l.User != null &&
                l.User.AccountNumber == numberAccount &&
                l.Product != null &&
                l.Product.Experts.Any(e => e.Name == expertName));
        }
    }
}
