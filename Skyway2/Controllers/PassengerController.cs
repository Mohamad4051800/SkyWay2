using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Skyway2.InterFaces;
using Skyway2.Dtos;

namespace Skyway2.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PassengerController(
    IPassengerRepository passengerRepository,
    ITicketRepository _ticketRepository) : ControllerBase
{
    [HttpGet("MyProfile")]
    [Authorize(Roles = "Passenger")]
    public async Task<IActionResult> GetMyProfile()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId == null)
            return Unauthorized();

        var result = await passengerRepository.GetMyProfile(userId);

        return StatusCode(result.statusCode, result);
    }

    [HttpPut("MyProfile")]
    [Authorize(Roles = "Passenger")]
    public async Task<IActionResult> UpdateMyProfile(
        UpdatePassengerDto passengerDto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId == null)
            return Unauthorized();

        var result = await passengerRepository.UpdateMyProfile(
            userId, passengerDto);

        return StatusCode(result.statusCode, result);
    }
    [HttpGet("MyTickets")]
    [Authorize(Roles = "Passenger")]
    public async Task<IActionResult> GetMyTickets()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId == null)
            return Unauthorized();

        var result = await _ticketRepository.GetPassengerTickets(userId);

        return StatusCode(result.statusCode, result);
    }
    [HttpDelete("{PassengerId}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeletePassenger(int PassengerId)
    {
        var response = await passengerRepository.DeletePassenger(PassengerId);
        return StatusCode(response.statusCode, response);
    }
    [HttpDelete("DeleteMyAccount")]
    [Authorize(Roles = "Passenger")]
    public async Task<IActionResult> DeleteMyAccount()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var response = await passengerRepository.DeleteMyAccount(userId!);

        return StatusCode(response.statusCode, response);
    }
}