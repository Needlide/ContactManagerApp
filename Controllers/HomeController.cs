using System.Diagnostics;
using System.Globalization;
using System.Text;
using ContactManagerApp.Models;
using Microsoft.AspNetCore.Mvc;
using ContactManagerDAL.Entities;
using ContactManagerDAL;

namespace ContactManagerApp.Controllers;

public class HomeController(AppDbContext dbContext) : Controller
{
    public IActionResult People()
    {
        return View();
    }
    
    public async Task<IActionResult> Upload(IFormFile? csvFile)
    {
        if (!ModelState.IsValid || csvFile == null || csvFile.Length == 0)
        {
            ModelState.AddModelError(string.Empty, "Please upload a file");
            return View();
        }

        await using var stream = csvFile.OpenReadStream();
        using var reader = new StreamReader(stream, Encoding.UTF8);

        var headerLine = await reader.ReadLineAsync();
        while (!reader.EndOfStream)
        {
            var line = await reader.ReadLineAsync();
            var values = line?.Split(',');
            
            if (values != null && values.Length != 5) continue;
            var personalData = new PersonalData
            {
                Name = values[0].Trim(),
                DateOfBirth = DateTime.SpecifyKind(
                    DateTime.ParseExact(values[1].Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture),
                    DateTimeKind.Utc
                ),
                Married = bool.Parse(values[2].Trim()),
                Phone = values[3].Trim(),
                Salary = decimal.Parse(values[4].Trim(), CultureInfo.InvariantCulture)
            };
                
            dbContext.PersonalData.Add(personalData);
        }
        
        await dbContext.SaveChangesAsync();
        
        TempData["Success"] = "Your record has been uploaded successfully";
        return RedirectToAction(nameof(Upload));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}