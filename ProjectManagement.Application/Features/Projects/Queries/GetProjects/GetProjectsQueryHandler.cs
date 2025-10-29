using MediatR;
using Microsoft.EntityFrameworkCore;
using ProjectManagement.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagement.Application.Features.Projects.Queries.GetProjects
{
    public class GetProjectsQueryHandler : IRequestHandler<GetProjectsQuery, PagedResult<ProjectDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetProjectsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedResult<ProjectDto>> Handle(GetProjectsQuery request, CancellationToken cancellationToken)
        {
            var query = _unitOfWork.ProjectRepository.GetQueryable()
                .Include(p => p.Tasks)
                .AsQueryable();

            // Apply filtering
            if (!string.IsNullOrEmpty(request.SearchTerm))
            {
                query = query.Where(p => p.Name.Contains(request.SearchTerm) ||
                                        p.Description.Contains(request.SearchTerm));
            }

            if (request.Status.HasValue)
            {
                query = query.Where(p => p.Status == request.Status.Value);
            }

            if (request.MinBudget.HasValue)
            {
                query = query.Where(p => p.Budget >= request.MinBudget.Value);
            }

            if (request.MaxBudget.HasValue)
            {
                query = query.Where(p => p.Budget <= request.MaxBudget.Value);
            }

            // Apply sorting
            query = request.SortBy?.ToLower() switch
            {
                "name" => request.SortDescending ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name),
                "budget" => request.SortDescending ? query.OrderByDescending(p => p.Budget) : query.OrderBy(p => p.Budget),
                "startdate" => request.SortDescending ? query.OrderByDescending(p => p.StartDate) : query.OrderBy(p => p.StartDate),
                _ => request.SortDescending ? query.OrderByDescending(p => p.Id) : query.OrderBy(p => p.Id)
            };

            // Get total count for pagination
            var totalCount = await query.CountAsync();

            // Apply pagination
            var projects = await query
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(p => new ProjectDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    StartDate = p.StartDate,
                    EndDate = p.EndDate,
                    Status = p.Status,
                    Budget = p.Budget,
                    TaskCount = p.Tasks.Count
                })
                .ToListAsync();

            return new PagedResult<ProjectDto>
            {
                Items = projects,
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };
        }
    }
}
