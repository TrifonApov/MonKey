using static System.Net.WebRequestMethods;

namespace MonKey.Data.Configuration
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using Models;

    public class IconConfiguration : IEntityTypeConfiguration<Icon>
    {
        public void Configure(EntityTypeBuilder<Icon> entity)
        {
            entity.HasData(SeedData());
        }

        private IEnumerable<Icon> SeedData()
        {
            IEnumerable<Icon> icons = new List<Icon>
            {
                new Icon { Id = new Guid("22f1a612-90a4-48b3-9e2b-fb52f39ac11b"), Name = "Books", Url = "https://localhost:7000/images/icons/temp/books.png" },
                new Icon { Id = new Guid("a74df08c-86a4-4079-95ae-9ff14a65fb32"), Name = "Files", Url = "https://localhost:7000/images/icons/temp/files.txt" },
                new Icon { Id = new Guid("df167302-d411-44a5-bd48-0db61f4c07d8"), Name = "Food", Url = "https://localhost:7000/images/icons/temp/food.png" },
                new Icon { Id = new Guid("9f72dae8-197d-4529-bbfd-532071d146c0"), Name = "House", Url = "https://localhost:7000/images/icons/temp/house.png" },
                new Icon { Id = new Guid("f044b82d-77d2-4243-afd0-304c3053f7d1"), Name = "Pills", Url = "https://localhost:7000/images/icons/temp/pills.png" },
                new Icon { Id = new Guid("12438a1d-7b06-4ef1-ae30-763620105031"), Name = "Salary", Url = "https://localhost:7000/images/icons/temp/salary.png" },
                new Icon { Id = new Guid("dcd6cc38-f6e2-40d1-8aa0-d00cc9d27311"), Name = "Save Money", Url = "https://localhost:7000/images/icons/temp/save-money.png" },
                new Icon { Id = new Guid("06d6043a-9afb-44a7-acff-353a46a2c1a0"), Name = "Shopping", Url = "https://localhost:7000/images/icons/temp/shopping.svg" },
                new Icon { Id = new Guid("845bb694-d6c2-4efd-9891-c328b2037634"), Name = "Theater Masks", Url = "https://localhost:7000/images/icons/temp/theater-masks.png" },
                new Icon { Id = new Guid("99f2d9ce-7887-4cfc-bc8c-315b16b29376"), Name = "Transportation", Url = "https://localhost:7000/images/icons/temp/transportation.png" },
                new Icon { Id = new Guid("06bc51d0-70a3-461d-a822-ee644ee67632"), Name = "Utilities", Url = "https://localhost:7000/images/icons/temp/utilities.png" },
                new Icon { Id = new Guid("5bd788c6-db2c-4d19-9849-5d839495cf11"), Name = "Video Recorder", Url = "https://localhost:7000/images/icons/temp/video-recorder.png" }
            };

            return icons;
        }
    }
}