using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using WindowsFormsApp1.Services;

namespace WindowsFormsApp1.Reports
{
    /// <summary>
    /// Ligne de 3 jetons d'enregistrement (colonne 1, colonne 2, colonne 3) exposée au
    /// rapport RDLC RegistrationTokenReport.rdlc. Permet une mise en page en 3 colonnes
    /// fiable dans ReportViewer ainsi que dans les exports PDF, Word et Excel.
    /// </summary>
    public sealed class RegistrationTokenTripleRow
    {
        public int RowIndex { get; set; }
        public int PageGroup { get; set; }

        public bool Col1HasToken { get; set; }
        public string Col1UniqueId { get; set; }
        public string Col1FullName { get; set; }
        public byte[] Col1QrCodeImage { get; set; }

        public bool Col2HasToken { get; set; }
        public string Col2UniqueId { get; set; }
        public string Col2FullName { get; set; }
        public byte[] Col2QrCodeImage { get; set; }

        public bool Col3HasToken { get; set; }
        public string Col3UniqueId { get; set; }
        public string Col3FullName { get; set; }
        public byte[] Col3QrCodeImage { get; set; }
    }

    /// <summary>
    /// Résultat du chargement des jetons d'enregistrement pour un projet donné.
    /// </summary>
    public sealed class RegistrationTokenLoadResult
    {
        public List<RegistrationTokenTripleRow> Rows { get; set; }
        public int TokenCount { get; set; }
        public int PageCount { get; set; }
    }

    /// <summary>
    /// Accès aux données pour le rapport des jetons d'enregistrement A4
    /// (36 jetons par page : 12 lignes x 3 colonnes).
    /// </summary>
    public static class RegistrationTokenReportData
    {
        public const string DataSourceName = "RegistrationTokenRows";
        public const string ReportResourceName = "WindowsFormsApp1.Reports.RegistrationTokenReport.rdlc";
        public const int ColumnsPerRow = 3;
        public const int RowsPerPage = 12;
        public const int TokensPerPage = RowsPerPage * ColumnsPerRow;

        /// <summary>
        /// Retourne la liste triée des codes projets distincts présents en base.
        /// </summary>
        public static List<string> LoadProjectCodes()
        {
            using (var db = TOKEN_GEN_DBEntities.Create())
            {
                return db.identification_data
                    .AsNoTracking()
                    .Where(r => r.project_code != null && r.project_code != "")
                    .Select(r => r.project_code)
                    .Distinct()
                    .OrderBy(p => p)
                    .ToList();
            }
        }

        /// <summary>
        /// Charge les bénéficiaires du projet sélectionné et les regroupe par rangées
        /// de 3 (colonne 1 / colonne 2 / colonne 3) pour un rendu de 36 jetons par page A4.
        /// </summary>
        public static RegistrationTokenLoadResult LoadByProject(string projectCode, int? maxTokens = null)
        {
            if (string.IsNullOrWhiteSpace(projectCode))
            {
                throw new ArgumentException("Le code projet est requis.", nameof(projectCode));
            }

            List<TokenItem> items;

            using (var db = TOKEN_GEN_DBEntities.Create())
            {
                var query = db.identification_data
                    .AsNoTracking()
                    .Where(r => r.project_code == projectCode)
                    .OrderBy(r => r.individual_fullname)
                    .ThenBy(r => r.unique_id)
                    .Select(r => new TokenItem
                    {
                        UniqueId = r.unique_id,
                        FullName = r.individual_fullname,
                        QrCodeImage = r.QRCode_Image,
                        QrCodeSource = r.qrcode_source
                    });

                if (maxTokens.HasValue && maxTokens.Value > 0)
                {
                    query = query.Take(maxTokens.Value);
                }

                items = query.ToList();
            }

            var rows = new List<RegistrationTokenTripleRow>((items.Count + ColumnsPerRow - 1) / ColumnsPerRow);

            for (var i = 0; i < items.Count; i += ColumnsPerRow)
            {
                var col1 = items[i];
                var col2 = (i + 1 < items.Count) ? items[i + 1] : null;
                var col3 = (i + 2 < items.Count) ? items[i + 2] : null;
                var rowIndex = i / ColumnsPerRow;

                rows.Add(new RegistrationTokenTripleRow
                {
                    RowIndex = rowIndex,
                    PageGroup = rowIndex / RowsPerPage,

                    Col1HasToken = true,
                    Col1UniqueId = col1.UniqueId ?? string.Empty,
                    Col1FullName = col1.FullName ?? string.Empty,
                    Col1QrCodeImage = ResolveQrCode(col1),

                    Col2HasToken = col2 != null,
                    Col2UniqueId = col2 != null ? (col2.UniqueId ?? string.Empty) : string.Empty,
                    Col2FullName = col2 != null ? (col2.FullName ?? string.Empty) : string.Empty,
                    Col2QrCodeImage = col2 != null ? ResolveQrCode(col2) : null,

                    Col3HasToken = col3 != null,
                    Col3UniqueId = col3 != null ? (col3.UniqueId ?? string.Empty) : string.Empty,
                    Col3FullName = col3 != null ? (col3.FullName ?? string.Empty) : string.Empty,
                    Col3QrCodeImage = col3 != null ? ResolveQrCode(col3) : null
                });
            }

            var pageCount = items.Count == 0
                ? 0
                : (int)Math.Ceiling(items.Count / (double)TokensPerPage);

            return new RegistrationTokenLoadResult
            {
                Rows = rows,
                TokenCount = items.Count,
                PageCount = pageCount
            };
        }

        private static byte[] ResolveQrCode(TokenItem item)
        {
            if (item.QrCodeImage != null && item.QrCodeImage.Length > 0)
            {
                return item.QrCodeImage;
            }

            if (!string.IsNullOrWhiteSpace(item.QrCodeSource))
            {
                return QRCodeService.GeneratePng(item.QrCodeSource);
            }

            return null;
        }

        private sealed class TokenItem
        {
            public string UniqueId { get; set; }
            public string FullName { get; set; }
            public byte[] QrCodeImage { get; set; }
            public string QrCodeSource { get; set; }
        }
    }
}
