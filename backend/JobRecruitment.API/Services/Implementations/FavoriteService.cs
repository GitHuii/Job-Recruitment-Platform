using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using JobRecruitment.API.DTOs;
using JobRecruitment.API.DTOs.Job;
using JobRecruitment.API.Entities;
using JobRecruitment.API.Exceptions;
using JobRecruitment.API.Repositories.Interfaces;
using JobRecruitment.API.Services.Interfaces;

namespace JobRecruitment.API.Services.Implementations
{
    public class FavoriteService : IFavoriteService
    {
        private readonly IFavoriteJobRepository _favoriteRepo;
        private readonly IJobRepository _jobRepo;
        private readonly ICurrentUserService _currentUser;
        private readonly IMapper _mapper;

        public FavoriteService(
            IFavoriteJobRepository favoriteRepo,
            IJobRepository jobRepo,
            ICurrentUserService currentUser,
            IMapper mapper)
        {
            _favoriteRepo = favoriteRepo;
            _jobRepo = jobRepo;
            _currentUser = currentUser;
            _mapper = mapper;
        }

        public async Task AddAsync(Guid jobId)
        {
            var candidateId = _currentUser.UserId;

            // Check if job exists
            var job = await _jobRepo.GetByIdAsync(jobId);
            if (job == null)
                throw new NotFoundException("Job not found.");

            // Check if already in favorites
            var isAlreadyFavorite = await _favoriteRepo.IsFavoriteAsync(candidateId, jobId);
            if (isAlreadyFavorite)
                throw new ConflictException("Đã lưu việc làm này rồi");

            var favorite = new FavoriteJob
            {
                CandidateId = candidateId,
                JobId = jobId,
                CreatedAt = DateTime.UtcNow
            };

            await _favoriteRepo.AddAsync(favorite);
        }

        public async Task RemoveAsync(Guid jobId)
        {
            var candidateId = _currentUser.UserId;

            // Check if exists in favorites
            var isFavorite = await _favoriteRepo.IsFavoriteAsync(candidateId, jobId);
            if (!isFavorite)
                throw new NotFoundException("Favorite job not found.");

            await _favoriteRepo.RemoveAsync(candidateId, jobId);
        }

        public async Task<PaginationResponse<JobResponse>> GetMyFavoritesAsync(int page, int pageSize)
        {
            var candidateId = _currentUser.UserId;
            var (items, total) = await _favoriteRepo.GetByCandidateIdAsync(candidateId, page, pageSize);

            var jobResponses = new List<JobResponse>();
            foreach (var favorite in items)
            {
                jobResponses.Add(_mapper.Map<JobResponse>(favorite.Job));
            }

            return new PaginationResponse<JobResponse>
            {
                Items = jobResponses,
                Page = page,
                PageSize = pageSize,
                TotalItems = total,
                TotalPages = (int)Math.Ceiling((double)total / pageSize)
            };
        }
    }
}
