namespace IERP.Common.Runtime
{
    public class AppSettings
    {
        public bool IsEncrypted { get; set; }

        public string KeyCode { get; set; }

        public int CacheExpiresMinutes { get; set; }

        public string TempFolderName { get; set; }

        public string TemplateFolderName { get; set; }

        public string WebsitDomain { get; set; }

        public string FEDomain { get; set; }

        public string FEDomainLocal { get; set; }
    }
}
