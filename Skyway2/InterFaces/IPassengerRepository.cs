using Skyway2.Common;
using Skyway2.Dtos;
using Skyway2.Entities;

namespace Skyway2.InterFaces;

public interface IPassengerRepository
{
    public Task<Response<List<PassengerDto>>>GetPassengersAsync();
    public Task<Response<List<PassengerDto>>>GetPassengersById(int PassengerId);
    public Task<Response<bool>> DeleteMyAccount(string userId);
   // public Task<Response<int>>CreatePassenger(CreatePassengerDto passengerDto);
    public Task<Response<bool>> UpdatePassenger(int PassengerId, UpdatePassengerDto  passengerDto);
    public Task<Response<bool>> DeletePassenger(int PassengerId);
    public Task<Response<PassengerDto>> GetMyProfile(string userId);

    public Task<Response<bool>> UpdateMyProfile(
        string userId,
        UpdatePassengerDto passengerDto);

}