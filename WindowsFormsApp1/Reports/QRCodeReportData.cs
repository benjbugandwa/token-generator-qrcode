using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace WindowsFormsApp1.Reports
{
    /// <summary>
    /// Ligne exposée au rapport RDLC. Les noms des propriétés correspondent
    /// exactement aux champs déclarés dans QRCodeReport.rdlc.
    /// </summary>
    public sealed class ReportRow
    {
        public string unique_id { get; set; }
        public string individual_fullname { get; set; }
        public string individual_sexe { get; set; }
        public string site_name { get; set; }
        public int? family_size { get; set; }
        public int? individual_age { get; set; }
        public string project_code { get; set; }
        public byte[] QRCode_Image { get; set; }
    }

    /// <summary>
    /// Fournit les données du rapport. La photo (individual_photo) n'est pas
    /// chargée : seules les colonnes utiles au rapport sont sélectionnées.
    /// </summary>
    public static class QRCodeReportData
    {
        public const string DataSourceName = "IdentificationData";
        public const string ReportResourceName = "WindowsFormsApp1.Reports.QRCodeReport.rdlc";
        public const int DefaultMaxRows = 200;

        public static List<string> LoadSites()
        {
            using (var db = TOKEN_GEN_DBEntities.Create())
            {
                return db.identification_data
                    .AsNoTracking()
                    .Where(r => r.site_name != null && r.site_name != "")
                    .Select(r => r.site_name)
                    .Distinct()
                    .OrderBy(s => s)
                    .ToList();
            }
        }

        public static List<ReportRow> Load(string siteName = null, string search = null, int maxRows = DefaultMaxRows)
        {
            if (maxRows < 1)
            {
                maxRows = DefaultMaxRows;
            }

            using (var db = TOKEN_GEN_DBEntities.Create())
            {
                var query = db.identification_data
                    .AsNoTracking()
                    .Where(r => r.QRCode_Image != null);

                if (!string.IsNullOrWhiteSpace(siteName))
                {
                    query = query.Where(r => r.site_name == siteName);
                }

                if (!string.IsNullOrWhiteSpace(search))
                {
                    var term = search.Trim();
                    query = query.Where(r => r.unique_id.Contains(term) || r.individual_fullname.Contains(term));
                }

                return query
                    .OrderBy(r => r.unique_id)
                    .Take(maxRows)
                    .Select(r => new ReportRow
                    {
                        unique_id = r.unique_id,
                        individual_fullname = r.individual_fullname,
                        individual_sexe = r.individual_sexe,
                        site_name = r.site_name,
                        family_size = r.family_size,
                        individual_age = r.individual_age,
                        project_code = r.project_code,
                        QRCode_Image = r.QRCode_Image
                    })
                    .ToList();
            }
        }
    }
}
