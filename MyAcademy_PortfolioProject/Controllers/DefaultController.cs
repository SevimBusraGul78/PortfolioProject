using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using MyAcademy_PortfolioProject.Context;
using MyAcademy_PortfolioProject.Entites;
using MyAcademy_PortfolioProject.Helpers;

namespace MyAcademy_PortfolioProject.Controllers
{
    public class DefaultController : Controller
    {
        private readonly PortfolioContext _context;
        private readonly EmailNotifier _emailNotifier;

        public DefaultController(PortfolioContext context, EmailNotifier emailNotifier)
        {
            _context = context;
            _emailNotifier = emailNotifier;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [EnableRateLimiting("contact")]
        public async Task<IActionResult> SendMessage(Message message)
        {
            // Bot tuzağı: gerçek ziyaretçiler bu gizli alanı görmez ve boş bırakır.
            // Doluysa bot gibi davran: başarılı görün ama hiçbir şey kaydetme.
            if (!string.IsNullOrEmpty(Request.Form["Website"]))
                return Json(new { success = true });

            // Aşırı uzun girişleri engelle
            if (message.SenderName?.Length > 100)
                ModelState.AddModelError(nameof(Message.SenderName), "En fazla 100 karakter olabilir.");
            if (message.SenderEmail?.Length > 150)
                ModelState.AddModelError(nameof(Message.SenderEmail), "En fazla 150 karakter olabilir.");
            if (message.Subject?.Length > 200)
                ModelState.AddModelError(nameof(Message.Subject), "En fazla 200 karakter olabilir.");
            if (message.MessageDetail?.Length > 5000)
                ModelState.AddModelError(nameof(Message.MessageDetail), "En fazla 5000 karakter olabilir.");

            if (!ModelState.IsValid)
            {
                // Hangi alanda hangi hata var: { "SenderEmail": "Geçerli bir e-posta adresi giriniz", ... }
                var errors = ModelState
                    .Where(x => x.Value.Errors.Any())
                    .ToDictionary(x => x.Key, x => x.Value.Errors.First().ErrorMessage);

                return Json(new { success = false, errors });
            }

            message.SendDate = TurkeyTime.Now;   // sunucu Almanya'da; saati Türkiye saatine göre kaydet
            message.IsRead = false;              // yeni mesaj = okunmamış
            _context.Messages.Add(message);
            await _context.SaveChangesAsync();

            // Mesaj kaydedildi; şimdi e-posta ile haber ver (hata olursa mesaj yine panelde durur)
            await _emailNotifier.NotifyNewMessageAsync(message);

            return Json(new { success = true });
        }
    }
}
