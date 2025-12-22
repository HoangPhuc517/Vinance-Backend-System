using ExpenseAssistant.Application.DTOs.Responses.SePay;
using ExpenseAssistant.Application.DTOs.Responses.Wallets;

namespace ExpenseAssistant.Application.Mappers
{
	public class MappingProfile : Profile
	{
		public MappingProfile()
		{

            #region BasePaginatedList Mappings
            CreateMap(typeof(BasePaginatedList<>), typeof(BasePaginatedList<>));
            #endregion

            #region User Mappings
            CreateMap<User, RegisterRequest>().ReverseMap();
            CreateMap<User, AccountResponse>()
                .ForMember(dest => dest.DOB, opt => opt.MapFrom(src => src.Profile.DOB))
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Profile.Gender))
                .ForMember(dest => dest.Salary, opt => opt.MapFrom(src => src.Profile.Salary))
                .ForMember(dest => dest.Location, opt => opt.MapFrom(src => src.Profile.Location))
                .ForMember(dest => dest.Job, opt => opt.MapFrom(src => src.Profile.Job))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => !src.DeletedTime.HasValue));

            CreateMap<User, GetListAccountResponse>()
                .ForMember(dest => dest.DOB, opt => opt.MapFrom(src => src.Profile.DOB))
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Profile.Gender))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => !src.DeletedTime.HasValue));

            CreateMap<UpdateAccountRequest, User>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName))
                .ForPath(dest => dest.Profile.DOB, opt => opt.MapFrom(src => src.DOB))
                .ForPath(dest => dest.Profile.Gender, opt => opt.MapFrom(src => src.Gender))
                .ForPath(dest => dest.Profile.Salary, opt => opt.MapFrom(src => src.Salary))
                .ForPath(dest => dest.Profile.Location, opt => opt.MapFrom(src => src.Location))
                .ForPath(dest => dest.Profile.Job, opt => opt.MapFrom(src => src.Job));

            #endregion

            #region Transaction Mappings
            CreateMap<CreateExpenseRequest, Transaction>()
                .ForMember(dest => dest.Invoice, opt => opt.Ignore())
                .ForMember(dest => dest.TransactionDate, opt => opt.Ignore())
                .ForMember(dest => dest.Invoice, opt => opt.Ignore());


            CreateMap<Transaction, ExpenseResponse>()
                .ForMember(dest => dest.Category,
                    opt => opt.MapFrom(src => src.CategoryId != null
                        ? new CategoryInfo { Id = src.CategoryId }
                        : new CategoryInfo { Id = Guid.Empty }));

            CreateMap<Transaction, ExpenseDetailResponse>()
                .ForMember(dest => dest.Category,
                    opt => opt.MapFrom(src => src.CategoryId != null
                        ? new CategoryInfo { Id = src.CategoryId }
                        : new CategoryInfo { Id = Guid.Empty }));

            CreateMap<BasePaginatedList<Transaction>, BasePaginatedList<ExpenseResponse>>();

            CreateMap<List<ExpenseResponse>, List<ExpenseListResponse>>()
                .ConvertUsing((src, dest, context) =>
                    src.GroupBy(t => t.TransactionDate.ToOffset(TimeSpan.FromHours(7)).Date)
                    .OrderByDescending(g => g.Key)
                    .Select(g => new ExpenseListResponse
                    {
                        TransactionDate = g.Key,
                        Expenses = context.Mapper.Map<IList<ExpenseResponse>>(g.OrderByDescending(x => x.TransactionDate))
                    })
                    .ToList());

            CreateMap<ExpenseListEntityResponse, ExpenseListResponse>();

            #endregion

            #region Budget Mappings
            CreateMap<BudgetRequest, Budget>();

            CreateMap<Budget, BudgetListItemDto>()
                .ForMember(dest => dest.CategoryName, opt => opt.Ignore())
                .ForMember(dest => dest.CategoryIcon, opt => opt.Ignore());

            CreateMap<BasePaginatedList<Budget>, BasePaginatedList<BudgetListItemDto>>();
            CreateMap<Budget, GetBudgetDetailResponse>()
                .ForMember(dest => dest.CategoryName, opt => opt.Ignore())
                .ForMember(dest => dest.CategoryIcon, opt => opt.Ignore())
                .ForMember(dest => dest.DailyExpenses, opt => opt.Ignore())
                .ForMember(dest => dest.RecommendedDailySpending, opt => opt.Ignore())
                .ForMember(dest => dest.ExpectedTotalSpending, opt => opt.Ignore())
                .ForMember(dest => dest.ActualAverageDailySpending, opt => opt.Ignore());

            #endregion

            #region Category Mappings
            CreateMap<CreateDefaultCategoryRequest, DefaultCategory>()
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type.ToString()));

			CreateMap<DefaultCategory, DefaultCategoryResponse>();

			CreateMap<BasePaginatedList<DefaultCategory>, BasePaginatedList<DefaultCategoryResponse>>();

			CreateMap<CreatePersonalCategoryRequest, PersonalCategory>()
				.ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type.ToString()));

            CreateMap<DefaultCategory, CategoryInfo>();

            CreateMap<DefaultCategory, CategoryIsParentResponse>()
                .ForMember(dest => dest.Children, opt => opt.MapFrom(src =>
                    src.Children.Select(c => (object)c)
                        .Concat(src.PersonalCategories.Select(pc => (object)pc))
                ));

            CreateMap<PersonalCategory, CategoryIsParentResponse>()
                .ForMember(dest => dest.IsPersonal, opt => opt.MapFrom(src => true));
            #endregion

            #region SavingGoals Mappings
            CreateMap<SavingType, SavingTypeDetail>();
            CreateMap<SavingType, SavingTypeResponse>();
            CreateMap<SavingGoal, GetOwnSavingGoalResponse>()
            .ForMember(dest => dest.SavingType, opt => opt.MapFrom(src => src.SavingType))
		.ForMember(dest => dest.Wallet, opt => opt.MapFrom(src => src.Wallet));

			CreateMap<Wallet, WalletDetail>() 
		.ForMember(dest => dest.Bank, opt => opt.MapFrom(src => src.Bank));

			CreateMap<Bank, BankDetail>();

			CreateMap<SavingGoal, SavingSumary>()
                .ForMember(dest => dest.TotalTrans, opt => opt.MapFrom(src => src.Transactions.Count));

			CreateMap<Transaction, ColumnValue>()
			.ForMember(dest => dest.Label,
				opt => opt.MapFrom(src => src.CreatedTime.ToString("dd/MM/yyyy")))
			.ForMember(dest => dest.TotalSavingAmount,
				opt => opt.MapFrom(src => src.Amount));

			CreateMap<CreateSavingGoalRequest, SavingGoal>();

            CreateMap<UpdateSavingGoalRequest, SavingGoal>()
				.ForMember(dest => dest.SavingTypeId, opt => opt.Condition(src => src.SavingTypeId.HasValue))
				.ForMember(dest => dest.TargetAmount, opt => opt.Condition(src => src.TargetAmount.HasValue))
				.ForMember(dest => dest.Note, opt => opt.Condition(src => src.Note != null))
				.ForMember(dest => dest.StartDate, opt => 
				{
					opt.PreCondition(src => src.StartDate.HasValue);
					opt.MapFrom(src => src.StartDate!.Value.ToUniversalTime());
				})
				.ForMember(dest => dest.EndDate, opt => 
				{
					opt.PreCondition(src => src.EndDate.HasValue);
					opt.MapFrom(src => src.EndDate!.Value.ToUniversalTime());
				})
				.ForMember(dest => dest.Status, opt => opt.Condition(src => src.Status.HasValue));

            CreateMap<Transaction, GetSavingTransactionsResponse>();

            CreateMap<CreateSavingTransactionRequest, Transaction>();

            CreateMap<SavingGoal, SavingGoalRender>();

            CreateMap<SavingType, SavingTypeRender>();
            #endregion

            #region Event Mappings
            CreateMap<EventRequest, Event>();
            CreateMap<Event, GetEventDetailResponse>()
                .ForMember(dest => dest.AmountUsed, opt => opt.Ignore());
            CreateMap<Event, GetEventResponse>()
                .ForMember(dest => dest.AmountUsed, opt => opt.Ignore());
            CreateMap<BasePaginatedList<Event>, BasePaginatedList<GetEventResponse>>();
            //CreateMap<List<Event>, List<GetEventResponse>>();
            CreateMap<Transaction, EventTransaction>();
            #endregion

            #region Blog Mappings
            CreateMap<BlogRequest, Blog>()
                .ForMember(dest => dest.ContentJson, opt => opt.Ignore())
                .ForMember(dest => dest.ContentHtml, opt => opt.Ignore())
                .ForMember(dest => dest.ThumbnailUrl, opt => opt.Ignore());
            CreateMap<Blog, GetBlogDetailResponse>()
                .ForMember(dest => dest.ContentJson, opt => opt.MapFrom(src => src.ContentJson.ToString()))
                .ForMember(dest => dest.Category, opt => opt.Ignore());
            CreateMap<Blog, GetListBlogResponse>();
            CreateMap<BasePaginatedList<Blog>, BasePaginatedList<GetListBlogResponse>>();
            #endregion

            #region Report Mappings
            CreateMap<ReportTypeRequest, ReportType>();
            CreateMap<ReportType, ReportTypeResponse>();
            CreateMap<ReportRequest, Report>();
            CreateMap<Report, ReportResponse>()
                .ForMember(dest => dest.DateTime, opt => opt.MapFrom(src => src.LastUpdatedTime));
            CreateMap<User, UserReportResponse>();
            #endregion

            #region Advertise Mappings
            CreateMap<CreateAdvertiseRequest, Advertise>()
                .ForMember(dest => dest.ImageUrl, opt => opt.Ignore());
            CreateMap<Advertise, GetAdvertiseListResponse>();
            CreateMap<BasePaginatedList<Advertise>, BasePaginatedList<GetAdvertiseListResponse>>();
            CreateMap<Advertise, ShowAdsForUserResponse>();
            #endregion

            #region SystemConfig Mappings
            CreateMap<SystemConfigRequest, SystemConfig>();
            CreateMap<SystemConfig, SystemConfigResponse>();
            #endregion

            #region PreiodisTransaction Mappings
            CreateMap<PeriodicTransactionRequest, PeriodicTransaction>()
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true))
                .ForMember(dest => dest.TypeOfPeriod, opt => opt.MapFrom(src => src.TypeOfPeriod.ToString()));

            CreateMap<UpdatePeriodicRequest, PeriodicTransaction>()
                .ForMember(dest => dest.TypeOfPeriod, opt => opt.MapFrom(src => src.TypeOfPeriod.ToString()));

            CreateMap<PeriodicTransaction, PeriodicTransactionResponse>()
                .ForMember(dest => dest.Category,
                    opt => opt.MapFrom(src => src.CategoryId != null
                        ? new CategoryInfo { Id = src.CategoryId }
                        : new CategoryInfo { Id = Guid.Empty }));
            #endregion

            #region Debt Mappings
            CreateMap<Debt, DebtItem>();
            CreateMap<BasePaginatedList<Debt>, BasePaginatedList<DebtItem>>();
			#endregion

			#region Membership Statistic Mappings
			CreateMap<User, Buyer>().ReverseMap();
			CreateMap<Plan, Subscription>().ReverseMap();
			CreateMap<Membership, MembershipStatisticResponse>()
                .ForMember(dest => dest.buyer, opt => opt.MapFrom(src => src.User))
                .ForMember(dest => dest.plan, opt => opt.MapFrom(src => src.Subscription));
            #endregion

            #region Subscription Mappings
            CreateMap<Subscription, SubscriptionResponse>();
            #endregion

            #region Wallet Mappings
            CreateMap<UpdateWalletRequest, Wallet>();
            CreateMap<WalletTypeRequest, WalletType>();
            CreateMap<WalletType, WalletTypeResponse>();
            CreateMap<Wallet, WalletResponse>();
            CreateMap<Bank, BankWalletResponse>();
            CreateMap<CreateWalletRquest, Wallet>();
            #endregion

            #region Bank Mappings
            CreateMap<Bank, BankResponse>()
                .ForMember(dest => dest.IsLinked, opt => opt.MapFrom(src => src.Wallet != null));
            #endregion

            #region ExportExcel
            CreateMap<Bank, BankExcel>();
            CreateMap<Wallet, WalletExcel>()
                .ForMember(dest => dest.Bank, opt => opt.MapFrom(src => src.Bank))
                .ForMember(dest => dest.WalletTypeName, opt => opt.MapFrom(src => src.WalletType.Name));
            CreateMap<CategoryLookupResponse, CategoryInfoExcel>();
            CreateMap<Transaction, TransactionHistoryExcel>()
                .ForMember(dest => dest.CategoryInfo, opt => opt.Ignore());

            CreateMap<Transaction, TransactionHistoryExcel>()
                .ForMember(dest => dest.CategoryInfo,
                    opt => opt.MapFrom(src => src.CategoryId != null
                        ? new CategoryInfo { Id = src.CategoryId }
                        : new CategoryInfo { Id = Guid.Empty }));
            #endregion
        }
    }
}
