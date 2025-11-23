using AutoMapper;
using ExpenseAssistant.Application.DTOs.Responses.SavingGoals;
using ExpenseAssistant.Application.Queries.SavingGoals;
using ExpenseAssistant.Domain.Entities;
using ExpenseAssistant.Domain.Enums.SavingType;
using ExpenseAssistant.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ExpenseAssistant.Application.Handlers.SavingGoals
{
	public class GetSavingTypesQueryHandler : IRequestHandler<GetSavingTypesQuery, List<SavingTypeResponse>>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;
		private readonly ILogger<GetSavingTypesQueryHandler> _logger;

		public GetSavingTypesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetSavingTypesQueryHandler> logger)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
			_logger = logger;
		}

		public async Task<List<SavingTypeResponse>> Handle(GetSavingTypesQuery request, CancellationToken cancellationToken)
		{
			try
			{
				var savingTypesQuery = _unitOfWork.GetRepository<SavingType>()
					.Entities
					.AsNoTracking()
					.Where(st => !st.DeletedTime.HasValue);

				if (request.Status.HasValue)
				{
					var statusValue = request.Status.Value.ToString();
					savingTypesQuery = savingTypesQuery.Where(st => st.Status == statusValue);
				}

				var savingTypes = await savingTypesQuery
					.OrderBy(st => st.Name)
					.ToListAsync(cancellationToken);

				return _mapper.Map<List<SavingTypeResponse>>(savingTypes);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "GetSavingTypes: An error occurred while retrieving saving types.");
				throw;
			}
		}
	}
}

