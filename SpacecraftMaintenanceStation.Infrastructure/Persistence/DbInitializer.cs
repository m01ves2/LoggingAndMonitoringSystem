using Microsoft.EntityFrameworkCore;
using SpacecraftMaintenanceStation.Domain.Entities;

namespace SpacecraftMaintenanceStation.Infrastructure.Persistence
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(StationDbContext context)
        {
            var count = await context.Bays.CountAsync();
            if (count < 3) {
                var missingCount = 3 - count;

                var bays = Enumerable.Range(1, missingCount).Select(i => new Bay($"Bay-{Guid.NewGuid().ToString("N")[..6]}"));

                context.Bays.AddRange(bays);
                await context.SaveChangesAsync();
            }

            //if (!await context.MaintenanceRequests.AnyAsync()) {

            //    await ResetDemoRequestsAsync(context);
            //}
        }

        public static async Task ResetDemoRequestsAsync(StationDbContext context)
        {
            var bays = await context.Bays
                               .OrderBy(c => c.Id)
                               .ToListAsync();


            var oldMaintenanceRequests = await context.MaintenanceRequests.ToListAsync();
            context.MaintenanceRequests.RemoveRange(oldMaintenanceRequests);

            var timeNow = DateTimeOffset.UtcNow;

            var mr1 = new MaintenanceRequest(bays[0], "RN-123", "Davy", "123-45-67", timeNow.AddDays(-3), timeNow.AddDays(-3).AddHours(2), "some noice in muffler");
            mr1.ChangeStatus(MaintenanceStatus.Cancelled);

            var mr2 = new MaintenanceRequest(bays[0], "RN-235", "Bob Marley", "347-45-11", timeNow.AddDays(-1), timeNow.AddDays(-1).AddHours(6), "check engine error");
            mr2.ChangeStatus(MaintenanceStatus.InProgress);
            mr2.ChangeStatus(MaintenanceStatus.Finished);

            var mr3 = new MaintenanceRequest(bays[0], "RN-350", "Fred", "148-00-02", timeNow.AddHours(-1), timeNow.AddHours(10), "brakes maintenance need");
            mr3.ChangeStatus(MaintenanceStatus.InProgress);

            var mr4 = new MaintenanceRequest(bays[0], "RN-003", "Sindy", "3-45-71", timeNow.AddDays(1), timeNow.AddDays(1).AddHours(2), "forsage system unavailable");


            var maintenanceRequests = new[] { mr1, mr2, mr3, mr4 };

            await context.MaintenanceRequests.AddRangeAsync(maintenanceRequests);
            await context.SaveChangesAsync();
        }
    }
}
