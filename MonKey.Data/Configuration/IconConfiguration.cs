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
                // Add expense icons
                new Icon { Id = new Guid("146e6d87-d9df-4945-93ff-a72164b94182"), Name = "Books", Url = "https://localhost:7000/images/icons/Expenses/Books.png" },
                new Icon { Id = new Guid("10cc074e-a37b-4930-be77-41a0b0e652a8"), Name = "Car Insurance", Url = "https://localhost:7000/images/icons/Expenses/Car-Insurance.png" },
                new Icon { Id = new Guid("ab528f01-56af-48e9-8987-39649e7a80b1"), Name = "Car Maintenance", Url = "https://localhost:7000/images/icons/Expenses/Car-Maintenance.png" },
                new Icon { Id = new Guid("c9ba6305-9c32-4999-8bac-db88f073097f"), Name = "Charity", Url = "https://localhost:7000/images/icons/Expenses/Charity.png" },
                new Icon { Id = new Guid("37a28120-8933-45a1-9853-36dcb581c9df"), Name = "Childcare", Url = "https://localhost:7000/images/icons/Expenses/Childcare.png" },
                new Icon { Id = new Guid("37340e43-bee5-4d93-b628-5c63968b9e1a"), Name = "Cinema And Events", Url = "https://localhost:7000/images/icons/Expenses/Cinema-And-Events.png" },
                new Icon { Id = new Guid("364256fe-b56f-4f2f-8475-0ba6a64bd196"), Name = "Cleaning Supplies", Url = "https://localhost:7000/images/icons/Expenses/Cleaning-Supplies.png" },
                new Icon { Id = new Guid("a79d0842-79b7-4571-883e-57fcd192bf5f"), Name = "Clothing", Url = "https://localhost:7000/images/icons/Expenses/Clothing.png" },
                new Icon { Id = new Guid("fa41d77d-8737-44a8-bba7-949872ffb214"), Name = "Coffee", Url = "https://localhost:7000/images/icons/Expenses/Coffee.png" },
                new Icon { Id = new Guid("698f790a-ebd0-4129-b3d0-9a1a521ce46b"), Name = "Dentist", Url = "https://localhost:7000/images/icons/Expenses/Dentist.png" },
                new Icon { Id = new Guid("0facb680-f4d9-47ef-b2f2-9199d25612b0"), Name = "Dining Out", Url = "https://localhost:7000/images/icons/Expenses/Dining-Out.png" },
                new Icon { Id = new Guid("a465a511-f7ac-45d8-b060-e9383e19e34c"), Name = "Doctor", Url = "https://localhost:7000/images/icons/Expenses/Doctor.png" },
                new Icon { Id = new Guid("79ab89fd-63cc-4eab-a91c-3a242a6b4d28"), Name = "Education", Url = "https://localhost:7000/images/icons/Expenses/Education.png" },
                new Icon { Id = new Guid("572a6ec1-7acc-4eb4-ad75-140edfb5d0de"), Name = "Electricity", Url = "https://localhost:7000/images/icons/Expenses/Electricity.png" },
                new Icon { Id = new Guid("d570ed6e-1027-4a1c-8a42-a31c5031e009"), Name = "Electronics", Url = "https://localhost:7000/images/icons/Expenses/Electronics.png" },
                new Icon { Id = new Guid("9a2a3e64-d2ba-400a-a40d-ea9c0c83054c"), Name = "Fast Food", Url = "https://localhost:7000/images/icons/Expenses/Fast-Food.png" },
                new Icon { Id = new Guid("5a105890-0a8c-4493-9c17-7027860776ef"), Name = "Flights", Url = "https://localhost:7000/images/icons/Expenses/Flights.png" },
                new Icon { Id = new Guid("9794d305-1daf-4e40-a2b9-d60ca1ead913"), Name = "Food Delivery", Url = "https://localhost:7000/images/icons/Expenses/Food-Delivery.png" },
                new Icon { Id = new Guid("13eb37f7-e068-470d-99ff-54d80eee15cd"), Name = "Furniture", Url = "https://localhost:7000/images/icons/Expenses/Furniture.png" },
                new Icon { Id = new Guid("f2438baf-0e77-48cd-8964-8349071e4838"), Name = "Games", Url = "https://localhost:7000/images/icons/Expenses/Games.png" },
                new Icon { Id = new Guid("497ed036-c301-4a83-b05a-8bd17c179185"), Name = "Gifts", Url = "https://localhost:7000/images/icons/Expenses/Gifts.png" },
                new Icon { Id = new Guid("54a874f3-bd7a-4b28-9aaa-e910cfcc60f1"), Name = "Groceries", Url = "https://localhost:7000/images/icons/Expenses/Groceries.png" },
                new Icon { Id = new Guid("483f69e7-43e8-4df5-abf7-15df079ba605"), Name = "Gym", Url = "https://localhost:7000/images/icons/Expenses/Gym.png" },
                new Icon { Id = new Guid("8d0a3bc9-f683-4169-92aa-9d18cb1175a4"), Name = "Hair And Beauty", Url = "https://localhost:7000/images/icons/Expenses/Hair-And-Beauty.png" },
                new Icon { Id = new Guid("da5b44bd-6e3c-4dd7-aced-88ed7a5bb0ce"), Name = "Health Insurance", Url = "https://localhost:7000/images/icons/Expenses/Health-Insurance.png" },
                new Icon { Id = new Guid("af884be0-8187-43b2-8396-286e1ba89d72"), Name = "Heating", Url = "https://localhost:7000/images/icons/Expenses/Heating.png" },
                new Icon { Id = new Guid("293102e2-3fe2-4a4a-8489-47eda4e5293c"), Name = "Hobbies", Url = "https://localhost:7000/images/icons/Expenses/Hobbies.png" },
                new Icon { Id = new Guid("d25e53ac-76d8-4228-8e7e-0b36d5c2f408"), Name = "Holidays", Url = "https://localhost:7000/images/icons/Expenses/Holidays.png" },
                new Icon { Id = new Guid("2a5de749-4583-4cba-ab39-4ae8af506dd3"), Name = "Home Insurance", Url = "https://localhost:7000/images/icons/Expenses/Home-Insurance.png" },
                new Icon { Id = new Guid("9e7a432f-9475-4918-81a6-7df814778420"), Name = "Home Repairs", Url = "https://localhost:7000/images/icons/Expenses/Home-Repairs.png" },
                new Icon { Id = new Guid("ebf04c7f-9fd0-43cf-aea5-a67469cb6003"), Name = "Hotels", Url = "https://localhost:7000/images/icons/Expenses/Hotels.png" },
                new Icon { Id = new Guid("470b12ed-1b27-42c0-abf3-1a33f6fdb324"), Name = "Internet", Url = "https://localhost:7000/images/icons/Expenses/Internet.png" },
                new Icon { Id = new Guid("0b199725-55da-442f-b647-916ebc2c073d"), Name = "Kids And Toys", Url = "https://localhost:7000/images/icons/Expenses/Kids-And-Toys.png" },
                new Icon { Id = new Guid("44c6c4c0-a9f9-4ef6-8e91-9c350cb8f8d6"), Name = "Laundry", Url = "https://localhost:7000/images/icons/Expenses/Laundry.png" },
                new Icon { Id = new Guid("229e2f2d-7b7f-4238-8b09-a1f97f3c654d"), Name = "Mobile Phone", Url = "https://localhost:7000/images/icons/Expenses/Mobile-Phone.png" },
                new Icon { Id = new Guid("976097c5-1afd-4794-a81d-766ae7917b48"), Name = "Mortgage", Url = "https://localhost:7000/images/icons/Expenses/Mortgage.png" },
                new Icon { Id = new Guid("484813d6-924c-477e-a8ee-09961140ff96"), Name = "Online Courses", Url = "https://localhost:7000/images/icons/Expenses/Online-Courses.png" },
                new Icon { Id = new Guid("ae29638e-fbba-4a0a-80d9-db3583843064"), Name = "Parking", Url = "https://localhost:7000/images/icons/Expenses/Parking.png" },
                new Icon { Id = new Guid("22cecda8-18a0-42d4-b8b2-5453da791737"), Name = "Personal Care", Url = "https://localhost:7000/images/icons/Expenses/Personal-Care.png" },
                new Icon { Id = new Guid("c0e7a8f8-288b-434d-aae6-04293876b5eb"), Name = "Pets", Url = "https://localhost:7000/images/icons/Expenses/Pets.png" },
                new Icon { Id = new Guid("1822e163-6f52-43d1-b68b-74186e5c99f7"), Name = "Pharmacy", Url = "https://localhost:7000/images/icons/Expenses/Pharmacy.png" },
                new Icon { Id = new Guid("45321aed-ec66-4cec-9a20-5b237ec61e4a"), Name = "Public Transport", Url = "https://localhost:7000/images/icons/Expenses/Public-Transport.png" },
                new Icon { Id = new Guid("8b22f515-2f12-42f3-8dfe-afcb7397fc35"), Name = "Rent And Home", Url = "https://localhost:7000/images/icons/Expenses/Rent-And-Home.png" },
                new Icon { Id = new Guid("5ee2a659-8325-4467-8b42-86829a242454"), Name = "Shoes", Url = "https://localhost:7000/images/icons/Expenses/Shoes.png" },
                new Icon { Id = new Guid("bb0c0b1c-fa60-4514-ab8a-b31fc4d9894d"), Name = "Software", Url = "https://localhost:7000/images/icons/Expenses/Software.png" },
                new Icon { Id = new Guid("c8938fce-9fef-484a-93a3-9acd8395981b"), Name = "Sports Equipment", Url = "https://localhost:7000/images/icons/Expenses/Sports-Equipment.png" },
                new Icon { Id = new Guid("59cb6f5b-9841-4583-b797-2adb83dd2de3"), Name = "Streaming", Url = "https://localhost:7000/images/icons/Expenses/Streaming.png" },
                new Icon { Id = new Guid("08440caf-265c-42d5-a27e-8c51c2acde1f"), Name = "Taxi", Url = "https://localhost:7000/images/icons/Expenses/Taxi.png" },
                new Icon { Id = new Guid("568b53fd-f334-4a8a-bf64-4c65855084ca"), Name = "Transport", Url = "https://localhost:7000/images/icons/Expenses/Transport.png" },
                new Icon { Id = new Guid("1c1c1f48-9ad0-4a84-b869-2a3937c884cc"), Name = "Water", Url = "https://localhost:7000/images/icons/Expenses/Water.png" },
                // Add income icons
                new Icon { Id = new Guid("c24974b6-5f2a-4940-98d2-ad02e475ec2a"), Name = "Bonus", Url = "https://localhost:7000/images/icons/Incomes/Bonus.png" },
                new Icon { Id = new Guid("95133a21-6eb7-40c5-92ac-22f471654fd4"), Name = "Business Profit", Url = "https://localhost:7000/images/icons/Incomes/Business_Profit.png" },
                new Icon { Id = new Guid("fcb181c6-3fe2-4686-af7d-881548f32b92"), Name = "Cashback", Url = "https://localhost:7000/images/icons/Incomes/Cashback.png" },
                new Icon { Id = new Guid("63bbb6a7-7f13-4fbe-b0c4-7830d4394bb5"), Name = "Child Benefit", Url = "https://localhost:7000/images/icons/Incomes/Child-Benefit.png" },
                new Icon { Id = new Guid("0ec3ab7e-22c8-4c97-8e0e-cbd5b6e95e88"), Name = "Commission", Url = "https://localhost:7000/images/icons/Incomes/Commission.png" },
                new Icon { Id = new Guid("5a9f5d56-5da2-44bb-9874-fce0392be2ba"), Name = "Crypto Gains", Url = "https://localhost:7000/images/icons/Incomes/Crypto-Gains.png" },
                new Icon { Id = new Guid("5a07aead-9782-4273-9ecd-474299bd1ae0"), Name = "Dividends", Url = "https://localhost:7000/images/icons/Incomes/Dividends.png" },
                new Icon { Id = new Guid("80eaf3a8-8140-4df4-84b2-ee41045c7836"), Name = "Freelance", Url = "https://localhost:7000/images/icons/Incomes/Freelance.png" },
                new Icon { Id = new Guid("2a886774-cf5f-4ae6-8e3e-813c9358518e"), Name = "Gifts Received", Url = "https://localhost:7000/images/icons/Incomes/Gifts-Received.png" },
                new Icon { Id = new Guid("a6f2a41f-3dfa-4444-a178-66a6b04000cf"), Name = "Grants", Url = "https://localhost:7000/images/icons/Incomes/Grants.png" },
                new Icon { Id = new Guid("e14e857f-a857-432e-b45a-68452ad1a993"), Name = "Interest", Url = "https://localhost:7000/images/icons/Incomes/Interest.png" },
                new Icon { Id = new Guid("55eedb26-4429-4029-a7ba-ed05ff61380b"), Name = "Investment Returns", Url = "https://localhost:7000/images/icons/Incomes/Investment-Returns.png" },
                new Icon { Id = new Guid("2a5de49b-d220-47e5-95f0-dc596a29b67b"), Name = "Lottery Winnings", Url = "https://localhost:7000/images/icons/Incomes/Lottery-Winnings.png" },
                new Icon { Id = new Guid("ce76d53b-dce6-4b80-b78a-4843c1801516"), Name = "Pension", Url = "https://localhost:7000/images/icons/Incomes/Pension.png" },
                new Icon { Id = new Guid("f3943148-62c7-4047-a8da-f8bf1fd5100d"), Name = "Rental Income", Url = "https://localhost:7000/images/icons/Incomes/Rental-Income.png" },
                new Icon { Id = new Guid("296e6879-ecfc-4a89-b0d6-9de87ddbf119"), Name = "Royalties", Url = "https://localhost:7000/images/icons/Incomes/Royalties.png" },
                new Icon { Id = new Guid("f29ac2cf-b3b2-4577-b986-599101db9d7c"), Name = "Salary", Url = "https://localhost:7000/images/icons/Incomes/Salary.png" },
                new Icon { Id = new Guid("1ac28aa8-70bf-4e41-9008-5f897a096b00"), Name = "Sales Of Items", Url = "https://localhost:7000/images/icons/Incomes/Sales-Of-Items.png" },
                new Icon { Id = new Guid("170241b7-7f0c-4138-9403-eff044617570"), Name = "Side Hustle", Url = "https://localhost:7000/images/icons/Incomes/Side-Hustle.png" },
                new Icon { Id = new Guid("2ff917b0-25d2-4a71-baaf-ebaa3f724650"), Name = "Tax Refund", Url = "https://localhost:7000/images/icons/Incomes/Tax-Refund.png" }
            };

            return icons;
        }
    }
}
