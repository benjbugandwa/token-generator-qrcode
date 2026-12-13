using System.Collections.Generic;

namespace WindowsFormsApp1.Reports
{
    /// <summary>
    /// Ligne exposée au rapport RDLC FactsheetReport.rdlc.
    /// Chaque ligne porte les données du ménage / point focal (affichées dans l'en-tête
    /// du groupe MenageID) et celles d'un dépendant (répétées dans la section D).
    /// Pour un ménage sans dépendant, une seule ligne est émise avec HasDependent = false.
    /// </summary>
    public sealed class FactsheetRow
    {
        public int MenageOrder { get; set; }
        public string MenageID { get; set; }
        public int Taille { get; set; }

        // Section A - Adresse sur le site
        public string ProvinceAsile { get; set; }
        public string TerritoireAsile { get; set; }
        public string ChefferieAsile { get; set; }

        // Section C - Point focal (FP)
        public string FpNomFamille { get; set; }
        public string FpPrenom { get; set; }
        public string FpSexe { get; set; }
        public string FpDoB { get; set; }
        public string FpRelationHR { get; set; }

        // Section D - Dépendant
        public bool HasDependent { get; set; }
        public string DepNomFamille { get; set; }
        public string DepPrenom { get; set; }
        public string DepSexe { get; set; }
        public string DepDoB { get; set; }
        public string DepRelationHR { get; set; }
        public string DepStatut { get; set; }
    }

    /// <summary>
    /// Résultat du chargement d'un ou plusieurs Factsheets ménages.
    /// </summary>
    public sealed class FactsheetLoadResult
    {
        public List<FactsheetRow> Rows { get; set; } = new List<FactsheetRow>();
        public List<string> FoundMenageIds { get; set; } = new List<string>();
        public List<string> NotFoundMenageIds { get; set; } = new List<string>();
        public int HouseholdCount => FoundMenageIds.Count;
        public int MemberCount { get; set; }
    }

    /// <summary>
    /// Constantes de liaison pour le rapport Factsheet ménage.
    /// </summary>
    public static class FactsheetReportConstants
    {
        public const string DataSourceName = "FactsheetRows";
        public const string ReportResourceName = "WindowsFormsApp1.Reports.FactsheetReport.rdlc";
    }
}
