using NADRASystem.DTOs;
//using NADRASystem.Models;
using NADRASystem.Models;
using NADRASystem.Repositories;

namespace NADRASystem.Services
{
    public interface IUpdateRequestService
    {
        Task<IEnumerable<UpdateRequestResponseDto>> GetAllRequestsAsync();
        Task<UpdateRequestResponseDto?> GetRequestByIdAsync(int id);
        Task<IEnumerable<UpdateRequestResponseDto>> GetRequestsByDepartmentAsync(int deptId);
        Task<IEnumerable<UpdateRequestResponseDto>> GetPendingRequestsAsync();
        Task<UpdateRequestResponseDto> CreateRequestAsync(UpdateRequestCreateDto dto, int departmentId);
        Task<UpdateRequestResponseDto> ProcessRequestAsync(int id, UpdateRequestProcessDto dto);
    }

    public class UpdateRequestService : IUpdateRequestService
    {
        private readonly IUpdateRequestRepository _requestRepository;
        private readonly ICitizenRepository _citizenRepository;

        public UpdateRequestService(
            IUpdateRequestRepository requestRepository,
            ICitizenRepository citizenRepository)
        {
            _requestRepository = requestRepository;
            _citizenRepository = citizenRepository;
        }

        public async Task<IEnumerable<UpdateRequestResponseDto>> GetAllRequestsAsync()
        {
            var requests = await _requestRepository.GetAllAsync();
            return requests.Select(MapToDto);
        }

        public async Task<UpdateRequestResponseDto?> GetRequestByIdAsync(int id)
        {
            var request = await _requestRepository.GetByIdAsync(id);
            return request != null ? MapToDto(request) : null;
        }

        public async Task<IEnumerable<UpdateRequestResponseDto>> GetRequestsByDepartmentAsync(int deptId)
        {
            var requests = await _requestRepository.GetByDepartmentAsync(deptId);
            return requests.Select(MapToDto);
        }

        public async Task<IEnumerable<UpdateRequestResponseDto>> GetPendingRequestsAsync()
        {
            var requests = await _requestRepository.GetPendingAsync();
            return requests.Select(MapToDto);
        }

        public async Task<UpdateRequestResponseDto> CreateRequestAsync(UpdateRequestCreateDto dto, int departmentId)
        {
            var citizen = await _citizenRepository.GetByIdAsync(dto.CitizenId);
            if (citizen == null)
            {
                throw new KeyNotFoundException("Citizen not found");
            }

            // Validate that the field is updatable
            var allowedFields = new[] { "FullName", "FatherName", "Address", "Gender", "MaritalStatus" };
            if (!allowedFields.Contains(dto.RequestedField))
            {
                throw new InvalidOperationException($"Field '{dto.RequestedField}' cannot be updated via request");
            }

            // Get old value
            var oldValue = dto.RequestedField switch
            {
                "FullName" => citizen.FullName,
                "FatherName" => citizen.FatherName,
                "Address" => citizen.Address,
                "Gender" => citizen.Gender,
                "MaritalStatus" => citizen.MaritalStatus,
                _ => string.Empty
            };

            var request = new CitizenUpdateRequestModel
            {
                CitizenId = dto.CitizenId,
                RequestedByDepartmentId = departmentId,
                RequestedField = dto.RequestedField,
                OldValue = oldValue,
                NewValue = dto.NewValue,
                Status = "Pending",
                RequestedDate = DateTime.UtcNow
            };

            var created = await _requestRepository.CreateAsync(request);
            var result = await _requestRepository.GetByIdAsync(created.RequestId);
            return MapToDto(result!);
        }

        public async Task<UpdateRequestResponseDto> ProcessRequestAsync(int id, UpdateRequestProcessDto dto)
        {
            var request = await _requestRepository.GetByIdAsync(id);
            if (request == null)
            {
                throw new KeyNotFoundException("Request not found");
            }

            if (request.Status != "Pending")
            {
                throw new InvalidOperationException("Only pending requests can be processed");
            }

            request.Status = dto.Status;
            request.AdminComments = dto.AdminComments;
            request.ProcessedDate = DateTime.UtcNow;

            // If approved, update the citizen record
            if (dto.Status == "Approved")
            {
                var citizen = await _citizenRepository.GetByIdAsync(request.CitizenId);
                if (citizen != null)
                {
                    switch (request.RequestedField)
                    {
                        case "FullName":
                            citizen.FullName = request.NewValue;
                            break;
                        case "FatherName":
                            citizen.FatherName = request.NewValue;
                            break;
                        case "Address":
                            citizen.Address = request.NewValue;
                            break;
                        case "Gender":
                            citizen.Gender = request.NewValue;
                            break;
                        case "MaritalStatus":
                            citizen.MaritalStatus = request.NewValue;
                            break;
                    }
                    await _citizenRepository.UpdateAsync(citizen);
                }
            }

            var updated = await _requestRepository.UpdateAsync(request);
            return MapToDto(updated);
        }

        private static UpdateRequestResponseDto MapToDto(CitizenUpdateRequestModel request)
        {
            return new UpdateRequestResponseDto
            {
                RequestId = request.RequestId,
                CitizenId = request.CitizenId,
                CitizenName = request.Citizen.FullName,
                CNIC = request.Citizen.CNIC,
                RequestedByDepartmentId = request.RequestedByDepartmentId,
                DepartmentName = request.Department.DepartmentName,
                RequestedField = request.RequestedField,
                OldValue = request.OldValue,
                NewValue = request.NewValue,
                Status = request.Status,
                RequestedDate = request.RequestedDate,
                AdminComments = request.AdminComments,
                ProcessedDate = request.ProcessedDate
            };
        }
    }
}