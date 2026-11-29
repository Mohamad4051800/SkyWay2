using Skyway2.Common;
using Skyway2.Dtos;

namespace Skyway2.InterFaces;

public interface IAdminRepository
{
    Task<Response<List<AdminUserDto>>> GetAllAdmins();
    Task<Response<List<PassengerDto>>> GetAllPassengers();
    Task<Response<string>> CreateAdmin(CreateAdminDto dto);
    Task<Response<string>> CreatePassenger(CreatePassengerDto dto);
}