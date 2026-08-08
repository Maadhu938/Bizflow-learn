using AutoMapper;
using BizFlow.Domain.Entities;
using BizFlow.Application.DTOs;
using BizFlow.Domain.Interfaces;
using BizFlow.Application.Interfaces;

namespace BizFlow.Application.Services
{
    public class MaterialService : IMaterialService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public MaterialService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MaterialDto>> GetAllMaterialsAsync()
        {
            var materials = await _unitOfWork.Repository<Material>().GetAllAsync();
            return _mapper.Map<IEnumerable<MaterialDto>>(materials);
        }

        public async Task<MaterialDto?> GetMaterialByIdAsync(Guid id)
        {
            var material = await _unitOfWork.Repository<Material>().GetByIdAsync(id);
            return _mapper.Map<MaterialDto>(material);
        }

        public async Task<MaterialDto> CreateMaterialAsync(CreateMaterialDto createDto)
        {
            var material = _mapper.Map<Material>(createDto);
            material.Id = Guid.NewGuid();
            material.CreatedAt = DateTime.UtcNow;
            material.IsActive = true;

            await _unitOfWork.Repository<Material>().AddAsync(material);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<MaterialDto>(material);
        }

        public async Task<MaterialDto?> UpdateMaterialAsync(Guid id, UpdateMaterialDto updateDto)
        {
            var material = await _unitOfWork.Repository<Material>().GetByIdAsync(id);
            if (material == null) return null;

            _mapper.Map(updateDto, material);

            await _unitOfWork.Repository<Material>().UpdateAsync(material);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<MaterialDto>(material);
        }

        public async Task<bool> DeleteMaterialAsync(Guid id)
        {
            var material = await _unitOfWork.Repository<Material>().GetByIdAsync(id);
            if (material == null) return false;

            await _unitOfWork.Repository<Material>().DeleteAsync(material);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ActivateMaterialAsync(Guid id)
        {
            var material = await _unitOfWork.Repository<Material>().GetByIdAsync(id);
            if (material == null) return false;

            material.IsActive = true;

            await _unitOfWork.Repository<Material>().UpdateAsync(material);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeactivateMaterialAsync(Guid id)
        {
            var material = await _unitOfWork.Repository<Material>().GetByIdAsync(id);
            if (material == null) return false;

            material.IsActive = false;

            await _unitOfWork.Repository<Material>().UpdateAsync(material);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
