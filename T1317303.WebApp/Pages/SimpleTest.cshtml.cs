using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using T1317303.Module.BusinessObjects;

namespace T1317303.WebApp.Pages
{
    public class SimpleTestModel(IDbContextFactory<T1317303EFCoreDbContext> dbContextFactory) : PageModel
    {
        private readonly IDbContextFactory<T1317303EFCoreDbContext> dbContextFactory = dbContextFactory;
        public int RowCount { get; set; }

        public void OnGet()
        {
            using var dbContext = dbContextFactory.CreateDbContext();

            var newVisitor = new Visitor
            {
                Name = "John Doe"
            };

            var newEvent = new VisitorEvent
            {
                Visitor = newVisitor,
                EventDate = DateTime.Now,
                Synopsis = "First Visit",
            };
            newVisitor.Events.Add(newEvent);

            dbContext.Visitors.Add(newVisitor);
            RowCount = dbContext.SaveChanges();
        }
    }
}
