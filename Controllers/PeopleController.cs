using ContactManagerDAL;
using ContactManagerDAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ContactManagerApp.Controllers;

[ApiController]
[Route("api/PersonalDataApi/")]
public class PersonalDataApiController(AppDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var allData = await dbContext.PersonalData.ToListAsync();
        return Ok(allData);
    }
    
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] PersonalData updatedData)
    {
        if (id != updatedData.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var dbData = await dbContext.PersonalData.FindAsync(id);
        if (dbData == null)
        {
            return NotFound();
        }
        
        dbData.Name = updatedData.Name;
        dbData.DateOfBirth = updatedData.DateOfBirth;
        dbData.Married = updatedData.Married;
        dbData.Phone = updatedData.Phone;
        dbData.Salary = updatedData.Salary;
        
        await dbContext.SaveChangesAsync();
        return NoContent();
    }
    
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var dataToDelete = await dbContext.PersonalData.FindAsync(id);
        if (dataToDelete == null)
        {
            return NotFound();
        }

        dbContext.PersonalData.Remove(dataToDelete);
        await dbContext.SaveChangesAsync();

        return Ok(dataToDelete);
    }
}