namespace MonKey.Services.Core
{
    using Data.Models;

    /// <summary>
    /// The starter categories every new user gets a personal copy of at registration.
    /// Icon IDs are the fixed IDs seeded in IconConfiguration.
    /// </summary>
    internal static class DefaultCategories
    {
        internal static readonly IReadOnlyList<(string Name, CategoryType Type, Guid IconId)> All =
        [
            ("Salary", CategoryType.Income, new Guid("f29ac2cf-b3b2-4577-b986-599101db9d7c")),
            ("Bonus", CategoryType.Income, new Guid("c24974b6-5f2a-4940-98d2-ad02e475ec2a")),
            ("Freelance", CategoryType.Income, new Guid("80eaf3a8-8140-4df4-84b2-ee41045c7836")),
            ("Interest", CategoryType.Income, new Guid("e14e857f-a857-432e-b45a-68452ad1a993")),
            ("Gifts Received", CategoryType.Income, new Guid("2a886774-cf5f-4ae6-8e3e-813c9358518e")),
            ("Tax Refund", CategoryType.Income, new Guid("2ff917b0-25d2-4a71-baaf-ebaa3f724650")),

            ("Groceries", CategoryType.Outcome, new Guid("54a874f3-bd7a-4b28-9aaa-e910cfcc60f1")),
            ("Rent & Home", CategoryType.Outcome, new Guid("8b22f515-2f12-42f3-8dfe-afcb7397fc35")),
            ("Electricity", CategoryType.Outcome, new Guid("572a6ec1-7acc-4eb4-ad75-140edfb5d0de")),
            ("Water", CategoryType.Outcome, new Guid("1c1c1f48-9ad0-4a84-b869-2a3937c884cc")),
            ("Internet", CategoryType.Outcome, new Guid("470b12ed-1b27-42c0-abf3-1a33f6fdb324")),
            ("Mobile Phone", CategoryType.Outcome, new Guid("229e2f2d-7b7f-4238-8b09-a1f97f3c654d")),
            ("Transport", CategoryType.Outcome, new Guid("568b53fd-f334-4a8a-bf64-4c65855084ca")),
            ("Dining Out", CategoryType.Outcome, new Guid("0facb680-f4d9-47ef-b2f2-9199d25612b0")),
            ("Doctor", CategoryType.Outcome, new Guid("a465a511-f7ac-45d8-b060-e9383e19e34c")),
            ("Pharmacy", CategoryType.Outcome, new Guid("1822e163-6f52-43d1-b68b-74186e5c99f7")),
            ("Clothing", CategoryType.Outcome, new Guid("a79d0842-79b7-4571-883e-57fcd192bf5f")),
            ("Cinema & Events", CategoryType.Outcome, new Guid("37340e43-bee5-4d93-b628-5c63968b9e1a")),
            ("Gifts", CategoryType.Outcome, new Guid("497ed036-c301-4a83-b05a-8bd17c179185")),
            ("Holidays", CategoryType.Outcome, new Guid("d25e53ac-76d8-4228-8e7e-0b36d5c2f408")),
        ];
    }
}
