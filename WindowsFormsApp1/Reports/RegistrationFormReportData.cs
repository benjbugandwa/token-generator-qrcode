using System.Collections.Generic;

namespace WindowsFormsApp1.Reports
{
    /// <summary>
    /// Ligne exposée au rapport RDLC RegistrationFormReport.rdlc.
    /// Chaque ligne correspond à un formulaire d'enregistrement (1 page A4 Paysage).
    /// </summary>
    public sealed class RegistrationFormRow
    {
        public int OrderIndex { get; set; }
        public string MenageID { get; set; }
        public string NomComplet { get; set; }
        public string Sexe { get; set; }
        public string DoB { get; set; }
        public byte[] QrcodeImage { get; set; }
        public byte[] ApprovalSealImage { get; set; }
    }

    /// <summary>
    /// Résultat de l'analyse d'une saisie de MenageID avec détection des doublons.
    /// </summary>
    public sealed class MenageIdParseResult
    {
        public List<string> UniqueIds { get; set; } = new List<string>();
        public List<string> DuplicateIds { get; set; } = new List<string>();
        public int DuplicateOccurrenceCount { get; set; }
        public int TotalEnteredCount { get; set; }
    }

    /// <summary>
    /// Résultat du chargement d'un ou plusieurs formulaires d'enregistrement.
    /// </summary>
    public sealed class RegistrationFormLoadResult
    {
        public List<RegistrationFormRow> Rows { get; set; } = new List<RegistrationFormRow>();
        public List<string> FoundMenageIds { get; set; } = new List<string>();
        public List<string> NotFoundMenageIds { get; set; } = new List<string>();
        public int FormCount => FoundMenageIds.Count;
    }

    /// <summary>
    /// Statistiques de la table dbo.data_focalpoint_katanika.
    /// </summary>
    public sealed class RegistrationFormDatabaseSummary
    {
        public int TotalRows { get; set; }
        public int WithQrText { get; set; }
        public int WithQrImage { get; set; }
        public int MissingQrImage { get; set; }
    }

    /// <summary>
    /// Résultat d'une recherche sur dbo.data_focalpoint_katanika par NomComplet.
    /// </summary>
    public sealed class FocalPointSearchItem
    {
        public string MenageID { get; set; }
        public string NomComplet { get; set; }
        public string Sexe { get; set; }
        public int? Age { get; set; }
        public string VagueArrivee { get; set; }
        public string StatutMenage { get; set; }
    }

    /// <summary>
    /// Constantes de liaison pour le rapport Registration Form.
    /// </summary>
    public static class RegistrationFormReportConstants
    {
        public const string DataSourceName = "RegistrationFormRows";
        public const string ReportResourceName = "WindowsFormsApp1.Reports.RegistrationFormReport.rdlc";
    }
}
