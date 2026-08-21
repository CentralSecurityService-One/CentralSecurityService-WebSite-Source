using CentralSecurityService.Common.Configuration;
using CentralSecurityService.Common.DataAccess.CentralSecurityService.Repositories;
using Eadent.Common.Configuration;
using Eadent.Common.DataAccess.EntityFramework.Entities;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CentralSecurityService.Pages
{
    public class AboutModel : PageModel
    {
        private readonly ICentralSecurityServiceDatabaseVersionsRepository _centralSecurityServiceDatabaseVersionsRepository;

        public string CentralSecurityServiceDatabaseType;

        public string CentralSecurityServiceDatabaseVersion;

        public AboutModel(ICentralSecurityServiceDatabaseVersionsRepository centralSecurityServiceDatabaseVersionsRepository)
        {
            _centralSecurityServiceDatabaseVersionsRepository = centralSecurityServiceDatabaseVersionsRepository;
        }

        public async Task OnGetAsync()
        {
            int centralSecurityServiceDatabaseTypeValue = CentralSecurityServiceCommonSettings.Instance.DatabaseTypeValue;

            if (centralSecurityServiceDatabaseTypeValue == DatabaseType.SqlServer)
            {
                CentralSecurityServiceDatabaseType = DatabaseType.SqlServerName;
            }
            else if (centralSecurityServiceDatabaseTypeValue == DatabaseType.PostgreSql)
            {
                CentralSecurityServiceDatabaseType = DatabaseType.PostgreSqlName;
            }
            else
            {
                CentralSecurityServiceDatabaseType = "Unknown";
            }

            CentralSecurityServiceDatabaseVersion = FormatDatabaseVersion(await _centralSecurityServiceDatabaseVersionsRepository.GetLatestOrDefaultAsync(HttpContext.RequestAborted));
        }

        private static string FormatDatabaseVersion(DatabaseVersionEntity databaseVersionEntity)
        {
            if (databaseVersionEntity == null)
            {
                return "Unknown";
            }

            return $"V{databaseVersionEntity.Major}.{databaseVersionEntity.Minor}.{databaseVersionEntity.Patch}.{databaseVersionEntity.Build} ({databaseVersionEntity.Description})";
        }
    }
}
