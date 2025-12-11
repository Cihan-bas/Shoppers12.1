using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shoppers.Data;
using Shoppers.Data.Entities;
using Shoppers.Web.AdminMvc.Models.ViewModels;

namespace Shoppers.Web.AdminMvc.Controllers
{
    public class CategoryController(ShoppersDbContext context) : Controller
    {
        private readonly ShoppersDbContext _context = context;

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Veritabanındaki tüm kategorileri liste olarak getirir.
            // ToListAsync() kullanımı performans için önemlidir (Non-blocking).
            var categories = await _context.Categories.ToListAsync();

            return View(categories);
        }


        // ==========================================
        // 1. CREATE (Oluşturma)
        // ==========================================

        [HttpGet]
        public IActionResult Create()
        {
            // Boş formu kullanıcıya gösterir
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken] // CSRF saldırılarına karşı güvenlik önlemi
        public async Task<IActionResult> Create(CategoryCreateViewModel model)
        {
            // 1. Validasyon kontrolü (Boş alan var mı, karakter sınırı aşıldı mı?)
            if (ModelState.IsValid)
            {
                // 2. ViewModel -> Entity Dönüşümü (Mapping)
                var entity = new CategoryEntity
                {
                    Name = model.Name,
                    Description = model.Description ?? string.Empty,

                    // Formdan gelen Rengi ve İkonu veritabanı nesnesine aktarıyoruz
                    Color = model.Color,
                    IconCssClass = model.IconCssClass,

                    // Tarihi sistemden otomatik atıyoruz
                    CreatedAt = DateTime.Now
                };

                // 3. Veritabanına ekleme ve kaydetme
                _context.Categories.Add(entity);
                await _context.SaveChangesAsync();

                // Başarılı olursa listeye veya başka bir sayfaya yönlendir
                return RedirectToAction("Index");
            }

            // Hata varsa formu verilerle birlikte tekrar göster (Kullanıcı tekrar yazmak zorunda kalmasın)
            return View(model);
        }

        // ==========================================
        // 2. EDIT (Güncelleme)
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            // Güncellenecek veriyi bul
            var entity = await _context.Categories.FindAsync(id);

            if (entity == null)
            {
                return NotFound(); // Kayıt bulunamazsa 404 dön
            }

            // Entity -> ViewModel Dönüşümü (Forma mevcut verileri doldurmak için)
            var model = new CategoryEditViewModel
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description ?? string.Empty
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CategoryEditViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Güncellenecek asıl veriyi veritabanından çekiyoruz
                var entity = await _context.Categories.FindAsync(model.Id);

                if (entity == null)
                {
                    return NotFound();
                }

                // ViewModel'den gelen yeni verileri Entity'e aktarıyoruz
                entity.Name = model.Name;
                entity.Description = model.Description;

                // Değişiklikleri kaydet
                _context.Categories.Update(entity);
                await _context.SaveChangesAsync();

                return RedirectToAction("Index");
            }

            return View(model);
        }

        // ==========================================
        // 3. DELETE (Silme)
        // ==========================================

        // Silme onayı sayfası (Kullanıcıya "Emin misin?" diye soran ekran)
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _context.Categories.FindAsync(id);

            if (entity == null)
            {
                return NotFound();
            }

            // Entity -> DeleteViewModel Dönüşümü
            var model = new CategoryDeleteViewModel
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description
            };

            return View(model);
        }

        // Gerçek silme işlemini yapan metot
        // ActionName("Delete") sayesinde URL'de /Delete/5 olarak çağrılır ama metot ismi 'DeleteConfirmed' olur.
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var entity = await _context.Categories.FindAsync(id);

            if (entity != null)
            {
                _context.Categories.Remove(entity);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }



    }

}
