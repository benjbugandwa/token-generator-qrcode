using WindowsFormsApp1.Services;

namespace WindowsFormsApp1
{
    public partial class TOKEN_GEN_DBEntities
    {
        public TOKEN_GEN_DBEntities(string entityConnectionString)
            : base(entityConnectionString)
        {
        }

        /// <summary>
        /// Crée un contexte Entity Framework en utilisant la configuration
        /// active (database-config.xml en mode client-serveur ou local).
        /// </summary>
        public static TOKEN_GEN_DBEntities Create()
        {
            return new TOKEN_GEN_DBEntities(DatabaseConfigService.GetEntityConnectionString());
        }
    }
}
