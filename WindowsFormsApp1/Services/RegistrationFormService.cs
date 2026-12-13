using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Threading;
using WindowsFormsApp1.Reports;

namespace WindowsFormsApp1.Services
{
    /// <summary>
    /// Logique métier et accès aux données pour le rapport REGISTRATION FORM
    /// alimenté par la table dbo.data_focalpoint_katanika.
    /// </summary>
    public static class RegistrationFormService
    {
        public const string StatusPending = "pending";
        public const string StatusReceived = "received";

        private const int QueryBatchSize = 500;
        private static readonly char[] IdSeparators = { '\r', '\n', ',', ';', '\t', ' ' };

        /// <summary>
        /// Analyse une saisie mono-ligne ou multi-ligne de MenageID, préserve l'ordre
        /// d'apparition des identifiants uniques et identifie explicitement les doublons.
        /// </summary>
        public static MenageIdParseResult ParseMenageIdsWithDuplicates(string rawInput)
        {
            var result = new MenageIdParseResult();
            if (string.IsNullOrWhiteSpace(rawInput))
            {
                return result;
            }

            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var duplicateSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var parts = rawInput.Split(IdSeparators, StringSplitOptions.RemoveEmptyEntries);

            foreach (var part in parts)
            {
                var trimmed = part.Trim();
                if (trimmed.Length == 0)
                {
                    continue;
                }

                result.TotalEnteredCount++;

                if (seen.Add(trimmed))
                {
                    result.UniqueIds.Add(trimmed);
                }
                else
                {
                    result.DuplicateOccurrenceCount++;
                    if (duplicateSet.Add(trimmed))
                    {
                        result.DuplicateIds.Add(trimmed);
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Génère les images QR code PNG à partir de Qrcode_Text et les stocke dans
        /// Qrcode_image de la table dbo.data_focalpoint_katanika.
        /// </summary>
        public static QRCodeGenerationResult GenerateQrCodes(
            bool regenerateExisting = false,
            IProgress<QRCodeGenerationProgress> progress = null,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            var result = new QRCodeGenerationResult();
            var connStr = DatabaseConfigService.GetSqlConnectionString();

            var targets = new List<Tuple<string, string>>();

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (var selectCmd = conn.CreateCommand())
                {
                    selectCmd.CommandText = regenerateExisting
                        ? @"SELECT MenageID, Qrcode_Text
                            FROM dbo.data_focalpoint_katanika
                            WHERE Qrcode_Text IS NOT NULL AND LTRIM(RTRIM(Qrcode_Text)) <> ''
                            ORDER BY MenageID"
                        : @"SELECT MenageID, Qrcode_Text
                            FROM dbo.data_focalpoint_katanika
                            WHERE Qrcode_Text IS NOT NULL AND LTRIM(RTRIM(Qrcode_Text)) <> ''
                              AND Qrcode_image IS NULL
                            ORDER BY MenageID";

                    using (var reader = selectCmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var rawMenageId = reader.IsDBNull(0) ? string.Empty : reader.GetString(0);
                            var qrText = reader.IsDBNull(1) ? string.Empty : reader.GetString(1).Trim();
                            if (rawMenageId.Trim().Length > 0 && qrText.Length > 0)
                            {
                                targets.Add(Tuple.Create(rawMenageId, qrText));
                            }
                        }
                    }
                }

                result.Total = targets.Count;
                var state = new QRCodeGenerationProgress { Total = targets.Count };

                using (var updateCmd = conn.CreateCommand())
                {
                    updateCmd.CommandText = regenerateExisting
                        ? @"UPDATE dbo.data_focalpoint_katanika
                            SET Qrcode_image = @qrImage
                            WHERE MenageID = @menageId"
                        : @"UPDATE dbo.data_focalpoint_katanika
                            SET Qrcode_image = @qrImage
                            WHERE MenageID = @menageId
                              AND Qrcode_image IS NULL";

                    var pImage = updateCmd.Parameters.Add("@qrImage", SqlDbType.VarBinary, -1);
                    var pId = updateCmd.Parameters.Add("@menageId", SqlDbType.VarChar, 50);

                    foreach (var item in targets)
                    {
                        cancellationToken.ThrowIfCancellationRequested();

                        var displayId = item.Item1.Trim();
                        state.CurrentUniqueId = displayId;

                        try
                        {
                            var png = QRCodeService.GeneratePng(item.Item2);
                            pImage.Value = png;
                            pId.Value = item.Item1;
                            var affected = updateCmd.ExecuteNonQuery();

                            if (affected > 0)
                            {
                                result.Generated++;
                                result.LastGeneratedId = displayId;
                                result.LastGeneratedImage = png;
                                state.Generated++;
                            }
                        }
                        catch (OperationCanceledException)
                        {
                            throw;
                        }
                        catch (Exception ex)
                        {
                            result.Failed++;
                            state.Failed++;
                            result.Errors.Add(displayId + " : " + ex.Message);
                        }

                        state.Processed++;
                        progress?.Report(state);
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Charge les données d'un ou plusieurs formulaires d'enregistrement depuis
        /// dbo.data_focalpoint_katanika en conservant l'ordre de la liste fournie.
        /// </summary>
        public static RegistrationFormLoadResult LoadRegistrationForms(
            IList<string> menageIds,
            IProgress<int> batchProgressPercent = null)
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

            var recordsById = FetchByMenageIds(cleanedIds, batchProgressPercent);
            var approvalSealImage = ApprovalSealService.GenerateSealPng(DateTime.Today);
            var result = new RegistrationFormLoadResult();
            var orderIndex = 0;

            foreach (var requestedId in cleanedIds)
            {
                FocalPointRecord record;
                if (!recordsById.TryGetValue(requestedId, out record))
                {
                    result.NotFoundMenageIds.Add(requestedId);
                    continue;
                }

                orderIndex++;
                var canonicalId = string.IsNullOrWhiteSpace(record.MenageID) ? requestedId : record.MenageID;
                result.FoundMenageIds.Add(canonicalId);

                result.Rows.Add(new RegistrationFormRow
                {
                    OrderIndex = orderIndex,
                    MenageID = canonicalId,
                    NomComplet = record.NomComplet,
                    Sexe = record.Sexe,
                    DoB = FormatDate(record.DoB),
                    QrcodeImage = ResolveQrImage(record),
                    ApprovalSealImage = approvalSealImage
                });
            }

            return result;
        }

        /// <summary>
        /// Retourne les statistiques de la table dbo.data_focalpoint_katanika.
        /// </summary>
        public static RegistrationFormDatabaseSummary GetDatabaseSummary()
        {
            var connStr = DatabaseConfigService.GetSqlConnectionString();

            using (var conn = new SqlConnection(connStr))
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT
                        COUNT(*) AS TotalRows,
                        SUM(CASE WHEN Qrcode_Text IS NOT NULL AND LTRIM(RTRIM(Qrcode_Text)) <> '' THEN 1 ELSE 0 END) AS WithQrText,
                        SUM(CASE WHEN Qrcode_image IS NOT NULL THEN 1 ELSE 0 END) AS WithQrImage,
                        SUM(CASE WHEN Qrcode_Text IS NOT NULL AND LTRIM(RTRIM(Qrcode_Text)) <> '' AND Qrcode_image IS NULL THEN 1 ELSE 0 END) AS MissingQrImage
                    FROM dbo.data_focalpoint_katanika";

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new RegistrationFormDatabaseSummary
                        {
                            TotalRows = reader.IsDBNull(0) ? 0 : reader.GetInt32(0),
                            WithQrText = reader.IsDBNull(1) ? 0 : reader.GetInt32(1),
                            WithQrImage = reader.IsDBNull(2) ? 0 : reader.GetInt32(2),
                            MissingQrImage = reader.IsDBNull(3) ? 0 : reader.GetInt32(3)
                        };
                    }
                }
            }

            return new RegistrationFormDatabaseSummary();
        }

        /// <summary>
        /// Recherche les points focaux dans dbo.data_focalpoint_katanika dont NomComplet
        /// contient tout ou partie du texte saisi, triés par ordre alphabétique.
        /// </summary>
        public static List<FocalPointSearchItem> SearchByNomComplet(string searchText)
        {
            var results = new List<FocalPointSearchItem>();
            var connStr = DatabaseConfigService.GetSqlConnectionString();
            var trimmed = (searchText ?? string.Empty).Trim();

            var terms = trimmed.Length == 0
                ? new string[0]
                : trimmed.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            using (var conn = new SqlConnection(connStr))
            using (var cmd = conn.CreateCommand())
            {
                var sql = @"
                    SELECT
                        MenageID,
                        NomComplet,
                        Sexe,
                        Age,
                        vague_arrivee,
                        statut_menage
                    FROM dbo.data_focalpoint_katanika
                    WHERE NomComplet IS NOT NULL";

                for (var i = 0; i < terms.Length; i++)
                {
                    var paramName = "@term" + i;
                    sql += " AND NomComplet LIKE " + paramName + " ESCAPE '\\'";
                    cmd.Parameters.Add(paramName, SqlDbType.VarChar, 260).Value =
                        "%" + EscapeLikePattern(terms[i]) + "%";
                }

                sql += " ORDER BY NomComplet ASC, MenageID ASC";
                cmd.CommandText = sql;

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        results.Add(new FocalPointSearchItem
                        {
                            MenageID = ReadTrimmedString(reader, 0),
                            NomComplet = ReadTrimmedString(reader, 1),
                            Sexe = ReadTrimmedString(reader, 2),
                            Age = reader.IsDBNull(3) ? (int?)null : reader.GetInt32(3),
                            VagueArrivee = ReadTrimmedString(reader, 4),
                            StatutMenage = ReadTrimmedString(reader, 5)
                        });
                    }
                }
            }

            return results;
        }

        /// <summary>
        /// Met à jour le champ statut_menage à "received" dans dbo.data_focalpoint_katanika
        /// pour l'ensemble des MenageID fournis.
        /// </summary>
        public static int MarkMenagesAsReceived(IList<string> menageIds)
        {
            return UpdateMenageStatus(menageIds, StatusReceived);
        }

        /// <summary>
        /// Met à jour le champ statut_menage dans dbo.data_focalpoint_katanika par lots
        /// pour l'ensemble des MenageID fournis.
        /// </summary>
        public static int UpdateMenageStatus(IList<string> menageIds, string status)
        {
            if (menageIds == null || menageIds.Count == 0)
            {
                return 0;
            }

            if (string.IsNullOrWhiteSpace(status))
            {
                throw new ArgumentException("Le statut ménage ne peut pas être vide.", nameof(status));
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
                return 0;
            }

            var normalizedStatus = status.Trim();
            var totalUpdated = 0;
            var connStr = DatabaseConfigService.GetSqlConnectionString();

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();

                for (var offset = 0; offset < cleanedIds.Count; offset += QueryBatchSize)
                {
                    var batch = cleanedIds.Skip(offset).Take(QueryBatchSize).ToList();

                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.Parameters.Add("@status", SqlDbType.VarChar, 20).Value = normalizedStatus;

                        var paramNames = new string[batch.Count];
                        for (var i = 0; i < batch.Count; i++)
                        {
                            var paramName = "@p" + i;
                            paramNames[i] = paramName;
                            cmd.Parameters.Add(paramName, SqlDbType.VarChar, 50).Value = batch[i];
                        }

                        cmd.CommandText = @"
                            UPDATE dbo.data_focalpoint_katanika
                            SET statut_menage = @status
                            WHERE MenageID IN (" + string.Join(", ", paramNames) + @")
                              AND (statut_menage IS NULL OR statut_menage <> @status)";

                        totalUpdated += cmd.ExecuteNonQuery();
                    }
                }
            }

            return totalUpdated;
        }

        private static string EscapeLikePattern(string value)
        {
            return value
                .Replace("\\", "\\\\")
                .Replace("%", "\\%")
                .Replace("_", "\\_")
                .Replace("[", "\\[");
        }

        /// <summary>
        /// Retourne quelques MenageID d'exemple depuis dbo.data_focalpoint_katanika (pour les tests CLI).
        /// </summary>
        public static List<string> LoadSampleMenageIds(int maxCount = 3)
        {
            if (maxCount < 1)
            {
                maxCount = 3;
            }

            var ids = new List<string>();
            var connStr = DatabaseConfigService.GetSqlConnectionString();

            using (var conn = new SqlConnection(connStr))
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT TOP (@maxCount) MenageID
                    FROM dbo.data_focalpoint_katanika
                    WHERE MenageID IS NOT NULL AND LTRIM(RTRIM(MenageID)) <> ''
                    ORDER BY MenageID ASC";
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

        private static Dictionary<string, FocalPointRecord> FetchByMenageIds(
            IList<string> menageIds,
            IProgress<int> batchProgressPercent)
        {
            var records = new Dictionary<string, FocalPointRecord>(StringComparer.OrdinalIgnoreCase);
            var connStr = DatabaseConfigService.GetSqlConnectionString();
            var total = menageIds.Count;

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();

                for (var offset = 0; offset < total; offset += QueryBatchSize)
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
                                NomComplet,
                                Sexe,
                                DoB,
                                Qrcode_Text,
                                Qrcode_image
                            FROM dbo.data_focalpoint_katanika
                            WHERE MenageID IN (" + string.Join(", ", paramNames) + ")";

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var id = ReadTrimmedString(reader, 0);
                                if (id.Length == 0 || records.ContainsKey(id))
                                {
                                    continue;
                                }

                                records[id] = new FocalPointRecord
                                {
                                    MenageID = id,
                                    NomComplet = ReadTrimmedString(reader, 1),
                                    Sexe = ReadTrimmedString(reader, 2),
                                    DoB = reader.IsDBNull(3) ? (DateTime?)null : reader.GetDateTime(3),
                                    QrcodeText = ReadTrimmedString(reader, 4),
                                    QrcodeImage = reader.IsDBNull(5) ? null : (byte[])reader.GetValue(5)
                                };
                            }
                        }
                    }

                    if (batchProgressPercent != null)
                    {
                        var done = Math.Min(offset + batch.Count, total);
                        batchProgressPercent.Report((int)Math.Round(done * 100.0 / total));
                    }
                }
            }

            return records;
        }

        private static byte[] ResolveQrImage(FocalPointRecord record)
        {
            if (record.QrcodeImage != null && record.QrcodeImage.Length > 0)
            {
                return record.QrcodeImage;
            }

            if (!string.IsNullOrWhiteSpace(record.QrcodeText))
            {
                return QRCodeService.GeneratePng(record.QrcodeText);
            }

            return null;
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

        private sealed class FocalPointRecord
        {
            public string MenageID { get; set; }
            public string NomComplet { get; set; }
            public string Sexe { get; set; }
            public DateTime? DoB { get; set; }
            public string QrcodeText { get; set; }
            public byte[] QrcodeImage { get; set; }
        }
    }
}
