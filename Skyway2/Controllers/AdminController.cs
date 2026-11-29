using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Skyway2.Dtos;
using Skyway2.InterFaces;

namespace Skyway2.Controllers;

[Route("api/v1/[controller]/[action]")]
[ApiController]
[Authorize(Roles = "Admin")]
public class AdminController(IAdminRepository _adminRepository) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllAdmins()
    {
        var response = await _adminRepository.GetAllAdmins();
        return StatusCode(response.statusCode, response);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllPassengers()
    {
        var response = await _adminRepository.GetAllPassengers();
        return StatusCode(response.statusCode, response);
    }
    [HttpPost]
    public async Task<IActionResult> CreateAdmin(CreateAdminDto dto)
    {
        var response = await _adminRepository.CreateAdmin(dto);
        return StatusCode(response.statusCode, response);
    }
    [HttpPost]
    public async Task<IActionResult> CreatePassenger(CreatePassengerDto dto)
    {
        var response = await _adminRepository.CreatePassenger(dto);
        return StatusCode(response.statusCode, response);
    }
}