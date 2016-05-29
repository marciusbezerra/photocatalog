namespace PhotoCatalog
{
    using System.Data.Entity;

    public class PhotoCtx : DbContext
    {
        public PhotoCtx()
            : base("name=PhotoCtx")
        {
        }

        public virtual DbSet<Images> Images { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Images>()
                .Property(e => e.DIRECTORY)
                .IsUnicode(false);
        }
    }
}
