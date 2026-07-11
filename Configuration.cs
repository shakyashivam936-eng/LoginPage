namespace RahulLogin.Migrations
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<RahulLogin.Models.AppDbContext>
    {
        public Configuration()
        {
            // Enable automatic migrations so the database is updated to match the model
            AutomaticMigrationsEnabled = true;
            // Allow data loss during automatic migration if necessary (set to false to be safer)
            AutomaticMigrationDataLossAllowed = true;
        }

        protected override void Seed(RahulLogin.Models.AppDbContext context)
        {
            //  This method will be called after migrating to the latest version.

            //  You can use the DbSet<T>.AddOrUpdate() helper extension method
            //  to avoid creating duplicate seed data.
        }
    }
}
