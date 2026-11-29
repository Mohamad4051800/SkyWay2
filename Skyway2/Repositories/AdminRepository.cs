
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Skyway2.Common;
using Skyway2.Dtos;
using Skyway2.Entities;
using Skyway2.InterFaces;

namespace Skyway2.Repositories;

public class AdminRepository(
    AppDbContext _context,
    UserManager<ApplicationUser> _userManager,
    RoleManager<IdentityRole> _roleManager) : IAdminRepository
{
    // Get All Admins
    public async Task<Response<List<AdminUserDto>>> GetAllAdmins()
    {
        var response = new Response<List<AdminUserDto>>
        {
            payload = new List<AdminUserDto>()
        };

        try
        {
            var admins = await _userManager.GetUsersInRoleAsync("Admin");

            if (!admins.Any())
            {
                response.statusCode = 404;
                response.message = "ادمینی یافت نشد";
                response.devMessage = "No Admins Found";
                response.title = "Get All Admins";
                response.messageLevel = MessageLevel.Admin;
                return response;
            }

            response.payload = admins.Select(admin => new AdminUserDto
            {
                Id = admin.Id,
                FirstName = admin.FirstName ?? "",
                LastName = admin.LastName ?? "",
                Email = admin.Email ?? "",
                PhoneNumber = admin.PhoneNumber ?? ""
            }).ToList();

            response.statusCode = 200;
            response.message = "لیست ادمین‌ها با موفقیت دریافت شد";
            response.title = "Get All Admins";
            response.messageLevel = MessageLevel.Admin;
        }
        catch (Exception ex)
        {
            response.payload = null;
            response.statusCode = 500;
            response.message = "خطا در دریافت لیست ادمین‌ها";
            response.devMessage = ex.Message;
            response.messageLevel = MessageLevel.Admin;
        }

        return response;
    }

    // Get All Passengers
    public async Task<Response<List<PassengerDto>>> GetAllPassengers()
    {
        var response = new Response<List<PassengerDto>>
        {
            payload = new List<PassengerDto>()
        };

        try
        {
            var passengers = await _context.Passengers
                .Include(p => p.ApplicationUser)
                .ToListAsync();

            if (!passengers.Any())
            {
                response.statusCode = 404;
                response.message = "مسافری یافت نشد";
                response.devMessage = "No Passengers Found";
                response.title = "Get All Passengers";
                response.messageLevel = MessageLevel.Admin;
                return response;
            }

            response.payload = passengers.Select(p => new PassengerDto
            {
                PassengerId = p.PassengerId,
                FirstName = p.ApplicationUser.FirstName,
                LastName = p.ApplicationUser.LastName,
                Email = p.ApplicationUser.Email!,
                PhoneNumber = p.ApplicationUser.PhoneNumber!,
                DateOfBirth = p.DateOfBirth,
                NationalCode = p.NationalCode
            }).ToList();

            response.statusCode = 200;
            response.message = "لیست مسافران با موفقیت دریافت شد";
            response.title = "Get All Passengers";
            response.messageLevel = MessageLevel.Admin;
        }
        catch (Exception ex)
        {
            response.payload = null;
            response.statusCode = 500;
            response.message = "خطا در دریافت لیست مسافران";
            response.devMessage = ex.Message;
            response.messageLevel = MessageLevel.Admin;
        }

        return response;
    }
    // Create Admin
public async Task<Response<string>> CreateAdmin(CreateAdminDto dto)
{
    var response = new Response<string>();

    try
    {
        var user = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            PhoneNumber = dto.PhoneNumber
        };

        var result = await _userManager.CreateAsync(user, dto.Password);

        if (!result.Succeeded)
        {
            response.statusCode = 400;
            response.message = "خطا در ایجاد ادمین";
            response.devMessage = string.Join(", ", result.Errors.Select(e => e.Description));
            response.messageLevel = MessageLevel.Admin;
            return response;
        }

        var roleExists = await _roleManager.RoleExistsAsync("Admin");

        if (!roleExists)
        {
            await _userManager.DeleteAsync(user);

            response.statusCode = 400;
            response.message = "نقش ادمین در سیستم وجود ندارد";
            response.devMessage = "Admin role does not exist";
            response.messageLevel = MessageLevel.Admin;
            return response;
        }

        var roleResult = await _userManager.AddToRoleAsync(user, "Admin");

        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);

            response.statusCode = 400;
            response.message = "اختصاص نقش ادمین ناموفق بود";
            response.devMessage = string.Join(", ", roleResult.Errors.Select(e => e.Description));
            response.messageLevel = MessageLevel.Admin;
            return response;
        }

        response.payload = "Admin created successfully";
        response.statusCode = 200;
        response.message = "ادمین جدید با موفقیت ایجاد شد";
        response.title = "Create Admin";
        response.messageLevel = MessageLevel.Admin;
    }
    catch (Exception ex)
    {
        response.statusCode = 500;
        response.message = "خطا در ایجاد ادمین";
        response.devMessage = ex.Message;
        response.messageLevel = MessageLevel.Admin;
    }

    return response;
}
// Create Passenger
public async Task<Response<string>> CreatePassenger(CreatePassengerDto dto)
{
    var response = new Response<string>();

    try
    {
        // Check Passenger Role
        var roleExists = await _roleManager.RoleExistsAsync("Passenger");

        if (!roleExists)
        {
            response.statusCode = 400;
            response.message = "نقش مسافر در سیستم وجود ندارد";
            response.devMessage = "Passenger role does not exist";
            response.messageLevel = MessageLevel.Admin;
            return response;
        }

        // Create Application User
        var user = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            PhoneNumber = dto.PhoneNumber
        };

        var result = await _userManager.CreateAsync(user, dto.Password);

        if (!result.Succeeded)
        {
            response.statusCode = 400;
            response.message = "خطا در ایجاد حساب کاربری مسافر";
            response.devMessage = string.Join(", ",
                result.Errors.Select(e => e.Description));
            response.messageLevel = MessageLevel.Admin;
            return response;
        }

        // Assign Passenger Role
        var roleResult = await _userManager.AddToRoleAsync(user, "Passenger");

        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);

            response.statusCode = 400;
            response.message = "اختصاص نقش مسافر ناموفق بود";
            response.devMessage = string.Join(", ",
                roleResult.Errors.Select(e => e.Description));
            response.messageLevel = MessageLevel.Admin;
            return response;
        }

        // Create Passenger
        var passenger = new Passenger
        {
            DateOfBirth = dto.DateOfBirth,
            NationalCode = dto.NationalCode,
            ApplicationUserId = user.Id
        };

        _context.Passengers.Add(passenger);

        await _context.SaveChangesAsync();

        response.payload = "Passenger created successfully";
        response.statusCode = 200;
        response.message = "مسافر جدید با موفقیت ایجاد شد";
        response.title = "Create Passenger";
        response.messageLevel = MessageLevel.Admin;
    }
    catch (Exception ex)
    {
        response.statusCode = 500;
        response.message = "خطا در ایجاد مسافر";
        response.devMessage = ex.Message;
        response.messageLevel = MessageLevel.Admin;
    }

    return response;
}
}
