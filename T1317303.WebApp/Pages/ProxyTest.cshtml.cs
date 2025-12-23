using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using T1317303.Module.BusinessObjects;
using static DevExpress.Utils.Helpers.Internal.HandleGuard;

namespace T1317303.WebApp.Pages
{
    public class ProxyTestModel(IDbContextFactory<T1317303EFCoreDbContext> dbContextFactory) : PageModel
    {
        private readonly IDbContextFactory<T1317303EFCoreDbContext> dbContextFactory = dbContextFactory;
        public int RowCount { get; set; }

        public void OnGet()
        {
            using var dbContext = dbContextFactory.CreateDbContext();


            var newVisitor = new Visitor
            {
                Name = "John Smith"
            };

            var newEvent = new VisitorEvent
            {
                Visitor = newVisitor,
                EventDate = DateTime.Now,
                Synopsis = "Second Visit",
            };
            newVisitor.Events.Add(newEvent);

            
            
            var proxyVisitor = dbContext.Visitors.CreateProxy();
            dbContext.Entry(proxyVisitor).CurrentValues.SetValues(newVisitor);
            foreach (var @event in newVisitor.Events)
            {
                var eventProxy = dbContext.CreateProxy<VisitorEvent>();
                dbContext.Entry(eventProxy).CurrentValues.SetValues(@event);
                proxyVisitor.Events.Add(eventProxy);
            }

            dbContext.Visitors.Add(proxyVisitor);
            RowCount = dbContext.SaveChanges();
        }
    }
}
