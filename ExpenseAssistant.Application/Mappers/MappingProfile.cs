using AutoMapper;

namespace ExpenseAssistant.Application.Mappers
{
	public class MappingProfile : Profile
	{
		public MappingProfile()
		{
			CreateMap<User, RegisterRequest>().ReverseMap();
		}
	}
}
