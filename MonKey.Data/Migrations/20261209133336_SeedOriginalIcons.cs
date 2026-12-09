using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MonKey.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedOriginalIcons : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("06bc51d0-70a3-461d-a822-ee644ee67632"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("06d6043a-9afb-44a7-acff-353a46a2c1a0"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("12438a1d-7b06-4ef1-ae30-763620105031"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("22f1a612-90a4-48b3-9e2b-fb52f39ac11b"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("5bd788c6-db2c-4d19-9849-5d839495cf11"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("845bb694-d6c2-4efd-9891-c328b2037634"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("99f2d9ce-7887-4cfc-bc8c-315b16b29376"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("9f72dae8-197d-4529-bbfd-532071d146c0"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("a74df08c-86a4-4079-95ae-9ff14a65fb32"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("dcd6cc38-f6e2-40d1-8aa0-d00cc9d27311"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("df167302-d411-44a5-bd48-0db61f4c07d8"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("f044b82d-77d2-4243-afd0-304c3053f7d1"));

            migrationBuilder.InsertData(
                table: "Icons",
                columns: new[] { "Id", "Name", "Url" },
                values: new object[,]
                {
                    { new Guid("08440caf-265c-42d5-a27e-8c51c2acde1f"), "Taxi", "https://localhost:7000/images/icons/Expenses/Taxi.png" },
                    { new Guid("0b199725-55da-442f-b647-916ebc2c073d"), "Kids And Toys", "https://localhost:7000/images/icons/Expenses/Kids-And-Toys.png" },
                    { new Guid("0ec3ab7e-22c8-4c97-8e0e-cbd5b6e95e88"), "Commission", "https://localhost:7000/images/icons/Incomes/Commission.png" },
                    { new Guid("0facb680-f4d9-47ef-b2f2-9199d25612b0"), "Dining Out", "https://localhost:7000/images/icons/Expenses/Dining-Out.png" },
                    { new Guid("10cc074e-a37b-4930-be77-41a0b0e652a8"), "Car Insurance", "https://localhost:7000/images/icons/Expenses/Car-Insurance.png" },
                    { new Guid("13eb37f7-e068-470d-99ff-54d80eee15cd"), "Furniture", "https://localhost:7000/images/icons/Expenses/Furniture.png" },
                    { new Guid("146e6d87-d9df-4945-93ff-a72164b94182"), "Books", "https://localhost:7000/images/icons/Expenses/Books.png" },
                    { new Guid("170241b7-7f0c-4138-9403-eff044617570"), "Side Hustle", "https://localhost:7000/images/icons/Incomes/Side-Hustle.png" },
                    { new Guid("1822e163-6f52-43d1-b68b-74186e5c99f7"), "Pharmacy", "https://localhost:7000/images/icons/Expenses/Pharmacy.png" },
                    { new Guid("1ac28aa8-70bf-4e41-9008-5f897a096b00"), "Sales Of Items", "https://localhost:7000/images/icons/Incomes/Sales-Of-Items.png" },
                    { new Guid("1c1c1f48-9ad0-4a84-b869-2a3937c884cc"), "Water", "https://localhost:7000/images/icons/Expenses/Water.png" },
                    { new Guid("229e2f2d-7b7f-4238-8b09-a1f97f3c654d"), "Mobile Phone", "https://localhost:7000/images/icons/Expenses/Mobile-Phone.png" },
                    { new Guid("22cecda8-18a0-42d4-b8b2-5453da791737"), "Personal Care", "https://localhost:7000/images/icons/Expenses/Personal-Care.png" },
                    { new Guid("293102e2-3fe2-4a4a-8489-47eda4e5293c"), "Hobbies", "https://localhost:7000/images/icons/Expenses/Hobbies.png" },
                    { new Guid("296e6879-ecfc-4a89-b0d6-9de87ddbf119"), "Royalties", "https://localhost:7000/images/icons/Incomes/Royalties.png" },
                    { new Guid("2a5de49b-d220-47e5-95f0-dc596a29b67b"), "Lottery Winnings", "https://localhost:7000/images/icons/Incomes/Lottery-Winnings.png" },
                    { new Guid("2a5de749-4583-4cba-ab39-4ae8af506dd3"), "Home Insurance", "https://localhost:7000/images/icons/Expenses/Home-Insurance.png" },
                    { new Guid("2a886774-cf5f-4ae6-8e3e-813c9358518e"), "Gifts Received", "https://localhost:7000/images/icons/Incomes/Gifts-Received.png" },
                    { new Guid("2ff917b0-25d2-4a71-baaf-ebaa3f724650"), "Tax Refund", "https://localhost:7000/images/icons/Incomes/Tax-Refund.png" },
                    { new Guid("364256fe-b56f-4f2f-8475-0ba6a64bd196"), "Cleaning Supplies", "https://localhost:7000/images/icons/Expenses/Cleaning-Supplies.png" },
                    { new Guid("37340e43-bee5-4d93-b628-5c63968b9e1a"), "Cinema And Events", "https://localhost:7000/images/icons/Expenses/Cinema-And-Events.png" },
                    { new Guid("37a28120-8933-45a1-9853-36dcb581c9df"), "Childcare", "https://localhost:7000/images/icons/Expenses/Childcare.png" },
                    { new Guid("44c6c4c0-a9f9-4ef6-8e91-9c350cb8f8d6"), "Laundry", "https://localhost:7000/images/icons/Expenses/Laundry.png" },
                    { new Guid("45321aed-ec66-4cec-9a20-5b237ec61e4a"), "Public Transport", "https://localhost:7000/images/icons/Expenses/Public-Transport.png" },
                    { new Guid("470b12ed-1b27-42c0-abf3-1a33f6fdb324"), "Internet", "https://localhost:7000/images/icons/Expenses/Internet.png" },
                    { new Guid("483f69e7-43e8-4df5-abf7-15df079ba605"), "Gym", "https://localhost:7000/images/icons/Expenses/Gym.png" },
                    { new Guid("484813d6-924c-477e-a8ee-09961140ff96"), "Online Courses", "https://localhost:7000/images/icons/Expenses/Online-Courses.png" },
                    { new Guid("497ed036-c301-4a83-b05a-8bd17c179185"), "Gifts", "https://localhost:7000/images/icons/Expenses/Gifts.png" },
                    { new Guid("54a874f3-bd7a-4b28-9aaa-e910cfcc60f1"), "Groceries", "https://localhost:7000/images/icons/Expenses/Groceries.png" },
                    { new Guid("55eedb26-4429-4029-a7ba-ed05ff61380b"), "Investment Returns", "https://localhost:7000/images/icons/Incomes/Investment-Returns.png" },
                    { new Guid("568b53fd-f334-4a8a-bf64-4c65855084ca"), "Transport", "https://localhost:7000/images/icons/Expenses/Transport.png" },
                    { new Guid("572a6ec1-7acc-4eb4-ad75-140edfb5d0de"), "Electricity", "https://localhost:7000/images/icons/Expenses/Electricity.png" },
                    { new Guid("59cb6f5b-9841-4583-b797-2adb83dd2de3"), "Streaming", "https://localhost:7000/images/icons/Expenses/Streaming.png" },
                    { new Guid("5a07aead-9782-4273-9ecd-474299bd1ae0"), "Dividends", "https://localhost:7000/images/icons/Incomes/Dividends.png" },
                    { new Guid("5a105890-0a8c-4493-9c17-7027860776ef"), "Flights", "https://localhost:7000/images/icons/Expenses/Flights.png" },
                    { new Guid("5a9f5d56-5da2-44bb-9874-fce0392be2ba"), "Crypto Gains", "https://localhost:7000/images/icons/Incomes/Crypto-Gains.png" },
                    { new Guid("5ee2a659-8325-4467-8b42-86829a242454"), "Shoes", "https://localhost:7000/images/icons/Expenses/Shoes.png" },
                    { new Guid("63bbb6a7-7f13-4fbe-b0c4-7830d4394bb5"), "Child Benefit", "https://localhost:7000/images/icons/Incomes/Child-Benefit.png" },
                    { new Guid("698f790a-ebd0-4129-b3d0-9a1a521ce46b"), "Dentist", "https://localhost:7000/images/icons/Expenses/Dentist.png" },
                    { new Guid("79ab89fd-63cc-4eab-a91c-3a242a6b4d28"), "Education", "https://localhost:7000/images/icons/Expenses/Education.png" },
                    { new Guid("80eaf3a8-8140-4df4-84b2-ee41045c7836"), "Freelance", "https://localhost:7000/images/icons/Incomes/Freelance.png" },
                    { new Guid("8b22f515-2f12-42f3-8dfe-afcb7397fc35"), "Rent And Home", "https://localhost:7000/images/icons/Expenses/Rent-And-Home.png" },
                    { new Guid("8d0a3bc9-f683-4169-92aa-9d18cb1175a4"), "Hair And Beauty", "https://localhost:7000/images/icons/Expenses/Hair-And-Beauty.png" },
                    { new Guid("95133a21-6eb7-40c5-92ac-22f471654fd4"), "Business Profit", "https://localhost:7000/images/icons/Incomes/Business_Profit.png" },
                    { new Guid("976097c5-1afd-4794-a81d-766ae7917b48"), "Mortgage", "https://localhost:7000/images/icons/Expenses/Mortgage.png" },
                    { new Guid("9794d305-1daf-4e40-a2b9-d60ca1ead913"), "Food Delivery", "https://localhost:7000/images/icons/Expenses/Food-Delivery.png" },
                    { new Guid("9a2a3e64-d2ba-400a-a40d-ea9c0c83054c"), "Fast Food", "https://localhost:7000/images/icons/Expenses/Fast-Food.png" },
                    { new Guid("9e7a432f-9475-4918-81a6-7df814778420"), "Home Repairs", "https://localhost:7000/images/icons/Expenses/Home-Repairs.png" },
                    { new Guid("a465a511-f7ac-45d8-b060-e9383e19e34c"), "Doctor", "https://localhost:7000/images/icons/Expenses/Doctor.png" },
                    { new Guid("a6f2a41f-3dfa-4444-a178-66a6b04000cf"), "Grants", "https://localhost:7000/images/icons/Incomes/Grants.png" },
                    { new Guid("a79d0842-79b7-4571-883e-57fcd192bf5f"), "Clothing", "https://localhost:7000/images/icons/Expenses/Clothing.png" },
                    { new Guid("ab528f01-56af-48e9-8987-39649e7a80b1"), "Car Maintenance", "https://localhost:7000/images/icons/Expenses/Car-Maintenance.png" },
                    { new Guid("ae29638e-fbba-4a0a-80d9-db3583843064"), "Parking", "https://localhost:7000/images/icons/Expenses/Parking.png" },
                    { new Guid("af884be0-8187-43b2-8396-286e1ba89d72"), "Heating", "https://localhost:7000/images/icons/Expenses/Heating.png" },
                    { new Guid("bb0c0b1c-fa60-4514-ab8a-b31fc4d9894d"), "Software", "https://localhost:7000/images/icons/Expenses/Software.png" },
                    { new Guid("c0e7a8f8-288b-434d-aae6-04293876b5eb"), "Pets", "https://localhost:7000/images/icons/Expenses/Pets.png" },
                    { new Guid("c24974b6-5f2a-4940-98d2-ad02e475ec2a"), "Bonus", "https://localhost:7000/images/icons/Incomes/Bonus.png" },
                    { new Guid("c8938fce-9fef-484a-93a3-9acd8395981b"), "Sports Equipment", "https://localhost:7000/images/icons/Expenses/Sports-Equipment.png" },
                    { new Guid("c9ba6305-9c32-4999-8bac-db88f073097f"), "Charity", "https://localhost:7000/images/icons/Expenses/Charity.png" },
                    { new Guid("ce76d53b-dce6-4b80-b78a-4843c1801516"), "Pension", "https://localhost:7000/images/icons/Incomes/Pension.png" },
                    { new Guid("d25e53ac-76d8-4228-8e7e-0b36d5c2f408"), "Holidays", "https://localhost:7000/images/icons/Expenses/Holidays.png" },
                    { new Guid("d570ed6e-1027-4a1c-8a42-a31c5031e009"), "Electronics", "https://localhost:7000/images/icons/Expenses/Electronics.png" },
                    { new Guid("da5b44bd-6e3c-4dd7-aced-88ed7a5bb0ce"), "Health Insurance", "https://localhost:7000/images/icons/Expenses/Health-Insurance.png" },
                    { new Guid("e14e857f-a857-432e-b45a-68452ad1a993"), "Interest", "https://localhost:7000/images/icons/Incomes/Interest.png" },
                    { new Guid("ebf04c7f-9fd0-43cf-aea5-a67469cb6003"), "Hotels", "https://localhost:7000/images/icons/Expenses/Hotels.png" },
                    { new Guid("f2438baf-0e77-48cd-8964-8349071e4838"), "Games", "https://localhost:7000/images/icons/Expenses/Games.png" },
                    { new Guid("f29ac2cf-b3b2-4577-b986-599101db9d7c"), "Salary", "https://localhost:7000/images/icons/Incomes/Salary.png" },
                    { new Guid("f3943148-62c7-4047-a8da-f8bf1fd5100d"), "Rental Income", "https://localhost:7000/images/icons/Incomes/Rental-Income.png" },
                    { new Guid("fa41d77d-8737-44a8-bba7-949872ffb214"), "Coffee", "https://localhost:7000/images/icons/Expenses/Coffee.png" },
                    { new Guid("fcb181c6-3fe2-4686-af7d-881548f32b92"), "Cashback", "https://localhost:7000/images/icons/Incomes/Cashback.png" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("08440caf-265c-42d5-a27e-8c51c2acde1f"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("0b199725-55da-442f-b647-916ebc2c073d"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("0ec3ab7e-22c8-4c97-8e0e-cbd5b6e95e88"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("0facb680-f4d9-47ef-b2f2-9199d25612b0"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("10cc074e-a37b-4930-be77-41a0b0e652a8"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("13eb37f7-e068-470d-99ff-54d80eee15cd"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("146e6d87-d9df-4945-93ff-a72164b94182"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("170241b7-7f0c-4138-9403-eff044617570"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("1822e163-6f52-43d1-b68b-74186e5c99f7"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("1ac28aa8-70bf-4e41-9008-5f897a096b00"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("1c1c1f48-9ad0-4a84-b869-2a3937c884cc"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("229e2f2d-7b7f-4238-8b09-a1f97f3c654d"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("22cecda8-18a0-42d4-b8b2-5453da791737"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("293102e2-3fe2-4a4a-8489-47eda4e5293c"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("296e6879-ecfc-4a89-b0d6-9de87ddbf119"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("2a5de49b-d220-47e5-95f0-dc596a29b67b"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("2a5de749-4583-4cba-ab39-4ae8af506dd3"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("2a886774-cf5f-4ae6-8e3e-813c9358518e"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("2ff917b0-25d2-4a71-baaf-ebaa3f724650"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("364256fe-b56f-4f2f-8475-0ba6a64bd196"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("37340e43-bee5-4d93-b628-5c63968b9e1a"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("37a28120-8933-45a1-9853-36dcb581c9df"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("44c6c4c0-a9f9-4ef6-8e91-9c350cb8f8d6"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("45321aed-ec66-4cec-9a20-5b237ec61e4a"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("470b12ed-1b27-42c0-abf3-1a33f6fdb324"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("483f69e7-43e8-4df5-abf7-15df079ba605"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("484813d6-924c-477e-a8ee-09961140ff96"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("497ed036-c301-4a83-b05a-8bd17c179185"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("54a874f3-bd7a-4b28-9aaa-e910cfcc60f1"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("55eedb26-4429-4029-a7ba-ed05ff61380b"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("568b53fd-f334-4a8a-bf64-4c65855084ca"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("572a6ec1-7acc-4eb4-ad75-140edfb5d0de"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("59cb6f5b-9841-4583-b797-2adb83dd2de3"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("5a07aead-9782-4273-9ecd-474299bd1ae0"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("5a105890-0a8c-4493-9c17-7027860776ef"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("5a9f5d56-5da2-44bb-9874-fce0392be2ba"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("5ee2a659-8325-4467-8b42-86829a242454"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("63bbb6a7-7f13-4fbe-b0c4-7830d4394bb5"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("698f790a-ebd0-4129-b3d0-9a1a521ce46b"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("79ab89fd-63cc-4eab-a91c-3a242a6b4d28"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("80eaf3a8-8140-4df4-84b2-ee41045c7836"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("8b22f515-2f12-42f3-8dfe-afcb7397fc35"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("8d0a3bc9-f683-4169-92aa-9d18cb1175a4"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("95133a21-6eb7-40c5-92ac-22f471654fd4"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("976097c5-1afd-4794-a81d-766ae7917b48"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("9794d305-1daf-4e40-a2b9-d60ca1ead913"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("9a2a3e64-d2ba-400a-a40d-ea9c0c83054c"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("9e7a432f-9475-4918-81a6-7df814778420"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("a465a511-f7ac-45d8-b060-e9383e19e34c"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("a6f2a41f-3dfa-4444-a178-66a6b04000cf"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("a79d0842-79b7-4571-883e-57fcd192bf5f"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("ab528f01-56af-48e9-8987-39649e7a80b1"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("ae29638e-fbba-4a0a-80d9-db3583843064"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("af884be0-8187-43b2-8396-286e1ba89d72"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("bb0c0b1c-fa60-4514-ab8a-b31fc4d9894d"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("c0e7a8f8-288b-434d-aae6-04293876b5eb"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("c24974b6-5f2a-4940-98d2-ad02e475ec2a"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("c8938fce-9fef-484a-93a3-9acd8395981b"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("c9ba6305-9c32-4999-8bac-db88f073097f"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("ce76d53b-dce6-4b80-b78a-4843c1801516"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("d25e53ac-76d8-4228-8e7e-0b36d5c2f408"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("d570ed6e-1027-4a1c-8a42-a31c5031e009"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("da5b44bd-6e3c-4dd7-aced-88ed7a5bb0ce"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("e14e857f-a857-432e-b45a-68452ad1a993"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("ebf04c7f-9fd0-43cf-aea5-a67469cb6003"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("f2438baf-0e77-48cd-8964-8349071e4838"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("f29ac2cf-b3b2-4577-b986-599101db9d7c"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("f3943148-62c7-4047-a8da-f8bf1fd5100d"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("fa41d77d-8737-44a8-bba7-949872ffb214"));

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: new Guid("fcb181c6-3fe2-4686-af7d-881548f32b92"));

            migrationBuilder.InsertData(
                table: "Icons",
                columns: new[] { "Id", "Name", "Url" },
                values: new object[,]
                {
                    { new Guid("06bc51d0-70a3-461d-a822-ee644ee67632"), "Utilities", "https://localhost:7000/images/icons/temp/utilities.png" },
                    { new Guid("06d6043a-9afb-44a7-acff-353a46a2c1a0"), "Shopping", "https://localhost:7000/images/icons/temp/shopping.svg" },
                    { new Guid("12438a1d-7b06-4ef1-ae30-763620105031"), "Salary", "https://localhost:7000/images/icons/temp/salary.png" },
                    { new Guid("22f1a612-90a4-48b3-9e2b-fb52f39ac11b"), "Books", "https://localhost:7000/images/icons/temp/books.png" },
                    { new Guid("5bd788c6-db2c-4d19-9849-5d839495cf11"), "Video Recorder", "https://localhost:7000/images/icons/temp/video-recorder.png" },
                    { new Guid("845bb694-d6c2-4efd-9891-c328b2037634"), "Theater Masks", "https://localhost:7000/images/icons/temp/theater-masks.png" },
                    { new Guid("99f2d9ce-7887-4cfc-bc8c-315b16b29376"), "Transportation", "https://localhost:7000/images/icons/temp/transportation.png" },
                    { new Guid("9f72dae8-197d-4529-bbfd-532071d146c0"), "House", "https://localhost:7000/images/icons/temp/house.png" },
                    { new Guid("a74df08c-86a4-4079-95ae-9ff14a65fb32"), "Files", "https://localhost:7000/images/icons/temp/files.txt" },
                    { new Guid("dcd6cc38-f6e2-40d1-8aa0-d00cc9d27311"), "Save Money", "https://localhost:7000/images/icons/temp/save-money.png" },
                    { new Guid("df167302-d411-44a5-bd48-0db61f4c07d8"), "Food", "https://localhost:7000/images/icons/temp/food.png" },
                    { new Guid("f044b82d-77d2-4243-afd0-304c3053f7d1"), "Pills", "https://localhost:7000/images/icons/temp/pills.png" }
                });
        }
    }
}
