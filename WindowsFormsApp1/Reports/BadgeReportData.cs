using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using WindowsFormsApp1.Services;

namespace WindowsFormsApp1.Reports
{
    /// <summary>
    /// Paire de badges (colonne gauche / colonne droite) exposée au rapport RDLC
    /// BadgeReport.rdlc. Permet une mise en page en 2 colonnes fiable dans
    /// ReportViewer ainsi que dans les exports PDF, Word et Excel.
    /// </summary>
    public sealed class BadgePairRow
    {
        public int PairIndex { get; set; }
        public int PageGroup { get; set; }

        public bool LeftHasBadge { get; set; }
        public string LeftUniqueId { get; set; }
        public string LeftFullName { get; set; }
        public string LeftSexe { get; set; }
        public byte[] LeftQrCodeImage { get; set; }

        public bool RightHasBadge { get; set; }
        public string RightUniqueId { get; set; }
        public string RightFullName { get; set; }
        public string RightSexe { get; set; }
        public byte[] RightQrCodeImage { get; set; }
    }

    /// <summary>
    /// Résultat du chargement des badges pour un projet donné.
    /// </summary>
    public sealed class BadgeLoadResult
    {
        public List<BadgePairRow> Pairs { get; set; }
        public int BadgeCount { get; set; }
        public int PageCount { get; set; }
    }

    /// <summary>
    /// Accès aux données pour le rapport de badges A4 (12 badges par page : 6 lignes x 2 colonnes).
    /// </summary>
    public static class BadgeReportData
    {
        public const string DataSourceName = "BadgePairs";
        public const string ReportResourceName = "WindowsFormsApp1.Reports.BadgeReport.rdlc";
        public const int PairsPerPage = 6;
        public const int BadgesPerPage = PairsPerPage * 2;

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
        /// Charge les bénéficiaires du projet sélectionné et les regroupe par paires
        /// (colonne gauche / colonne droite) pour le rendu en 12 badges par page A4.
        /// </summary>
        public static BadgeLoadResult LoadByProject(string projectCode, int? maxBadges = null)
        {
            if (string.IsNullOrWhiteSpace(projectCode))
            {
                throw new ArgumentException("Le code projet est requis.", nameof(projectCode));
            }

            List<BadgeItem> items;

            using (var db = TOKEN_GEN_DBEntities.Create())
            {
                var query = db.identification_data
                    .AsNoTracking()
                    .Where(r => r.project_code == projectCode)
                    .OrderBy(r => r.individual_fullname)
                    .ThenBy(r => r.unique_id)
                    .Select(r => new BadgeItem
                    {
                        UniqueId = r.unique_id,
                        FullName = r.individual_fullname,
                        Sexe = r.individual_sexe,
                        QrCodeImage = r.QRCode_Image,
                        QrCodeSource = r.qrcode_source
                    });

                if (maxBadges.HasValue && maxBadges.Value > 0)
                {
                    query = query.Take(maxBadges.Value);
                }

                items = query.ToList();
            }

            var pairs = new List<BadgePairRow>((items.Count + 1) / 2);

            for (var i = 0; i < items.Count; i += 2)
            {
                var left = items[i];
                var right = (i + 1 < items.Count) ? items[i + 1] : null;
                var pairIndex = i / 2;

                pairs.Add(new BadgePairRow
                {
                    PairIndex = pairIndex,
                    PageGroup = pairIndex / PairsPerPage,

                    LeftHasBadge = true,
                    LeftUniqueId = left.UniqueId ?? string.Empty,
                    LeftFullName = left.FullName ?? string.Empty,
                    LeftSexe = left.Sexe ?? string.Empty,
                    LeftQrCodeImage = ResolveQrCode(left),

                    RightHasBadge = right != null,
                    RightUniqueId = right != null ? (right.UniqueId ?? string.Empty) : string.Empty,
                    RightFullName = right != null ? (right.FullName ?? string.Empty) : string.Empty,
                    RightSexe = right != null ? (right.Sexe ?? string.Empty) : string.Empty,
                    RightQrCodeImage = right != null ? ResolveQrCode(right) : null
                });
            }

            var pageCount = items.Count == 0
                ? 0
                : (int)Math.Ceiling(items.Count / (double)BadgesPerPage);

            return new BadgeLoadResult
            {
                Pairs = pairs,
                BadgeCount = items.Count,
                PageCount = pageCount
            };
        }

        private static byte[] ResolveQrCode(BadgeItem item)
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

        private sealed class BadgeItem
        {
            public string UniqueId { get; set; }
            public string FullName { get; set; }
            public string Sexe { get; set; }
            public byte[] QrCodeImage { get; set; }
            public string QrCodeSource { get; set; }
        }
    }
}
