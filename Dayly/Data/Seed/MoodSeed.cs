using Dayly.Data;
using Dayly.Entities;

public static class DbInitializer
{
    public static void SeedPreTags(AppDbContext context)
    {
        if (!context.Tags.Any())
        {
            var seedDate = new DateTime(2024, 01, 01, 0, 0, 0, DateTimeKind.Utc);
            context.Tags.AddRange(
            new PreTag
            {
                Id = Guid.Parse("a3f1c9e2-4b7d-4e6a-9f2c-8d1b7e4c2a90"),
                Name = "Work",
                CreatedAt = seedDate
            },
            new PreTag
            {
                Id = Guid.Parse("b9d2f6a1-1c84-4d3b-8e7f-2a6c5d9e4b10"),
                Name = "Career",
                CreatedAt = seedDate
            },
            new PreTag
            {
                Id = Guid.Parse("c4a8d1f7-9e3b-4a2c-81d6-f2b9e5a0c743"),
                Name = "Studies",
                CreatedAt = seedDate
            },
            new PreTag
            {
                Id = Guid.Parse("d7e2b4a9-5c1f-43a8-9d6e-b0f4c2a17853"),
                Name = "Family",
                CreatedAt = seedDate
            },
            new PreTag
            {
                Id = Guid.Parse("e1c9a5d4-8f6b-4e73-b2a0-d9c7f51486ab"),
                Name = "Friends",
                CreatedAt = seedDate
            },
            new PreTag
            {
                Id = Guid.Parse("f2b6e4c1-0a97-4d85-8c3a-91e7bdf54260"),
                Name = "Relationships",
                CreatedAt = seedDate
            },
            new PreTag
            {
                Id = Guid.Parse("0a9d7c4e-b6f1-4a82-93e5-1c2f8bd764a9"),
                Name = "Health",
                CreatedAt = seedDate
            },
            new PreTag
            {
                Id = Guid.Parse("1f4c9e7a-6b0d-4c52-8a93-e7b1d2f965c4"),
                Name = "Fitness",
                CreatedAt = seedDate
            },
            new PreTag
            {
                Id = Guid.Parse("2d8b4a6c-e9f7-4a13-bc50-7e1f9d5c624a"),
                Name = "Personal Growth",
                CreatedAt = seedDate
            },
            new PreTag
            {
                Id = Guid.Parse("3a7c1d9e-b4f6-49a5-8c20-e2d7f615b948"),
                Name = "Self-care",
                CreatedAt = seedDate
            },
            new PreTag
            {
                Id = Guid.Parse("4e9f2a1b-c6d7-41a5-8b30-df5c97e46218"),
                Name = "Hobbies",
                CreatedAt = seedDate
            },
            new PreTag
            {
                Id = Guid.Parse("5b8a9c2e-4d17-4f60-b3a5-ec71d92f684a"),
                Name = "Travel",
                CreatedAt = seedDate
            },
            new PreTag
            {
                Id = Guid.Parse("6d7c1a4b-e9f5-41c8-82a6-3fbd0e795214"),
                Name = "Nature",
                CreatedAt = seedDate
            },
            new PreTag
            {
                Id = Guid.Parse("7c5a6e9d-1b4f-4a28-b3c0-fd928e74165a"),
                Name = "Finance",
                CreatedAt = seedDate
            },
            new PreTag
            {
                Id = Guid.Parse("8e1d7b6f-9a24-4c53-b0f8-2d5a947ec613"),
                Name = "Spirituality",
                CreatedAt = seedDate
            }
            );
            context.SaveChanges();
        }
    }
}
