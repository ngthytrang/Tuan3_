using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using _31241026274_NguyenLinhThuyTrang.Data;
using _31241026274_NguyenLinhThuyTrang.Models;
using _31241026274_NguyenLinhThuyTrang.Extension;
using System.Text;

namespace _31241026274_NguyenLinhThuyTrang.Controllers
{
    public class MoviesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _config;

        public MoviesController(
            ApplicationDbContext context, IWebHostEnvironment env, IConfiguration config)
        {
            _context = context;
            _env = env;
            _config = config;
        }

private async Task<string> SaveImageAsync(IFormFile file)
{
    if (file == null || file.Length == 0)
    {
        return null;
    }

    var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

    if (!allowedExtensions.Contains(extension))
    {
        return null;
    }

    var folder = Path.Combine(_env.WebRootPath, "images");
    Directory.CreateDirectory(folder);

    var fileName = Guid.NewGuid().ToString("N") + extension;
    using var stream = System.IO.File.Create(Path.Combine(folder, fileName));
    await file.CopyToAsync(stream);

    return "/images/" + fileName;
}
[HttpGet]
public IActionResult Cart()
{
    var order = HttpContext.Session.Get<HoaDon>("HoaDon");
    return View("AddToCart", order);
}

public ActionResult AddToCart(int id)
{
    var movie = _context.Movies.Find(id);
    if (movie == null)
    {
        return RedirectToAction(nameof(Index));
    }

    var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");
    var chiTiet = hoaDon.ChiTietHoaDons
        .FirstOrDefault(item => item.MaMovie == id);

    if (chiTiet == null)
    {
        hoaDon.ChiTietHoaDons.Add(new ChiTietHoaDon
        {
            MaMovie = id,
            MovieObj = movie,
            SoLuong = 1
        });
    }
    else
    {
        chiTiet.SoLuong++;
    }

    hoaDon.TongTien = hoaDon.ChiTietHoaDons
        .Sum(item => item.SoLuong * item.MovieObj.Price);

    HttpContext.Session.Set("HoaDon", hoaDon);
    return View(hoaDon);
}
public ActionResult RemoveFromCart(int maMovies)
{
    var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");
    var chiTiet = hoaDon.ChiTietHoaDons
        .FirstOrDefault(item => item.MaMovie == maMovies);

    if (chiTiet != null)
    {
        hoaDon.ChiTietHoaDons.Remove(chiTiet);
    }

    hoaDon.TongTien = hoaDon.ChiTietHoaDons
        .Sum(item => item.SoLuong * item.MovieObj.Price);

    HttpContext.Session.Set("HoaDon", hoaDon);
    return View("AddToCart", hoaDon);
}

[HttpGet]
public IActionResult Checkout()
{
    return View(new ShippingDetail());
}
    [HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Checkout(
    [Bind("Name,Email,Address,Mobile")] ShippingDetail detail)
{
    var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");

    if (hoaDon.ChiTietHoaDons.Count == 0)
    {
        ModelState.AddModelError("", "Giỏ hàng đang trống.");
    }

    if (!ModelState.IsValid)
    {
        return View(detail);
    }

    var order = new HoaDon
    {
        NgayLap = DateTime.Now,
        TongTien = hoaDon.TongTien
    };

    foreach (var item in hoaDon.ChiTietHoaDons)
    {
        order.ChiTietHoaDons.Add(new ChiTietHoaDon
        {
            MaMovie = item.MaMovie,
            SoLuong = item.SoLuong
        });
    }

    _context.HoaDons.Add(order);
    _context.ShippingDetails.Add(detail);
    await _context.SaveChangesAsync();

    HttpContext.Session.Remove("HoaDon");

    var gmail = _config["Email:Address"];
    var appPassword = _config["Email:AppPassword"];

    if (!string.IsNullOrWhiteSpace(gmail) && !string.IsNullOrWhiteSpace(appPassword))
    {
        var body = new StringBuilder()
            .AppendLine($"<p>Đơn hàng #{order.MaHoaDon} đã được tiếp nhận.</p>")
            .AppendLine("<ul>");

        foreach (var item in hoaDon.ChiTietHoaDons)
        {
            var title = System.Net.WebUtility.HtmlEncode(item.MovieObj.Title);
            var subtotal = item.SoLuong * item.MovieObj.Price;
            body.AppendLine($"<li>{item.SoLuong} × {title} — {subtotal:N0} ₫</li>");
        }

        body.AppendLine("</ul>")
            .AppendLine($"<p>Tổng tiền: {order.TongTien:N0} ₫</p>");

        await EmailServiceNew.SendMailGoogleSmtp(
            gmail, detail.Email, "Xác nhận đơn hàng", body.ToString(), gmail, appPassword);
    }

    return View("CheckoutCompleted");
}
        // GET: Movies
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Movies.Include(m => m.GenreObj);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Movies/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies
                .Include(m => m.GenreObj)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // GET: Movies/Create
        public IActionResult Create()
        {
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name");
            return View();
        }

        // POST: Movies/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(Movie movie)
{
    if (ModelState.IsValid)
    {
        movie.PicturePath = await SaveImageAsync(movie.PictureUpload)
            ?? "/images/no-image.jpg";

        _context.Add(movie);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
    return View(movie);
}

        // GET: Movies/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies.FindAsync(id);
            if (movie == null)
            {
                return NotFound();
            }
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
            return View(movie);
        }

        // POST: Movies/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Edit(int id, Movie movie)
{
    if (id != movie.ID)
    {
        return NotFound();
    }

    if (ModelState.IsValid)
    {
        var existingMovie = await _context.Movies
            .AsNoTracking()
            .SingleOrDefaultAsync(item => item.ID == id);

        if (existingMovie == null)
        {
            return NotFound();
        }

        movie.PicturePath = await SaveImageAsync(movie.PictureUpload)
            ?? existingMovie.PicturePath
            ?? "/images/no-image.jpg";

        try
        {
            _context.Update(movie);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!MovieExists(movie.ID))
            {
                return NotFound();
            }

            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
    return View(movie);
}

        // GET: Movies/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies
                .Include(m => m.GenreObj)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // POST: Movies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie != null)
            {
                _context.Movies.Remove(movie);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MovieExists(int id)
        {
            return _context.Movies.Any(e => e.ID == id);
        }
    }
}
