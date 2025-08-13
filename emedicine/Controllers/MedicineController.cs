
using emedicine.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmediciMart.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicinesController : ControllerBase
    {

        
        

        

        #region Fields
        private readonly EmedicineContext _context;
        private readonly IWebHostEnvironment _environment;
        #endregion

        #region Constructor
        public MedicinesController(EmedicineContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }
        #endregion

        #region Get All
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Medicine>>> GetMedicines()
        {
            try
            {
                var medicines = await _context.Medicines.ToListAsync();
                foreach (var med in medicines)
                {
                    if (!string.IsNullOrEmpty(med.ImageUrl))
                    {
                        med.ImageUrl = $"{Request.Scheme}://{Request.Host}/uploads/{med.ImageUrl}";
                    }
                }
                return Ok(medicines);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error fetching medicines: " + ex.Message);
            }
        }
        #endregion

        [HttpGet("{id}/image")]
        public IActionResult GetImage(int id)
        {
            var medicine = _context.Medicines.Find(id);
            if (medicine == null || string.IsNullOrEmpty(medicine.ImageUrl))
                return NotFound();

            var path = Path.Combine(_environment.WebRootPath, "uploads", medicine.ImageUrl);
            var imageBytes = System.IO.File.ReadAllBytes(path);
            return File(imageBytes, "image/jpeg");
        }

        //#region Get count
        //[HttpGet]
        //public async Task<ActionResult<IEnumerable<Medicine>>> GetMedicinecount()
        //{
        //    var count = _context.Medicines.Count();
        //    return await count

        //        .ToListAsync();
        //}
        //#endregion

        #region Get By Id
        [HttpGet("{id}")]
        public async Task<ActionResult<Medicine>> GetMedicine(int id)
        {
            var medicine = await _context.Medicines
                
                .FirstOrDefaultAsync(m => m.Id == id);

            if (medicine == null)
                return NotFound();

            return medicine;
        }
        #endregion


        #region post
        
        [HttpPost]
        public async Task<IActionResult> PostMedicine([FromForm] CreateMedicineDto dto)
        {
            try
            {
                if (dto == null)
                    return BadRequest("No data received");

                // File save logic
                string imageName = null;
                if (dto.ImageUrl != null && dto.ImageUrl.Length > 0)
                {
                    var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");

                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    imageName = Guid.NewGuid().ToString() + Path.GetExtension(dto.ImageUrl.FileName);
                    var filePath = Path.Combine(uploadsFolder, imageName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await dto.ImageUrl.CopyToAsync(stream);
                    }
                }

                // Add to DB
                var medicine = new Medicine
                {
                    Name = dto.Name,
                    Manufacturer = dto.Manufacturer,
                    UnitPrice = dto.UnitPrice,
                    Discount = dto.Discount,
                    Quantity = dto.Quantity,
                    ExpDate = dto.ExpDate,
                    Status = dto.Status,
                    ImageUrl = imageName,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.Medicines.Add(medicine);
                await _context.SaveChangesAsync();

                return Ok(medicine);
            }
            catch (Exception ex)
            {
                // 👇 THIS IS CRUCIAL: logs the real issue
                return StatusCode(500, "Server crashed: " + ex.Message);
            }
        }


        #endregion

        #region put
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMedicine(int id, [FromForm] UpdateMedicineDto dto)
        {
            if (dto == null || id <= 0)
                return BadRequest("Invalid data");

            var medicine = await _context.Medicines.FindAsync(id);
            if (medicine == null)
                return NotFound();

            medicine.Name = dto.Name;
            medicine.UnitPrice = dto.UnitPrice;
            medicine.Discount = dto.Discount;
            medicine.Quantity = dto.Quantity;
            medicine.ExpDate = dto.ExpDate;

            if (dto.Image != null && dto.Image.Length > 0)
            {
                var imagePath = Path.Combine("wwwroot/Uploads", dto.Image.FileName);
                using (var stream = new FileStream(imagePath, FileMode.Create))
                {
                    await dto.Image.CopyToAsync(stream);
                }

                medicine.ImageUrl = dto.Image.FileName;
            }

            await _context.SaveChangesAsync();
            return Ok();
        }

        #endregion



        #region Delete
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMedicine(int id)
        {
            var medicine = await _context.Medicines.FindAsync(id);
            if (medicine == null)
                return NotFound();

            _context.Medicines.Remove(medicine);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        #endregion
    }
}
