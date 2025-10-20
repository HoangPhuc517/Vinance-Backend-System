using AutoMapper;
using ExpenseAssistant.Application.DTOs.Requests.Category;
using ExpenseAssistant.Application.DTOs.Requests.Expense;
using ExpenseAssistant.Application.DTOs.Responses.Category;
using ExpenseAssistant.Application.DTOs.Responses.Expense;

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

            CreateMap<Transaction, ExpenseResponse>()
                .ForMember(dest => dest.Category,
                    opt => opt.MapFrom(src => src.CategoryId != Guid.Empty
                        ? new CategoryInfo { Id = src.CategoryId }
                        : new CategoryInfo { Id = Guid.NewGuid() }));

            CreateMap<Transaction, ExpenseDetailResponse>()
                .ForMember(dest => dest.Category,
                    opt => opt.MapFrom(src => src.CategoryId != Guid.Empty
                        ? new CategoryInfo { Id = src.CategoryId }
                        : new CategoryInfo { Id = Guid.NewGuid() })); ;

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
