using Application.CompanyContext;

namespace Application.Bins
{
    public class CurrentCompanyContext : ICurrentCompanyContext
    {
        private readonly IHttpContextAccessor _accessor;
        public CurrentCompanyContext(IHttpContextAccessor accessor)
        {
            _accessor = accessor;
        }
        public Ulid CompanyId =>
            Ulid.Parse(
            _accessor.HttpContext!
                .User.FindFirst("company_id")!.Value);
    }
}