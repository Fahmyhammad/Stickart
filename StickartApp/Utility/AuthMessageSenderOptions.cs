namespace StickartApp.Utility
{
    public class AuthMessageSenderOptions
    {
        public string? SmtpServer { get; set; }
        public int SmtpPort { get; set; } = 587;
        public string? SmtpUsername { get; set; }
        public string? SmtpPassword { get; set; }
        public bool EnableSsl { get; set; } = true;
        public string? SenderEmail { get; set; }
        public string? SenderName { get; set; }
    }
}
