using NADRASystem.DTOs;
using NADRASystem.Models;
//using NADRASystem.MODELS;
using NADRASystem.Repositories;

namespace NADRASystem.Services
{
    public interface ICitizenService
    {
        Task<IEnumerable<CitizenResponseDto>> GetAllCitizensAsync();
        Task<CitizenResponseDto?> GetCitizenByIdAsync(int id);
        Task<CitizenResponseDto?> GetCitizenByCNICAsync(string cnic);
        Task<CitizenResponseDto> CreateCitizenAsync(CitizenCreateDto dto);
        Task<CitizenResponseDto> UpdateCitizenAsync(int id, CitizenUpdateDto dto);
        Task<bool> DeactivateCitizenAsync(int id);
    }

    public class CitizenService : ICitizenService
    {
        private readonly ICitizenRepository _repository;

        public CitizenService(ICitizenRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<CitizenResponseDto>> GetAllCitizensAsync()
        {
            var citizens = await _repository.GetAllAsync();
            return citizens.Select(MapToDto);
        }

        public async Task<CitizenResponseDto?> GetCitizenByIdAsync(int id)
        {
            var citizen = await _repository.GetByIdAsync(id);
            return citizen != null ? MapToDto(citizen) : null;
        }

        public async Task<CitizenResponseDto?> GetCitizenByCNICAsync(string cnic)
        {
            var citizen = await _repository.GetByCNICAsync(cnic);
            return citizen != null ? MapToDto(citizen) : null;
        }

        public async Task<CitizenResponseDto> CreateCitizenAsync(CitizenCreateDto dto)
        {
            if (await _repository.CNICExistsAsync(dto.CNIC))
            {
                throw new InvalidOperationException("CNIC already exists");
            }

            var citizen = new CitizenModel
            {
                FullName = dto.FullName,
                CNIC = dto.CNIC,
                FatherName = dto.FatherName,
                DateOfBirth = dto.DateOfBirth,
                Gender = dto.Gender,
                Address = dto.Address,
                MaritalStatus = dto.MaritalStatus,
                Nationality = "Pakistani",
                IsAlive = true,
                CreatedDate = DateTime.UtcNow
            };

            var created = await _repository.CreateAsync(citizen);
            return MapToDto(created);
        }

        public async Task<CitizenResponseDto> UpdateCitizenAsync(int id, CitizenUpdateDto dto)
        {
            var citizen = await _repository.GetByIdAsync(id);
            if (citizen == null)
            {
                throw new KeyNotFoundException("Citizen not found");
            }

            if (dto.FullName != null) citizen.FullName = dto.FullName;
            if (dto.FatherName != null) citizen.FatherName = dto.FatherName;
            if (dto.Gender != null) citizen.Gender = dto.Gender;
            if (dto.Address != null) citizen.Address = dto.Address;
            if (dto.MaritalStatus != null) citizen.MaritalStatus = dto.MaritalStatus;
            if (dto.IsAlive.HasValue) citizen.IsAlive = dto.IsAlive.Value;

            var updated = await _repository.UpdateAsync(citizen);
            return MapToDto(updated);
        }

        public async Task<bool> DeactivateCitizenAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        private static CitizenResponseDto MapToDto(CitizenModel citizen)
        {
            return new CitizenResponseDto
            {
                CitizenId = citizen.CitizenId,
                FullName = citizen.FullName,
                CNIC = citizen.CNIC,
                FatherName = citizen.FatherName,
                DateOfBirth = citizen.DateOfBirth,
                Gender = citizen.Gender,
                Address = citizen.Address,
                MaritalStatus = citizen.MaritalStatus,
                Nationality = citizen.Nationality,
                IsAlive = citizen.IsAlive,
                CreatedDate = citizen.CreatedDate
            };
        }
    }
}