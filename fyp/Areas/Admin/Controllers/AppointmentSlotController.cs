using fyp.Data;
using Microsoft.AspNetCore.Mvc;
using fyp.Models;
using Microsoft.AspNetCore.Authorization;
using fyp.Utility;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace fyp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class AppointmentSlotController : Controller
    {
        private readonly ApplicationDbContext _db;
        public AppointmentSlotController(ApplicationDbContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            List<AppointmentSlot> appointmentSlotList = _db.AppointmentSlots.ToList();
            return View(appointmentSlotList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(AppointmentSlot obj)
        {
            /*
            if (ModelState.IsValid)
            {
                _db.AppointmentSlots.Add(obj);
                _db.SaveChanges();
                TempData["success"] = "Slot created successfully";
                return RedirectToAction("Index", "AppointmentSlot");
            }
            return View();
            */

            if (ModelState.IsValid)
            {
                // Validate the date format (yyyy-MM-dd)
                DateTime date;
                if (DateTime.TryParseExact(obj.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                {
                    // Validate the time format (HH:mm)
                    DateTime time;
                    if (DateTime.TryParseExact(obj.Time, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out time))
                    {
                        // Both date and time are valid, proceed with saving the appointment
                        _db.AppointmentSlots.Add(obj);
                        _db.SaveChanges();
                        TempData["success"] = "Slot created successfully";
                        return RedirectToAction("Index", "AppointmentSlot");
                    }
                    else
                    {
                        // If time format is invalid, add an error to the model state
                        ModelState.AddModelError("Time", "Invalid time format");
                    }
                }
                else
                {
                    // If date format is invalid, add an error to the model state
                    ModelState.AddModelError("Date", "Invalid date format");
                }
            }

            // If model state is not valid, return the view with validation errors
            return View(obj);
        }

        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            AppointmentSlot? slot = _db.AppointmentSlots.FirstOrDefault(c => c.Id == id);
            if (slot == null)
            {
                return NotFound();
            }
            return View(slot);
        }

        [HttpPost]
        public IActionResult Edit(AppointmentSlot obj)
        {
            /*
            if (ModelState.IsValid)
            {
                _db.AppointmentSlots.Update(obj);
                _db.SaveChanges();
                TempData["success"] = "slot updated successfully";

                return RedirectToAction("Index", "AppointmentSlot");
            }
            return View();
            */

            if (ModelState.IsValid)
            {
                // Validate the date format (yyyy-MM-dd)
                DateTime date;
                if (DateTime.TryParseExact(obj.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                {
                    // Validate the time format (HH:mm)
                    DateTime time;
                    if (DateTime.TryParseExact(obj.Time, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out time))
                    {
                        // Both date and time are valid, proceed with updating the appointment
                        _db.AppointmentSlots.Update(obj);
                        _db.SaveChanges();
                        TempData["success"] = "Slot updated successfully";

                        return RedirectToAction("Index", "AppointmentSlot");
                    }
                    else
                    {
                        // If time format is invalid, add an error to the model state
                        ModelState.AddModelError("Time", "Invalid time format");
                    }
                }
                else
                {
                    // If date format is invalid, add an error to the model state
                    ModelState.AddModelError("Date", "Invalid date format");
                }
            }

            // If model state is not valid, return the view with validation errors
            return View(obj);


        }
        /*
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            AppointmentSlot? slot = _db.AppointmentSlots.FirstOrDefault(c => c.Id == id);
            if (slot == null)
            {
                return NotFound();
            }
            return View(slot);
        }

        */
        /*
        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePOST(int? id)
        {
            AppointmentSlot? slot = _db.AppointmentSlots.Find(id);
            if (slot == null)
            {
                return NotFound();

            }

            _db.AppointmentSlots.Remove(slot);
            _db.SaveChanges();
            TempData["success"] = "Category deleted successfully";

            return RedirectToAction("Index", "AppointmentSlot");

        }
        */

        #region API CALLS
        
       

        [HttpDelete]
     //   [ActionName("Delete")]
        public IActionResult Delete(int? id)
        {
            AppointmentSlot? slot = _db.AppointmentSlots.Find(id);
            if (slot == null)
            {
                return Json(new { success = false, message = "Error while deleting" });

            }

            _db.AppointmentSlots.Remove(slot);
            _db.SaveChanges();
          //  TempData["success"] = "Slot deleted successfully";


            return Json(new { success = true, message = "Delete successful" });
        }
        /*
        catch (Exception ex)
        {
            _logger.LogError("Error deleting product with ID {ProductId}: {Error}", id, ex.Message);
            return Json(new { success = false, message = $"Error while deleting: {ex.Message}" });
        }
        */
    }
    #endregion

}

