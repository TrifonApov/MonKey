namespace MonKey.Services.Models.Account
{
    using AutoMapper;
    using AutoMapping;
    using MonKey.Data.Models;

    public class AccountDto : IMapFrom<Account>, IMapTo<Account>, IHaveCustomMappings
    {
        public void CreateMappings(IProfileExpression configuration)
        {
            configuration
                .CreateMap<Account, AccountDto>()
                .ForMember(dto => dto.IsArchived, options => options.MapFrom(account => account.IsDeleted));
        }

        public bool IsArchived { get; set; }

        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public decimal Balance { get; set; }

        public string CurrencyName { get; set; } = null!;

        public string CurrencyCode { get; set; } = null!;

        public Guid OwnerId { get; set; }
    }
}
