using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MyAcademy_PortfolioProject.Entites;

namespace MyAcademy_PortfolioProject.Helpers
{
    // appsettings içindeki "Email" bölümü
    public class EmailSettings
    {
        public string SmtpHost { get; set; } = "smtp.gmail.com";
        public int SmtpPort { get; set; } = 587;
        public string Username { get; set; } = string.Empty;      // Gmail adresin
        public string AppPassword { get; set; } = string.Empty;   // Google "Uygulama şifresi" (normal şifren DEĞİL)
        public string NotifyTo { get; set; } = string.Empty;      // Bildirimin gideceği adres (boşsa Username)

        public bool IsConfigured =>
            !string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(AppPassword);
    }

    // İletişim formundan gelen mesajı e-posta ile bildirir.
    // Gönderim başarısız olsa bile mesaj veritabanında kalır; hata sadece loglanır.
    public class EmailNotifier
    {
        private readonly EmailSettings _settings;
        private readonly ILogger<EmailNotifier> _logger;

        public EmailNotifier(IConfiguration configuration, ILogger<EmailNotifier> logger)
        {
            _settings = configuration.GetSection("Email").Get<EmailSettings>() ?? new EmailSettings();
            _logger = logger;
        }

        public async Task NotifyNewMessageAsync(Message message)
        {
            if (!_settings.IsConfigured)
            {
                _logger.LogInformation("E-posta ayarları boş; bildirim gönderilmedi.");
                return;
            }

            try
            {
                var to = string.IsNullOrWhiteSpace(_settings.NotifyTo) ? _settings.Username : _settings.NotifyTo;

                var mail = new MimeMessage();
                mail.From.Add(new MailboxAddress("Portfolyo Sitesi", _settings.Username));
                mail.To.Add(MailboxAddress.Parse(to));
                // "Yanıtla" denince doğrudan mesajı gönderen kişiye gider
                mail.ReplyTo.Add(new MailboxAddress(OneLine(message.SenderName), message.SenderEmail));
                mail.Subject = $"Portfolyo: yeni mesaj - {OneLine(message.Subject)}";
                mail.Body = new TextPart("plain")
                {
                    Text =
                        $"Sitenin iletişim formundan yeni bir mesaj geldi.\n\n" +
                        $"Gönderen : {message.SenderName}\n" +
                        $"E-posta  : {message.SenderEmail}\n" +
                        $"Konu     : {message.Subject}\n" +
                        $"Tarih    : {message.SendDate:dd.MM.yyyy HH:mm}\n\n" +
                        $"{message.MessageDetail}\n\n" +
                        $"---\nBu e-postayı yanıtlayarak doğrudan gönderene cevap verebilirsin."
                };

                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(15));
                using var smtp = new SmtpClient();
                await smtp.ConnectAsync(_settings.SmtpHost, _settings.SmtpPort, SecureSocketOptions.StartTls, cts.Token);
                await smtp.AuthenticateAsync(_settings.Username, _settings.AppPassword, cts.Token);
                await smtp.SendAsync(mail, cts.Token);
                await smtp.DisconnectAsync(true, cts.Token);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Yeni mesaj bildirimi e-postası gönderilemedi.");
            }
        }

        // Başlık alanlarına satır sonu girilmesini engeller
        private static string OneLine(string? value) =>
            (value ?? string.Empty).Replace("\r", " ").Replace("\n", " ").Trim();
    }
}
