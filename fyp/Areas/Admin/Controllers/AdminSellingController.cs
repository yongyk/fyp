using fyp.Data;
using fyp.Models;
using fyp.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Rotativa.AspNetCore;


namespace fyp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles=SD.Role_Admin)]
    public class AdminSellingController : Controller
    {
        private readonly ApplicationDbContext _db;
        public AdminSellingController(ApplicationDbContext db)
        {
            _db=db;
            _db.Sellings.Include(u => u.ApplicationSlot);
           
        }
        
        public IActionResult Index()
        {
            List<Selling> sell = _db.Sellings.Include(u => u.ApplicationSlot).ToList();
            return View(sell);
        }


		public async Task<IActionResult> GenerateReport()
		{
            List<Selling> sellings = _db.Sellings.Include(u => u.ApplicationSlot).ToList();
            var pdf = new ViewAsPdf("Report", sellings)
            {
                PageSize = Rotativa.AspNetCore.Options.Size.A4,
                FileName = $"Report_{DateTime.Now:yyyyMMddHHmmss}.pdf"
            };


            ViewBag.BaseUrl = $"{Request.Scheme}://{Request.Host}";

            return pdf;
        }


		#region API CALLS
		[HttpGet]
        public IActionResult GetAll()
        {
          
             List<Selling> objSelling = _db.Sellings.Include(u => u.ApplicationSlot).ToList();

            //List<OrderHeader> orderHeaderList = _db.OrderHeaders.Include(p => p.ApplicationUser).ToList();
            return Json(new { data = objSelling });
        }

        #endregion
    }
}
