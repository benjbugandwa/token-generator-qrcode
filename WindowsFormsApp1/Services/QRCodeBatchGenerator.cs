using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading;

namespace WindowsFormsApp1.Services
{
    /// <summary>
    /// Options de génération des QR codes.
    /// </summary>
    public sealed class QRCodeGenerationOptions
    {
        /// <summary>
        /// Si true, les images existantes sont remplacées. Sinon seules les lignes
        /// dont QRCode_Image est NULL sont traitées.
        /// </summary>
        public bool RegenerateExisting { get; set; }

        /// <summary>
        /// Nombre de lignes chargées puis enregistrées par lot.
        /// </summary>
        public int BatchSize { get; set; } = 100;

        /// <summary>
        /// Taille d'un module du QR code en pixels.
        /// </summary>
        public int PixelsPerModule { get; set; } = QRCodeService.DefaultPixelsPerModule;
    }

    /// <summary>
    /// État d'avancement transmis à l'interface pendant la génération.
    /// </summary>
    public sealed class QRCodeGenerationProgress
    {
        public int Processed { get; set; }
        public int Total { get; set; }
        public int Generated { get; set; }
        public int Failed { get; set; }
        public string CurrentUniqueId { get; set; }
    }

    /// <summary>
    /// Résultat d'une génération en lot.
    /// </summary>
    public sealed class QRCodeGenerationResult
    {
        public int Total { get; set; }
        public int Generated { get; set; }
        public int Failed { get; set; }
        public List<string> Errors { get; } = new List<string>();

        /// <summary>Dernière image générée (utilisée pour l'aperçu).</summary>
        public byte[] LastGeneratedImage { get; set; }

        /// <summary>Identifiant correspondant à <see cref="LastGeneratedImage"/>.</summary>
        public string LastGeneratedId { get; set; }
    }

    /// <summary>
    /// Parcourt la table identification_data, génère le QR code de chaque
    /// enregistrement à partir de qrcode_source et enregistre le PNG dans QRCode_Image.
    /// </summary>
    public static class QRCodeBatchGenerator
    {
        public static QRCodeGenerationResult Generate(
            QRCodeGenerationOptions options = null,
            IProgress<QRCodeGenerationProgress> progress = null,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            options = options ?? new QRCodeGenerationOptions();

            if (options.BatchSize < 1)
            {
                options.BatchSize = 100;
            }

            if (options.PixelsPerModule < 1)
            {
                options.PixelsPerModule = QRCodeService.DefaultPixelsPerModule;
            }

            var result = new QRCodeGenerationResult();

            using (var db = TOKEN_GEN_DBEntities.Create())
            {
                // Les mises à jour portent sur une seule propriété : inutile de
                // laisser EF détecter les changements ni de revalider les entités.
                db.Configuration.AutoDetectChangesEnabled = false;
                db.Configuration.ValidateOnSaveEnabled = false;

                IQueryable<identification_data> query = db.identification_data
                    .AsNoTracking()
                    .Where(r => r.qrcode_source != null && r.qrcode_source != "");

                if (!options.RegenerateExisting)
                {
                    query = query.Where(r => r.QRCode_Image == null);
                }

                // On fige la liste des identifiants à traiter : les lignes déjà
                // mises à jour sortent du filtre, ce qui fausserait une pagination
                // par Skip/Take.
                var ids = query
                    .OrderBy(r => r.unique_id)
                    .Select(r => r.unique_id)
                    .ToList();

                result.Total = ids.Count;

                var state = new QRCodeGenerationProgress { Total = ids.Count };

                for (var offset = 0; offset < ids.Count; offset += options.BatchSize)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    var batchIds = ids.Skip(offset).Take(options.BatchSize).ToList();

                    var rows = db.identification_data
                        .AsNoTracking()
                        .Where(r => batchIds.Contains(r.unique_id))
                        .Select(r => new { r.unique_id, r.qrcode_source })
                        .ToList();

                    foreach (var row in rows)
                    {
                        cancellationToken.ThrowIfCancellationRequested();

                        state.CurrentUniqueId = row.unique_id;

                        identification_data stub = null;

                        try
                        {
                            var png = QRCodeService.GeneratePng(row.qrcode_source, options.PixelsPerModule);

                            // Entité partielle : seule QRCode_Image sera incluse dans l'UPDATE,
                            // ce qui évite de recharger la photo et les autres colonnes.
                            stub = new identification_data
                            {
                                unique_id = row.unique_id,
                                QRCode_Image = png
                            };

                            db.identification_data.Attach(stub);
                            db.Entry(stub).Property(e => e.QRCode_Image).IsModified = true;
                            db.SaveChanges();

                            result.Generated++;
                            result.LastGeneratedImage = png;
                            result.LastGeneratedId = row.unique_id;
                            state.Generated++;
                        }
                        catch (OperationCanceledException)
                        {
                            throw;
                        }
                        catch (Exception ex)
                        {
                            result.Failed++;
                            state.Failed++;
                            result.Errors.Add(row.unique_id + " : " + ex.Message);
                        }
                        finally
                        {
                            if (stub != null && db.Entry(stub).State != EntityState.Detached)
                            {
                                db.Entry(stub).State = EntityState.Detached;
                            }
                        }

                        state.Processed++;
                        progress?.Report(state);
                    }
                }
            }

            return result;
        }
    }
}
