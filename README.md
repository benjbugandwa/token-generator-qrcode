# QR Code Generator — TOKEN_GEN_DB

Application WinForms (.NET Framework 4.7.2) qui :

1. génère l'image QR code de chaque enregistrement de `dbo.identification_data`
   à partir de `qrcode_source` et l'enregistre dans `QRCode_Image`
   (PNG, `varbinary(max)`) ;
2. affiche ces QR codes dans un rapport **RDLC** via le contrôle
   **ReportViewer** (aperçu, impression, export PDF/Excel/Word).

## Dépendances installées

| Bibliothèque | Version | Emplacement | Rôle |
|---|---|---|---|
| EntityFramework | 6.5.1 | `packages\EntityFramework.6.5.1\lib\net45` | Accès aux données (EDMX `Model1.edmx`) |
| EntityFramework.SqlServer | 6.5.1 | idem | Fournisseur SQL Server |
| QRCoder | 1.9.0 | `packages\QRCoder.1.9.0\lib\net40` | Génération des QR codes |
| Microsoft.ReportingServices.ReportViewerControl.Winforms | 150.1652.0 | `packages\...\lib\net40` | Contrôle ReportViewer + moteur de rendu local |
| Microsoft.SqlServer.Types | 14.0.314.76 | `packages\Microsoft.SqlServer.Types.14.0.314.76` | Dépendance du moteur de rapport (types spatiaux) |

Versions déclarées dans `WindowsFormsApp1\packages.config`.

Assemblies ReportViewer référencés : `Microsoft.ReportViewer.WinForms`,
`.Common`, `.DataVisualization`, `.ProcessingObjectModel` (+ `.Design` en
design-time seulement, non copié dans la sortie).

> QRCoder 1.9.0 est référencé depuis son assembly `net40` : aucune dépendance
> transitive, ce qui évite les conflits de binding sur .NET Framework.

### Éléments ajoutés pour ReportViewer

- `SqlServerTypes\x86` et `SqlServerTypes\x64` : binaires natifs
  (`SqlServerSpatial140.dll`, `msvcr120.dll`) copiés dans la sortie par le
  projet, avec `SqlServerTypes\Loader.cs` (chargement défensif au démarrage).
- `fr\` : assemblies satellites françaises, copiées automatiquement par MSBuild.

### Corrections apportées au projet initial

Le projet ne compilait pas dans son état initial :

- aucune référence à Entity Framework alors que `Model1.Context.cs` en dépend ;
- `Model1.edmx` absent du `.csproj` → ressources CSDL/MSL/SSDL non embarquées,
  donc la chaîne `metadata=res://*/Model1.csdl...` invalide ;
- `identification_data.cs`, `Model1.cs` et `Model1.Context.cs` absents des
  éléments compilés ;
- `Form1.resx` non embarqué ;
- section `entityFramework` absente de `App.config`.

## Utilisation

### Interface graphique

`WindowsFormsApp1\bin\Debug\WindowsFormsApp1.exe`

- **Générer les manquants** : traite uniquement les lignes où `QRCode_Image IS NULL`.
- **Tout régénérer** : remplace toutes les images existantes.
- **Aperçu** : saisir un `unique_id` pour visualiser l'image stockée (ou calculée
  depuis `qrcode_source` si elle n'est pas encore en base).
- **Afficher le rapport RDLC** : ouvre le rapport avec filtre par site,
  recherche par `unique_id` / nom et limite du nombre de fiches.

### Ligne de commande

```bat
WindowsFormsApp1.exe --generate-qrcodes          :: images manquantes
WindowsFormsApp1.exe --generate-qrcodes --all    :: régénération complète
WindowsFormsApp1.exe --render-report             :: PDF + PNG (200 fiches)
WindowsFormsApp1.exe --render-report --max 50    :: limite le nombre de fiches
WindowsFormsApp1.exe --show-report               :: ouvre directement le rapport
```

Codes de sortie : `0` succès, `2` erreurs sur certaines lignes, `1` échec global.
Le récapitulatif de génération est écrit dans `qrcode-generation.log`, les
erreurs de rendu dans `rapport-rendu.log` (à côté de l'exécutable).

## Rapport RDLC

Fichiers :

| Fichier | Rôle |
|---|---|
| `Reports\QRCodeReport.rdlc` | Définition du rapport (schéma RDL 2016), embarquée dans l'exe |
| `Reports\QRCodeReportData.cs` | `ReportRow` + requête EF (sans charger `individual_photo`) |
| `Reports\ReportForm.cs` | Contrôle ReportViewer + filtres |
| `Services\ReportRenderer.cs` | Rendu hors interface (PDF / PNG) pour la CLI et les tests |

L'image est liée au champ binaire avec :

```xml
<Image Name="imgQrCode">
  <Source>Database</Source>
  <Value>=Fields!QRCode_Image.Value</Value>
  <MIMEType>image/png</MIMEType>
  <Sizing>FitProportional</Sizing>
</Image>
```

Aucune conversion n'est nécessaire : les octets stockés en base sont un PNG
valide. Le rapport utilise une page A4 portrait, un tableau à 7 colonnes
(QR code, unique_id, nom, sexe, âge, site, ménage), un en-tête (projet, date)
et un pied de page (numérotation).

Pour modifier le rapport dans Visual Studio, installer l'extension
**Microsoft RDLC Report Designer** (le fichier est déjà conforme au schéma 2016).

## Caractéristiques des images QR

- Format PNG, noir et blanc, 1 bit/pixel, 410 × 410 px (module de 10 px,
  zone de silence de 4 modules incluse).
- Niveau de correction d'erreur `Q` (25 %).
- Stockage : octets bruts du fichier PNG dans `QRCode_Image`, sans en-tête.

## État vérifié

- Build : 0 erreur, 0 avertissement (MSBuild, Debug).
- Base : 1 089 lignes, 1 089 avec `qrcode_source`, 1 089 avec `QRCode_Image`
  (0 image NULL, 0 PNG invalide, 40/40 décodages restituent `qrcode_source`).
- Rapport : RDLC valide vis-à-vis du schéma RDL 2016, rendu PDF + PNG de
  200 fiches (29 pages) et affichage dans le contrôle ReportViewer.
