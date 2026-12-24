using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Planner.Web;

public class PlannerDesignFactory : IDesignTimeDbContextFactory<PlannerDb>
{
    public PlannerDb CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<PlannerDb>().UseSqlite("Data Source=planner-design.db").Options);
}
