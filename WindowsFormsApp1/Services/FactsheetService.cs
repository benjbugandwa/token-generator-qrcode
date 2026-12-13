using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using WindowsFormsApp1.Reports;

namespace WindowsFormsApp1.Services
{
    /// <summary>
    /// Logique métier et accès aux données pour la génération des Factsheets ménages
    /// à partir de la table dbo.data_katanika_factsheet.
    /// </summary>
    public static class FactsheetService
    {
        private const int QueryBatchSize = 500;
        private static readonly char[] IdSeparators = { '\r', '\n', ',', ';', '\t', ' ' };

        /// <summary>
        /// Extrait la liste ordonnée et dédupliquée des MenageID depuis une saisie
        /// mono-ligne ou multi-ligne (retours à la ligne, virgules, points-virgules, espaces).
        /// </summary>
        public static List<string> ParseMenageIds(string rawInput)
        {
            var result = new List<string>();
            if (string.IsNullOrWhiteSpace(rawInput))
            {
                return result;
            }

            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var parts = rawInput.Split(IdSeparators, StringSplitOptions.RemoveEmptyEntries);

            foreach (var part in parts)
            {
                var trimmed = part.Trim();
                if (trimmed.Length > 0 && seen.Add(trimmed))
                {
                    result.Add(trimmed);
                }
            }

            return result;
        }

        /// <summary>
        /// Charge les données d'un ou plusieurs ménages et construit les lignes
        /// structurées pour le rapport FactsheetReport.rdlc.
        /// </summary>
        public static FactsheetLoadResult LoadFactsheets(IList<string> menageIds)
        {
            if (menageIds == null || menageIds.Count == 0)
            {
                throw new ArgumentException("Au moins un MenageID est requis.", nameof(menageIds));
            }

            var cleanedIds = new List<string>(menageIds.Count);
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var id in menageIds)
            {
                var trimmed = (id ?? string.Empty).Trim();
                if (trimmed.Length > 0 && seen.Add(trimmed))
                {
                    cleanedIds.Add(trimmed);
                }
            }

            if (cleanedIds.Count == 0)
            {
                throw new ArgumentException("Aucun MenageID valide n'a été fourni.", nameof(menageIds));
            }

            var members = FetchMembersByMenageIds(cleanedIds);

            var membersByMenage = members
                .GroupBy(m => m.MenageID, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.ToList(), StringComparer.OrdinalIgnoreCase);

            var result = new FactsheetLoadResult();
            var menageOrder = 0;

            foreach (var requestedId in cleanedIds)
            {
                List<FactsheetMember> householdMembers;
                if (!membersByMenage.TryGetValue(requestedId, out householdMembers) || householdMembers.Count == 0)
                {
                    result.NotFoundMenageIds.Add(requestedId);
                    continue;
                }

                menageOrder++;

                // Identifier l'unique point focal (RelationHR = 'FP') ; repli sur le premier membre si absent.
                var focalPoint = householdMembers.FirstOrDefault(IsFocalPoint)
                    ?? householdMembers.OrderBy(m => m.IndividualId, StringComparer.OrdinalIgnoreCase).First();

                var canonicalMenageId = string.IsNullOrWhiteSpace(focalPoint.MenageID)
                    ? requestedId
                    : focalPoint.MenageID.Trim();

                result.FoundMenageIds.Add(canonicalMenageId);

                // Exclure le point focal ainsi que tout doublon du point focal présent dans les lignes dépendants.
                var dependents = householdMembers
                    .Where(m => !ReferenceEquals(m, focalPoint)
                        && !IsFocalPoint(m)
                        && !IsSamePersonAsFocalPoint(focalPoint, m))
                    .OrderBy(m => m.IndividualId, StringComparer.OrdinalIgnoreCase)
                    .ToList();

                var provinceAsile = FirstNonEmpty(focalPoint.ProvinceAsile, householdMembers.Select(m => m.ProvinceAsile));
                var territoireAsile = FirstNonEmpty(focalPoint.TerritoireAsile, householdMembers.Select(m => m.TerritoireAsile));
                var chefferieAsile = FirstNonEmpty(focalPoint.ChefferieAsile, householdMembers.Select(m => m.ChefferieAsile));

                var taille = 1 + dependents.Count;
                result.MemberCount += taille;

                if (dependents.Count == 0)
                {
                    // Émettre une ligne vide pour la section D afin de conserver la structure du ménage.
                    result.Rows.Add(CreateRow(
                        menageOrder,
                        canonicalMenageId,
                        taille,
                        provinceAsile,
                        territoireAsile,
                        chefferieAsile,
                        focalPoint,
                        dependent: null));
                }
                else
                {
                    foreach (var dep in dependents)
                    {
                        result.Rows.Add(CreateRow(
                            menageOrder,
                            canonicalMenageId,
                            taille,
                            provinceAsile,
                            territoireAsile,
                            chefferieAsile,
                            focalPoint,
                            dependent: dep));
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Retourne quelques MenageID d'exemple depuis dbo.data_katanika_factsheet
        /// (utilisé pour l'aide à la saisie et les tests CLI).
        /// </summary>
        public static List<string> LoadSampleMenageIds(int maxCount = 5)
        {
            if (maxCount < 1)
            {
                maxCount = 5;
            }

            var ids = new List<string>();
            var connStr = GetSqlConnectionString();

            using (var conn = new SqlConnection(connStr))
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT TOP (@maxCount) MenageID
                    FROM dbo.data_katanika_factsheet
                    WHERE MenageID IS NOT NULL AND LTRIM(RTRIM(MenageID)) <> ''
                    GROUP BY MenageID
                    ORDER BY COUNT(*) DESC, MenageID ASC";
                cmd.Parameters.Add("@maxCount", SqlDbType.Int).Value = maxCount;

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ids.Add(reader.GetString(0).Trim());
                    }
                }
            }

            return ids;
        }

        /// <summary>
        /// Retourne les statistiques globales de la table dbo.data_katanika_factsheet.
        /// </summary>
        public static Tuple<int, int> GetDatabaseSummary()
        {
            var connStr = GetSqlConnectionString();

            using (var conn = new SqlConnection(connStr))
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT
                        COUNT(DISTINCT MenageID) AS HouseholdCount,
                        COUNT(*) AS IndividualCount
                    FROM dbo.data_katanika_factsheet
                    WHERE MenageID IS NOT NULL AND LTRIM(RTRIM(MenageID)) <> ''";

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        var households = reader.IsDBNull(0) ? 0 : reader.GetInt32(0);
                        var individuals = reader.IsDBNull(1) ? 0 : reader.GetInt32(1);
                        return Tuple.Create(households, individuals);
                    }
                }
            }

            return Tuple.Create(0, 0);
        }

        private static List<FactsheetMember> FetchMembersByMenageIds(IList<string> menageIds)
        {
            var members = new List<FactsheetMember>();
            var connStr = GetSqlConnectionString();

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();

                for (var offset = 0; offset < menageIds.Count; offset += QueryBatchSize)
                {
                    var batch = menageIds.Skip(offset).Take(QueryBatchSize).ToList();

                    using (var cmd = conn.CreateCommand())
                    {
                        var paramNames = new string[batch.Count];
                        for (var i = 0; i < batch.Count; i++)
                        {
                            var paramName = "@p" + i;
                            paramNames[i] = paramName;
                            cmd.Parameters.Add(paramName, SqlDbType.VarChar, 50).Value = batch[i];
                        }

                        cmd.CommandText = @"
                            SELECT
                                MenageID,
                                Individual_ID,
                                NomComplet,
                                NomFamille,
                                Prenom,
                                Sexe,
                                DoB,
                                RelationHR,
                                Province_Asile,
                                Territoire_Asile,
                                Chefferie_Asile,
                                SiteName
                            FROM dbo.data_katanika_factsheet
                            WHERE MenageID IN (" + string.Join(", ", paramNames) + @")
                            ORDER BY MenageID, Individual_ID";

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                members.Add(new FactsheetMember
                                {
                                    MenageID = ReadTrimmedString(reader, 0),
                                    IndividualId = ReadTrimmedString(reader, 1),
                                    NomComplet = ReadTrimmedString(reader, 2),
                                    NomFamille = ReadTrimmedString(reader, 3),
                                    Prenom = ReadTrimmedString(reader, 4),
                                    Sexe = ReadTrimmedString(reader, 5),
                                    DoB = reader.IsDBNull(6) ? (DateTime?)null : reader.GetDateTime(6),
                                    RelationHR = ReadTrimmedString(reader, 7),
                                    ProvinceAsile = ReadTrimmedString(reader, 8),
                                    TerritoireAsile = ReadTrimmedString(reader, 9),
                                    ChefferieAsile = ReadTrimmedString(reader, 10),
                                    SiteName = ReadTrimmedString(reader, 11)
                                });
                            }
                        }
                    }
                }
            }

            return members;
        }

        private static FactsheetRow CreateRow(
            int menageOrder,
            string menageId,
            int taille,
            string provinceAsile,
            string territoireAsile,
            string chefferieAsile,
            FactsheetMember focalPoint,
            FactsheetMember dependent)
        {
            return new FactsheetRow
            {
                MenageOrder = menageOrder,
                MenageID = menageId,
                Taille = taille,

                ProvinceAsile = provinceAsile,
                TerritoireAsile = territoireAsile,
                ChefferieAsile = chefferieAsile,

                FpNomFamille = focalPoint.NomFamille,
                FpPrenom = focalPoint.Prenom,
                FpSexe = focalPoint.Sexe,
                FpDoB = FormatDate(focalPoint.DoB),
                FpRelationHR = "FP",

                HasDependent = dependent != null,
                DepNomFamille = dependent != null ? dependent.NomFamille : string.Empty,
                DepPrenom = dependent != null ? dependent.Prenom : string.Empty,
                DepSexe = dependent != null ? dependent.Sexe : string.Empty,
                DepDoB = dependent != null ? FormatDate(dependent.DoB) : string.Empty,
                DepRelationHR = dependent != null ? dependent.RelationHR : string.Empty,
                DepStatut = dependent != null ? "PDI" : string.Empty
            };
        }

        private static bool IsFocalPoint(FactsheetMember member)
        {
            return string.Equals(member.RelationHR, "FP", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Détermine si une ligne membre correspond en réalité au même individu que le point focal
        /// (cas fréquent dans data_katanika_factsheet où le FP a été ressaisi comme dépendant,
        /// parfois avec un nom raccourci ou une légère faute de frappe).
        /// </summary>
        private static bool IsSamePersonAsFocalPoint(FactsheetMember fp, FactsheetMember candidate)
        {
            if (!string.IsNullOrEmpty(fp.IndividualId)
                && string.Equals(fp.IndividualId, candidate.IndividualId, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            // Même date de naissance exigée pour éviter les faux positifs entre membres d'âges différents.
            if (fp.DoB != candidate.DoB)
            {
                return false;
            }

            var fpNom = NormalizeName(fp.NomFamille);
            var fpPrenom = NormalizeName(fp.Prenom);
            var depNom = NormalizeName(candidate.NomFamille);
            var depPrenom = NormalizeName(candidate.Prenom);

            // Garde-fou : si les deux prénoms sont renseignés et nettement différents, ce sont deux personnes distinctes.
            if (fpPrenom.Length > 0 && depPrenom.Length > 0 && ComputeSimilarity(fpPrenom, depPrenom) < 0.72)
            {
                var p1 = new HashSet<string>(fpPrenom.Split(' '));
                var p2 = new HashSet<string>(depPrenom.Split(' '));
                if (!p1.IsSubsetOf(p2) && !p2.IsSubsetOf(p1))
                {
                    return false;
                }
            }

            var fpFull = NormalizeName(fpNom + " " + fpPrenom);
            var depFull = NormalizeName(depNom + " " + depPrenom);

            if (fpFull.Length > 0 && fpNom == depNom && fpPrenom == depPrenom)
            {
                return true;
            }

            var fpComplet = NormalizeName(fp.NomComplet);
            var depComplet = NormalizeName(candidate.NomComplet);

            if ((fpComplet.Length > 0 && fpComplet == depComplet)
                || (fpFull.Length > 0 && fpFull == depFull))
            {
                return true;
            }

            var fpTokens = ExtractNameTokens(fp);
            var depTokens = ExtractNameTokens(candidate);

            if (fpTokens.Count >= 2 && depTokens.Count >= 2
                && (fpTokens.IsSubsetOf(depTokens) || depTokens.IsSubsetOf(fpTokens)))
            {
                return true;
            }

            var fpSorted = string.Join(" ", fpTokens.OrderBy(t => t, StringComparer.Ordinal));
            var depSorted = string.Join(" ", depTokens.OrderBy(t => t, StringComparer.Ordinal));
            var bestSim = Math.Max(ComputeSimilarity(fpFull, depFull), ComputeSimilarity(fpSorted, depSorted));

            return bestSim >= 0.85;
        }

        private static string NormalizeName(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            var decomposed = value.ToUpperInvariant().Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(decomposed.Length);
            var lastWasSpace = true;

            foreach (var ch in decomposed)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(ch) == UnicodeCategory.NonSpacingMark)
                {
                    continue;
                }

                if ((ch >= 'A' && ch <= 'Z') || (ch >= '0' && ch <= '9'))
                {
                    sb.Append(ch);
                    lastWasSpace = false;
                }
                else if (!lastWasSpace)
                {
                    sb.Append(' ');
                    lastWasSpace = true;
                }
            }

            return sb.ToString().Trim();
        }

        private static HashSet<string> ExtractNameTokens(FactsheetMember member)
        {
            var normalized = NormalizeName(member.NomFamille + " " + member.Prenom);
            if (normalized.Length == 0)
            {
                normalized = NormalizeName(member.NomComplet);
            }

            var tokens = new HashSet<string>(StringComparer.Ordinal);
            if (normalized.Length == 0)
            {
                return tokens;
            }

            foreach (var token in normalized.Split(' '))
            {
                if (token.Length > 1)
                {
                    tokens.Add(token);
                }
            }

            return tokens;
        }

        private static double ComputeSimilarity(string a, string b)
        {
            if (string.IsNullOrEmpty(a) && string.IsNullOrEmpty(b))
            {
                return 1.0;
            }

            if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b))
            {
                return 0.0;
            }

            var distance = ComputeLevenshteinDistance(a, b);
            return 1.0 - (distance / (double)Math.Max(a.Length, b.Length));
        }

        private static int ComputeLevenshteinDistance(string a, string b)
        {
            if (a == b)
            {
                return 0;
            }

            var prev = new int[b.Length + 1];
            var curr = new int[b.Length + 1];

            for (var j = 0; j <= b.Length; j++)
            {
                prev[j] = j;
            }

            for (var i = 1; i <= a.Length; i++)
            {
                curr[0] = i;
                for (var j = 1; j <= b.Length; j++)
                {
                    var cost = a[i - 1] == b[j - 1] ? 0 : 1;
                    curr[j] = Math.Min(
                        Math.Min(prev[j] + 1, curr[j - 1] + 1),
                        prev[j - 1] + cost);
                }

                var swap = prev;
                prev = curr;
                curr = swap;
            }

            return prev[b.Length];
        }

        private static string FirstNonEmpty(string preferred, IEnumerable<string> candidates)
        {
            if (!string.IsNullOrWhiteSpace(preferred))
            {
                return preferred;
            }

            foreach (var candidate in candidates)
            {
                if (!string.IsNullOrWhiteSpace(candidate))
                {
                    return candidate;
                }
            }

            return string.Empty;
        }

        private static string FormatDate(DateTime? value)
        {
            return value.HasValue
                ? value.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)
                : string.Empty;
        }

        private static string ReadTrimmedString(SqlDataReader reader, int ordinal)
        {
            return reader.IsDBNull(ordinal) ? string.Empty : reader.GetString(ordinal).Trim();
        }

        private static string GetSqlConnectionString()
        {
            return DatabaseConfigService.GetSqlConnectionString();
        }

        private sealed class FactsheetMember
        {
            public string MenageID { get; set; }
            public string IndividualId { get; set; }
            public string NomComplet { get; set; }
            public string NomFamille { get; set; }
            public string Prenom { get; set; }
            public string Sexe { get; set; }
            public DateTime? DoB { get; set; }
            public string RelationHR { get; set; }
            public string ProvinceAsile { get; set; }
            public string TerritoireAsile { get; set; }
            public string ChefferieAsile { get; set; }
            public string SiteName { get; set; }
        }
    }
}
