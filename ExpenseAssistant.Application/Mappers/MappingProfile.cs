using AutoMapper;

namespace ExpenseAssistant.Application.Mappers
{
	public class MappingProfile : Profile
	{
		public MappingProfile()
		{
            #region User Mappings
            CreateMap<User, RegisterRequest>().ReverseMap();
            #endregion

            #region Transaction Mappings
            CreateMap<CreateExpenseRequest, Transaction>()
                .ForMember(dest => dest.Invoice, opt => opt.Ignore());
            CreateMap<Transaction, ExpenseResponse>().ReverseMap();
            CreateMap<Transaction, ExpenseDetailResponse>();
            CreateMap<UpdateExpenseRequest, Transaction>();
            CreateMap<BasePaginatedList<Transaction>, BasePaginatedList<ExpenseResponse>>();
            #endregion

            #region Budget Mappings
            CreateMap<CreateBudgetRequest, Budget>();
            CreateMap<UpdateBudgetRequest, Budget>();
            CreateMap<Budget, BudgetListItemDto>()
                .ForMember(dest => dest.CategoryName, opt => opt.Ignore())
                .ForMember(dest => dest.CategoryIcon, opt => opt.Ignore());
            CreateMap<BasePaginatedList<Budget>, BasePaginatedList<BudgetListItemDto>>();
            #endregion
            #region Category Mappings
            CreateMap<CreateDefaultCategoryRequest, DefaultCategory>()
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type.ToString()));
            CreateMap<DefaultCategory, DefaultCategoryResponse>();
            CreateMap<BasePaginatedList<DefaultCategory>, BasePaginatedList<DefaultCategoryResponse>>();
            CreateMap<CreatePersonalCategoryRequest, PersonalCategory>()
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type.ToString()));
            #endregion
        }
    }
}
