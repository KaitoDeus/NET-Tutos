using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NET_Tutos.Models.Entities;

namespace NET_Tutos.Data;

public static partial class DbInitializer
{
    private static async Task EnsurePlaygroundTablesExistAsync(AppDbContext context)
    {
        if (context.Database.IsSqlite())
        {
            await context.Database.ExecuteSqlRawAsync(@"
                CREATE TABLE IF NOT EXISTS ""CodingChallenges"" (
                    ""Id"" INTEGER NOT NULL CONSTRAINT ""PK_CodingChallenges"" PRIMARY KEY AUTOINCREMENT,
                    ""Title"" TEXT NOT NULL,
                    ""Slug"" TEXT NOT NULL,
                    ""ShortDescription"" TEXT NOT NULL,
                    ""InstructionsMarkdown"" TEXT NOT NULL,
                    ""InitialCode"" TEXT NOT NULL,
                    ""SolutionCode"" TEXT NULL,
                    ""Difficulty"" INTEGER NOT NULL,
                    ""CategoryId"" INTEGER NULL,
                    ""XpReward"" INTEGER NOT NULL,
                    ""OrderIndex"" INTEGER NOT NULL,
                    CONSTRAINT ""FK_CodingChallenges_Categories_CategoryId"" FOREIGN KEY (""CategoryId"") REFERENCES ""Categories"" (""Id"") ON DELETE SET NULL
                );

                CREATE UNIQUE INDEX IF NOT EXISTS ""IX_CodingChallenges_Slug"" ON ""CodingChallenges"" (""Slug"");

                CREATE TABLE IF NOT EXISTS ""CodeTestCases"" (
                    ""Id"" INTEGER NOT NULL CONSTRAINT ""PK_CodeTestCases"" PRIMARY KEY AUTOINCREMENT,
                    ""CodingChallengeId"" INTEGER NOT NULL,
                    ""InputParameters"" TEXT NOT NULL,
                    ""ExpectedOutput"" TEXT NOT NULL,
                    ""IsHidden"" INTEGER NOT NULL,
                    ""Explanation"" TEXT NULL,
                    CONSTRAINT ""FK_CodeTestCases_CodingChallenges_CodingChallengeId"" FOREIGN KEY (""CodingChallengeId"") REFERENCES ""CodingChallenges"" (""Id"") ON DELETE CASCADE
                );

                CREATE TABLE IF NOT EXISTS ""CodeSubmissions"" (
                    ""Id"" INTEGER NOT NULL CONSTRAINT ""PK_CodeSubmissions"" PRIMARY KEY AUTOINCREMENT,
                    ""UserId"" TEXT NOT NULL,
                    ""CodingChallengeId"" INTEGER NOT NULL,
                    ""SubmittedCode"" TEXT NOT NULL,
                    ""IsPassed"" INTEGER NOT NULL,
                    ""PassedTestsCount"" INTEGER NOT NULL,
                    ""TotalTestsCount"" INTEGER NOT NULL,
                    ""ExecutionTimeMs"" INTEGER NOT NULL,
                    ""XpEarned"" INTEGER NOT NULL,
                    ""SubmittedAt"" TEXT NOT NULL,
                    CONSTRAINT ""FK_CodeSubmissions_AspNetUsers_UserId"" FOREIGN KEY (""UserId"") REFERENCES ""AspNetUsers"" (""Id"") ON DELETE CASCADE,
                    CONSTRAINT ""FK_CodeSubmissions_CodingChallenges_CodingChallengeId"" FOREIGN KEY (""CodingChallengeId"") REFERENCES ""CodingChallenges"" (""Id"") ON DELETE CASCADE
                );
            ");
        }
        else if (context.Database.IsSqlServer())
        {
            await context.Database.ExecuteSqlRawAsync(@"
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'CodingChallenges')
                BEGIN
                    CREATE TABLE [CodingChallenges] (
                        [Id] int NOT NULL IDENTITY,
                        [Title] nvarchar(200) NOT NULL,
                        [Slug] nvarchar(200) NOT NULL,
                        [ShortDescription] nvarchar(500) NOT NULL,
                        [InstructionsMarkdown] nvarchar(max) NOT NULL,
                        [InitialCode] nvarchar(max) NOT NULL,
                        [SolutionCode] nvarchar(max) NULL,
                        [Difficulty] int NOT NULL,
                        [CategoryId] int NULL,
                        [XpReward] int NOT NULL,
                        [OrderIndex] int NOT NULL,
                        CONSTRAINT [PK_CodingChallenges] PRIMARY KEY ([Id]),
                        CONSTRAINT [FK_CodingChallenges_Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [Categories] ([Id]) ON DELETE SET NULL
                    );
                    CREATE UNIQUE INDEX [IX_CodingChallenges_Slug] ON [CodingChallenges] ([Slug]);
                END

                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'CodeTestCases')
                BEGIN
                    CREATE TABLE [CodeTestCases] (
                        [Id] int NOT NULL IDENTITY,
                        [CodingChallengeId] int NOT NULL,
                        [InputParameters] nvarchar(500) NOT NULL,
                        [ExpectedOutput] nvarchar(500) NOT NULL,
                        [IsHidden] bit NOT NULL,
                        [Explanation] nvarchar(500) NULL,
                        CONSTRAINT [PK_CodeTestCases] PRIMARY KEY ([Id]),
                        CONSTRAINT [FK_CodeTestCases_CodingChallenges_CodingChallengeId] FOREIGN KEY ([CodingChallengeId]) REFERENCES [CodingChallenges] ([Id]) ON DELETE CASCADE
                    );
                END

                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'CodeSubmissions')
                BEGIN
                    CREATE TABLE [CodeSubmissions] (
                        [Id] int NOT NULL IDENTITY,
                        [UserId] nvarchar(450) NOT NULL,
                        [CodingChallengeId] int NOT NULL,
                        [SubmittedCode] nvarchar(max) NOT NULL,
                        [IsPassed] bit NOT NULL,
                        [PassedTestsCount] int NOT NULL,
                        [TotalTestsCount] int NOT NULL,
                        [ExecutionTimeMs] bigint NOT NULL,
                        [XpEarned] int NOT NULL,
                        [SubmittedAt] datetime2 NOT NULL,
                        CONSTRAINT [PK_CodeSubmissions] PRIMARY KEY ([Id]),
                        CONSTRAINT [FK_CodeSubmissions_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE,
                        CONSTRAINT [FK_CodeSubmissions_CodingChallenges_CodingChallengeId] FOREIGN KEY ([CodingChallengeId]) REFERENCES [CodingChallenges] ([Id]) ON DELETE CASCADE
                    );
                END
            ");
        }
    }

    private static async Task EnsureDiscussionAndGamificationTablesExistAsync(AppDbContext context)
    {
        bool isSqlite = context.Database.ProviderName?.Contains("Sqlite", StringComparison.OrdinalIgnoreCase) == true;

        if (isSqlite)
        {
            await context.Database.ExecuteSqlRawAsync(@"
                CREATE TABLE IF NOT EXISTS [DiscussionComments] (
                    [Id] INTEGER PRIMARY KEY AUTOINCREMENT,
                    [TutorialId] INTEGER NULL,
                    [CodingChallengeId] INTEGER NULL,
                    [UserId] TEXT NOT NULL,
                    [ParentCommentId] INTEGER NULL,
                    [ContentMarkdown] TEXT NOT NULL,
                    [UpvotesCount] INTEGER NOT NULL DEFAULT 0,
                    [IsPinned] INTEGER NOT NULL DEFAULT 0,
                    [IsBestAnswer] INTEGER NOT NULL DEFAULT 0,
                    [CreatedAt] TEXT NOT NULL,
                    [UpdatedAt] TEXT NULL,
                    FOREIGN KEY ([TutorialId]) REFERENCES [Tutorials] ([Id]) ON DELETE CASCADE,
                    FOREIGN KEY ([CodingChallengeId]) REFERENCES [CodingChallenges] ([Id]) ON DELETE CASCADE,
                    FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE,
                    FOREIGN KEY ([ParentCommentId]) REFERENCES [DiscussionComments] ([Id]) ON DELETE RESTRICT
                );

                CREATE TABLE IF NOT EXISTS [CommentUpvotes] (
                    [Id] INTEGER PRIMARY KEY AUTOINCREMENT,
                    [CommentId] INTEGER NOT NULL,
                    [UserId] TEXT NOT NULL,
                    [CreatedAt] TEXT NOT NULL,
                    FOREIGN KEY ([CommentId]) REFERENCES [DiscussionComments] ([Id]) ON DELETE CASCADE,
                    FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
                );

                CREATE UNIQUE INDEX IF NOT EXISTS [IX_CommentUpvotes_CommentId_UserId] 
                ON [CommentUpvotes] ([CommentId], [UserId]);

                CREATE TABLE IF NOT EXISTS [UserBadges] (
                    [Id] INTEGER PRIMARY KEY AUTOINCREMENT,
                    [UserId] TEXT NOT NULL,
                    [BadgeCode] TEXT NOT NULL,
                    [Title] TEXT NOT NULL,
                    [Description] TEXT NULL,
                    [IconClass] TEXT NOT NULL DEFAULT 'bi-award',
                    [ColorClass] TEXT NOT NULL DEFAULT 'primary',
                    [EarnedAt] TEXT NOT NULL,
                    FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
                );

                CREATE UNIQUE INDEX IF NOT EXISTS [IX_UserBadges_UserId_BadgeCode] 
                ON [UserBadges] ([UserId], [BadgeCode]);
            ");
        }
        else if (context.Database.IsSqlServer())
        {
            await context.Database.ExecuteSqlRawAsync(@"
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'DiscussionComments')
                BEGIN
                    CREATE TABLE [DiscussionComments] (
                        [Id] int NOT NULL IDENTITY,
                        [TutorialId] int NULL,
                        [CodingChallengeId] int NULL,
                        [UserId] nvarchar(450) NOT NULL,
                        [ParentCommentId] int NULL,
                        [ContentMarkdown] nvarchar(max) NOT NULL,
                        [UpvotesCount] int NOT NULL DEFAULT 0,
                        [IsPinned] bit NOT NULL DEFAULT 0,
                        [IsBestAnswer] bit NOT NULL DEFAULT 0,
                        [CreatedAt] datetime2 NOT NULL,
                        [UpdatedAt] datetime2 NULL,
                        CONSTRAINT [PK_DiscussionComments] PRIMARY KEY ([Id]),
                        CONSTRAINT [FK_DiscussionComments_Tutorials_TutorialId] FOREIGN KEY ([TutorialId]) REFERENCES [Tutorials] ([Id]) ON DELETE CASCADE,
                        CONSTRAINT [FK_DiscussionComments_CodingChallenges_CodingChallengeId] FOREIGN KEY ([CodingChallengeId]) REFERENCES [CodingChallenges] ([Id]) ON DELETE CASCADE,
                        CONSTRAINT [FK_DiscussionComments_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE,
                        CONSTRAINT [FK_DiscussionComments_DiscussionComments_ParentCommentId] FOREIGN KEY ([ParentCommentId]) REFERENCES [DiscussionComments] ([Id])
                    );
                END

                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'CommentUpvotes')
                BEGIN
                    CREATE TABLE [CommentUpvotes] (
                        [Id] int NOT NULL IDENTITY,
                        [CommentId] int NOT NULL,
                        [UserId] nvarchar(450) NOT NULL,
                        [CreatedAt] datetime2 NOT NULL,
                        CONSTRAINT [PK_CommentUpvotes] PRIMARY KEY ([Id]),
                        CONSTRAINT [FK_CommentUpvotes_DiscussionComments_CommentId] FOREIGN KEY ([CommentId]) REFERENCES [DiscussionComments] ([Id]) ON DELETE CASCADE,
                        CONSTRAINT [FK_CommentUpvotes_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
                    );
                    CREATE UNIQUE INDEX [IX_CommentUpvotes_CommentId_UserId] ON [CommentUpvotes] ([CommentId], [UserId]);
                END

                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'UserBadges')
                BEGIN
                    CREATE TABLE [UserBadges] (
                        [Id] int NOT NULL IDENTITY,
                        [UserId] nvarchar(450) NOT NULL,
                        [BadgeCode] nvarchar(50) NOT NULL,
                        [Title] nvarchar(150) NOT NULL,
                        [Description] nvarchar(300) NULL,
                        [IconClass] nvarchar(50) NOT NULL DEFAULT 'bi-award',
                        [ColorClass] nvarchar(50) NOT NULL DEFAULT 'primary',
                        [EarnedAt] datetime2 NOT NULL,
                        CONSTRAINT [PK_UserBadges] PRIMARY KEY ([Id]),
                        CONSTRAINT [FK_UserBadges_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
                    );
                    CREATE UNIQUE INDEX [IX_UserBadges_UserId_BadgeCode] ON [UserBadges] ([UserId], [BadgeCode]);
                END
            ");
        }
    }

    private static async Task EnsureStreakTablesExistAsync(AppDbContext context)
    {
        var isSqlite = context.Database.IsSqlite();
        if (isSqlite)
        {
            var existingColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var connection = context.Database.GetDbConnection();
            if (connection.State != System.Data.ConnectionState.Open)
            {
                await connection.OpenAsync();
            }
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = "PRAGMA table_info([AspNetUsers]);";
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        existingColumns.Add(reader.GetString(1));
                    }
                }
            }

            if (!existingColumns.Contains("CurrentStreak"))
            {
                await context.Database.ExecuteSqlRawAsync("ALTER TABLE [AspNetUsers] ADD COLUMN [CurrentStreak] INTEGER NOT NULL DEFAULT 0;");
            }

            if (!existingColumns.Contains("LongestStreak"))
            {
                await context.Database.ExecuteSqlRawAsync("ALTER TABLE [AspNetUsers] ADD COLUMN [LongestStreak] INTEGER NOT NULL DEFAULT 0;");
            }

            if (!existingColumns.Contains("LastCheckInDate"))
            {
                await context.Database.ExecuteSqlRawAsync("ALTER TABLE [AspNetUsers] ADD COLUMN [LastCheckInDate] TEXT NULL;");
            }

            await context.Database.ExecuteSqlRawAsync(@"
                CREATE TABLE IF NOT EXISTS [DailyCheckIns] (
                    [Id] INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    [UserId] TEXT NOT NULL,
                    [CheckInDate] TEXT NOT NULL,
                    [StreakDay] INTEGER NOT NULL DEFAULT 1,
                    [XpEarned] INTEGER NOT NULL DEFAULT 10,
                    [CreatedAt] TEXT NOT NULL,
                    FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
                );

                CREATE UNIQUE INDEX IF NOT EXISTS [IX_DailyCheckIns_UserId_CheckInDate]
                ON [DailyCheckIns] ([UserId], [CheckInDate]);
            ");
        }
        else if (context.Database.IsSqlServer())
        {
            await context.Database.ExecuteSqlRawAsync(@"
                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('AspNetUsers') AND name = 'CurrentStreak')
                    ALTER TABLE [AspNetUsers] ADD [CurrentStreak] int NOT NULL DEFAULT 0;

                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('AspNetUsers') AND name = 'LongestStreak')
                    ALTER TABLE [AspNetUsers] ADD [LongestStreak] int NOT NULL DEFAULT 0;

                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('AspNetUsers') AND name = 'LastCheckInDate')
                    ALTER TABLE [AspNetUsers] ADD [LastCheckInDate] datetime2 NULL;

                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'DailyCheckIns')
                BEGIN
                    CREATE TABLE [DailyCheckIns] (
                        [Id] int NOT NULL IDENTITY,
                        [UserId] nvarchar(450) NOT NULL,
                        [CheckInDate] datetime2 NOT NULL,
                        [StreakDay] int NOT NULL DEFAULT 1,
                        [XpEarned] int NOT NULL DEFAULT 10,
                        [CreatedAt] datetime2 NOT NULL,
                        CONSTRAINT [PK_DailyCheckIns] PRIMARY KEY ([Id]),
                        CONSTRAINT [FK_DailyCheckIns_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
                    );
                    CREATE UNIQUE INDEX [IX_DailyCheckIns_UserId_CheckInDate] ON [DailyCheckIns] ([UserId], [CheckInDate]);
                END
            ");
        }
    }

    private static async Task EnsureNotificationAndActivityTablesExistAsync(AppDbContext context)
    {
        var isSqlite = context.Database.IsSqlite();
        if (isSqlite)
        {
            await context.Database.ExecuteSqlRawAsync(@"
                CREATE TABLE IF NOT EXISTS [UserNotifications] (
                    [Id] INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    [UserId] TEXT NOT NULL,
                    [Title] TEXT NOT NULL,
                    [Message] TEXT NOT NULL,
                    [TargetUrl] TEXT NULL,
                    [Type] INTEGER NOT NULL DEFAULT 0,
                    [IconClass] TEXT NULL,
                    [ColorClass] TEXT NULL,
                    [IsRead] INTEGER NOT NULL DEFAULT 0,
                    [ReadAt] TEXT NULL,
                    [CreatedAt] TEXT NOT NULL,
                    FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
                );

                CREATE INDEX IF NOT EXISTS [IX_UserNotifications_UserId_IsRead]
                ON [UserNotifications] ([UserId], [IsRead]);

                CREATE TABLE IF NOT EXISTS [ActivityFeedItems] (
                    [Id] INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    [UserId] TEXT NULL,
                    [UserDisplayName] TEXT NOT NULL,
                    [UserAvatar] TEXT NULL,
                    [Type] INTEGER NOT NULL DEFAULT 0,
                    [Title] TEXT NOT NULL,
                    [Description] TEXT NOT NULL,
                    [TargetUrl] TEXT NULL,
                    [XpEarned] INTEGER NOT NULL DEFAULT 0,
                    [BadgeCode] TEXT NULL,
                    [CreatedAt] TEXT NOT NULL,
                    FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE SET NULL
                );

                CREATE INDEX IF NOT EXISTS [IX_ActivityFeedItems_CreatedAt]
                ON [ActivityFeedItems] ([CreatedAt]);
            ");
        }
        else if (context.Database.IsSqlServer())
        {
            await context.Database.ExecuteSqlRawAsync(@"
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'UserNotifications')
                BEGIN
                    CREATE TABLE [UserNotifications] (
                        [Id] int NOT NULL IDENTITY,
                        [UserId] nvarchar(450) NOT NULL,
                        [Title] nvarchar(250) NOT NULL,
                        [Message] nvarchar(1000) NOT NULL,
                        [TargetUrl] nvarchar(500) NULL,
                        [Type] int NOT NULL DEFAULT 0,
                        [IconClass] nvarchar(50) NULL,
                        [ColorClass] nvarchar(50) NULL,
                        [IsRead] bit NOT NULL DEFAULT 0,
                        [ReadAt] datetime2 NULL,
                        [CreatedAt] datetime2 NOT NULL,
                        CONSTRAINT [PK_UserNotifications] PRIMARY KEY ([Id]),
                        CONSTRAINT [FK_UserNotifications_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
                    );
                    CREATE INDEX [IX_UserNotifications_UserId_IsRead] ON [UserNotifications] ([UserId], [IsRead]);
                END

                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ActivityFeedItems')
                BEGIN
                    CREATE TABLE [ActivityFeedItems] (
                        [Id] int NOT NULL IDENTITY,
                        [UserId] nvarchar(450) NULL,
                        [UserDisplayName] nvarchar(150) NOT NULL,
                        [UserAvatar] nvarchar(500) NULL,
                        [Type] int NOT NULL DEFAULT 0,
                        [Title] nvarchar(250) NOT NULL,
                        [Description] nvarchar(500) NOT NULL,
                        [TargetUrl] nvarchar(500) NULL,
                        [XpEarned] int NOT NULL DEFAULT 0,
                        [BadgeCode] nvarchar(50) NULL,
                        [CreatedAt] datetime2 NOT NULL,
                        CONSTRAINT [PK_ActivityFeedItems] PRIMARY KEY ([Id]),
                        CONSTRAINT [FK_ActivityFeedItems_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE SET NULL
                    );
                    CREATE INDEX [IX_ActivityFeedItems_CreatedAt] ON [ActivityFeedItems] ([CreatedAt]);
                END
            ");
        }
    }

    private static async Task SeedInitialDiscussionsAndBadgesAsync(AppDbContext context, UserManager<ApplicationUser> userManager)
    {
        var admin = await userManager.FindByEmailAsync("admin@nettutos.com");
        if (admin == null) return;

        // Seed Admin badges
        var badges = new List<UserBadge>
        {
            new() { UserId = admin.Id, BadgeCode = "NEWBIE", Title = "Tân Binh .NET", Description = "Bắt đầu hành trình và hoàn thành bài học lý thuyết đầu tiên", IconClass = "bi-rocket-takeoff-fill", ColorClass = "primary", EarnedAt = DateTime.UtcNow },
            new() { UserId = admin.Id, BadgeCode = "SCHOLAR", Title = "Học Giả Chăm Chỉ", Description = "Kiên trì tích lũy kiến thức và hoàn thành từ 5 bài học", IconClass = "bi-book-half", ColorClass = "info", EarnedAt = DateTime.UtcNow },
            new() { UserId = admin.Id, BadgeCode = "CERTIFIED", Title = "Bậc Thầy Chứng Chỉ", Description = "Vượt qua kỳ thi tốt nghiệp và nhận chứng chỉ số chính thức", IconClass = "bi-award-fill", ColorClass = "success", EarnedAt = DateTime.UtcNow },
            new() { UserId = admin.Id, BadgeCode = "COMMUNITY_HERO", Title = "Người Truyền Lửa", Description = "Tích cực đóng góp lời giải và hỗ trợ cộng đồng học viên", IconClass = "bi-chat-heart-fill", ColorClass = "purple", EarnedAt = DateTime.UtcNow },
            new() { UserId = admin.Id, BadgeCode = "STREAK_3", Title = "Ngọn Lửa Bền Bỉ", Description = "Duy trì chuỗi học tập 3 ngày liên tục", IconClass = "bi-fire", ColorClass = "danger", EarnedAt = DateTime.UtcNow },
            new() { UserId = admin.Id, BadgeCode = "STREAK_7", Title = "Chiến Binh Kỷ Luật", Description = "Duy trì chuỗi học tập 7 ngày liên tiếp không nghỉ", IconClass = "bi-shield-check", ColorClass = "warning", EarnedAt = DateTime.UtcNow },
            new() { UserId = admin.Id, BadgeCode = "STREAK_30", Title = "Huyền Thoại Bất Bại", Description = "Kỷ lục 30 ngày kiên trì học tập liên tục cùng .NET", IconClass = "bi-trophy-fill", ColorClass = "primary", EarnedAt = DateTime.UtcNow }
        };

        foreach (var b in badges)
        {
            if (!await context.UserBadges.AnyAsync(ub => ub.UserId == admin.Id && ub.BadgeCode == b.BadgeCode))
            {
                context.UserBadges.Add(b);
            }
        }

        var firstTutorial = await context.Tutorials.OrderBy(t => t.OrderIndex).FirstOrDefaultAsync();
        if (firstTutorial != null)
        {
            var pinnedComment = new DiscussionComment
            {
                TutorialId = firstTutorial.Id,
                UserId = admin.Id,
                ContentMarkdown = "👋 Chào mừng bạn đến với khu vực thảo luận của bài học! Nếu gặp bất kỳ vướng mắc nào về cú pháp C# hoặc thiết lập môi trường .NET, hãy để lại câu hỏi để được giải đáp nhanh chóng nhé.",
                IsPinned = true,
                UpvotesCount = 5,
                CreatedAt = DateTime.UtcNow.AddHours(-2)
            };
            context.DiscussionComments.Add(pinnedComment);

            var questionComment = new DiscussionComment
            {
                TutorialId = firstTutorial.Id,
                UserId = admin.Id,
                ContentMarkdown = "💡 **Câu hỏi tham khảo**: Cho mình hỏi sự khác nhau căn bản giữa lệnh `dotnet --info` và `dotnet --version` trong Terminal là gì?",
                UpvotesCount = 2,
                CreatedAt = DateTime.UtcNow.AddMinutes(-45)
            };
            context.DiscussionComments.Add(questionComment);
            await context.SaveChangesAsync();

            var replyComment = new DiscussionComment
            {
                TutorialId = firstTutorial.Id,
                UserId = admin.Id,
                ParentCommentId = questionComment.Id,
                ContentMarkdown = "`dotnet --version` chỉ in ra phiên bản SDK đang kích hoạt hiện tại. Trong khi `dotnet --info` sẽ liệt kê toàn bộ thông tin chi tiết về môi trường: kiến trúc hệ điều hành (x64/ARM), danh sách tất cả các .NET SDK và .NET Runtime đã cài đặt trên máy.",
                IsBestAnswer = true,
                UpvotesCount = 4,
                CreatedAt = DateTime.UtcNow.AddMinutes(-30)
            };
            context.DiscussionComments.Add(replyComment);
        }

        // Initialize sample streak for admin if not already set
        if (admin.CurrentStreak == 0)
        {
            admin.CurrentStreak = 5;
            admin.LongestStreak = 5;
            admin.LastCheckInDate = DateTime.UtcNow.Date;
            await userManager.UpdateAsync(admin);

            if (!await context.DailyCheckIns.AnyAsync(d => d.UserId == admin.Id))
            {
                var today = DateTime.UtcNow.Date;
                for (int i = 4; i >= 0; i--)
                {
                    context.DailyCheckIns.Add(new DailyCheckIn
                    {
                        UserId = admin.Id,
                        CheckInDate = today.AddDays(-i),
                        StreakDay = 5 - i,
                        XpEarned = 20,
                        CreatedAt = DateTime.UtcNow.AddDays(-i)
                    });
                }
            }
        }

        // Seed sample notifications for admin if none exist
        if (!await context.UserNotifications.AnyAsync(n => n.UserId == admin.Id))
        {
            context.UserNotifications.AddRange(
                new UserNotification
                {
                    UserId = admin.Id,
                    Title = "Chào mừng bạn đến với NET-Tutos! 🚀",
                    Message = "Chúc mừng bạn đã gia nhập nền tảng học tập C# & .NET chuyên sâu. Hãy bắt đầu bài học đầu tiên ngay!",
                    Type = NotificationType.General,
                    IconClass = "bi-rocket-takeoff-fill",
                    ColorClass = "text-primary",
                    TargetUrl = "/Tutorials",
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow.AddHours(-3)
                },
                new UserNotification
                {
                    UserId = admin.Id,
                    Title = "Chuỗi học tập đạt 5 ngày liên tục! 🔥",
                    Message = "Bạn đã duy trì ngọn lửa học tập kiên trì 5 ngày liên tiếp. Tiếp tục phát huy nhé!",
                    Type = NotificationType.StreakReminder,
                    IconClass = "bi-fire",
                    ColorClass = "text-danger",
                    TargetUrl = "/Streak",
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow.AddHours(-1)
                },
                new UserNotification
                {
                    UserId = admin.Id,
                    Title = "Mở khóa huy hiệu 'Huyền Thoại Bất Bại' 🏆",
                    Message = "Bạn vừa đạt thành tích vinh danh danh giá trên Bảng Xếp Hạng học viên.",
                    Type = NotificationType.BadgeEarned,
                    IconClass = "bi-trophy-fill",
                    ColorClass = "text-warning",
                    TargetUrl = "/Leaderboard",
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow.AddMinutes(-30)
                }
            );
        }

        // Seed sample community activities if none exist
        if (!await context.ActivityFeedItems.AnyAsync())
        {
            context.ActivityFeedItems.AddRange(
                new ActivityFeedItem
                {
                    UserId = admin.Id,
                    UserDisplayName = "Quản trị viên Hệ thống",
                    Type = ActivityType.BadgeEarned,
                    Title = "đã mở khóa huy hiệu",
                    Description = "Huyền Thoại Bất Bại (30 ngày kiên trì học tập)",
                    TargetUrl = "/Leaderboard",
                    XpEarned = 100,
                    BadgeCode = "STREAK_30",
                    CreatedAt = DateTime.UtcNow.AddMinutes(-20)
                },
                new ActivityFeedItem
                {
                    UserId = admin.Id,
                    UserDisplayName = "Quản trị viên Hệ thống",
                    Type = ActivityType.StreakAchieved,
                    Title = "đã đạt chuỗi ngọn lửa học tập",
                    Description = "5 ngày học tập liên tục không ngắt quãng 🔥",
                    TargetUrl = "/Streak",
                    XpEarned = 35,
                    CreatedAt = DateTime.UtcNow.AddHours(-1)
                },
                new ActivityFeedItem
                {
                    UserId = admin.Id,
                    UserDisplayName = "Quản trị viên Hệ thống",
                    Type = ActivityType.ChallengeSolved,
                    Title = "đã giải thành công thử thách thuật toán",
                    Description = "Hai Con Số (Two Sum) - C# Algorithmic Mastery",
                    TargetUrl = "/Playground/Challenges",
                    XpEarned = 30,
                    CreatedAt = DateTime.UtcNow.AddHours(-2)
                },
                new ActivityFeedItem
                {
                    UserId = admin.Id,
                    UserDisplayName = "Quản trị viên Hệ thống",
                    Type = ActivityType.LessonCompleted,
                    Title = "đã hoàn thành bài học",
                    Description = "Bài 1: Tổng quan hệ sinh thái .NET & Cài đặt môi trường",
                    TargetUrl = "/bai-hoc/tong-quan-he-sinh-thai-dotnet-cai-dat-moi-truong",
                    XpEarned = 20,
                    CreatedAt = DateTime.UtcNow.AddHours(-4)
                }
            );
        }

        await context.SaveChangesAsync();
    }

    private static async Task EnsureCapstoneProjectTablesExistAsync(AppDbContext context)
    {
        var isSqlite = context.Database.IsSqlite();
        if (isSqlite)
        {
            await context.Database.ExecuteSqlRawAsync(@"
                CREATE TABLE IF NOT EXISTS [CapstoneProjects] (
                    [Id] INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    [Title] TEXT NOT NULL,
                    [Slug] TEXT NOT NULL,
                    [ShortDescription] TEXT NOT NULL,
                    [FullContentMarkdown] TEXT NOT NULL,
                    [RequirementsMarkdown] TEXT NOT NULL,
                    [TechStack] TEXT NOT NULL,
                    [Level] INTEGER NOT NULL DEFAULT 2,
                    [EstimatedHours] INTEGER NOT NULL DEFAULT 15,
                    [RewardXp] INTEGER NOT NULL DEFAULT 200,
                    [GitHubTemplateUrl] TEXT NULL,
                    [CategoryId] INTEGER NOT NULL,
                    [OrderIndex] INTEGER NOT NULL DEFAULT 0,
                    [IsPublished] INTEGER NOT NULL DEFAULT 1,
                    [CreatedAt] TEXT NOT NULL,
                    FOREIGN KEY ([CategoryId]) REFERENCES [Categories] ([Id]) ON DELETE CASCADE
                );

                CREATE UNIQUE INDEX IF NOT EXISTS [IX_CapstoneProjects_Slug]
                ON [CapstoneProjects] ([Slug]);

                CREATE TABLE IF NOT EXISTS [ProjectSubmissions] (
                    [Id] INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    [ProjectId] INTEGER NOT NULL,
                    [UserId] TEXT NOT NULL,
                    [GitHubRepoUrl] TEXT NOT NULL,
                    [LiveDemoUrl] TEXT NULL,
                    [Notes] TEXT NOT NULL,
                    [Status] INTEGER NOT NULL DEFAULT 0,
                    [Score] INTEGER NULL,
                    [ReviewerFeedback] TEXT NULL,
                    [ReviewedByUserId] TEXT NULL,
                    [SubmittedAt] TEXT NOT NULL,
                    [ReviewedAt] TEXT NULL,
                    [XpAwarded] INTEGER NOT NULL DEFAULT 0,
                    FOREIGN KEY ([ProjectId]) REFERENCES [CapstoneProjects] ([Id]) ON DELETE CASCADE,
                    FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE,
                    FOREIGN KEY ([ReviewedByUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE SET NULL
                );

                CREATE INDEX IF NOT EXISTS [IX_ProjectSubmissions_ProjectId_UserId]
                ON [ProjectSubmissions] ([ProjectId], [UserId]);
            ");
        }
        else if (context.Database.IsSqlServer())
        {
            await context.Database.ExecuteSqlRawAsync(@"
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'CapstoneProjects')
                BEGIN
                    CREATE TABLE [CapstoneProjects] (
                        [Id] int NOT NULL IDENTITY,
                        [Title] nvarchar(250) NOT NULL,
                        [Slug] nvarchar(250) NOT NULL,
                        [ShortDescription] nvarchar(500) NOT NULL,
                        [FullContentMarkdown] nvarchar(max) NOT NULL,
                        [RequirementsMarkdown] nvarchar(max) NOT NULL,
                        [TechStack] nvarchar(250) NOT NULL,
                        [Level] int NOT NULL DEFAULT 2,
                        [EstimatedHours] int NOT NULL DEFAULT 15,
                        [RewardXp] int NOT NULL DEFAULT 200,
                        [GitHubTemplateUrl] nvarchar(500) NULL,
                        [CategoryId] int NOT NULL,
                        [OrderIndex] int NOT NULL DEFAULT 0,
                        [IsPublished] bit NOT NULL DEFAULT 1,
                        [CreatedAt] datetime2 NOT NULL,
                        CONSTRAINT [PK_CapstoneProjects] PRIMARY KEY ([Id]),
                        CONSTRAINT [FK_CapstoneProjects_Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [Categories] ([Id]) ON DELETE CASCADE
                    );
                    CREATE UNIQUE INDEX [IX_CapstoneProjects_Slug] ON [CapstoneProjects] ([Slug]);
                END

                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ProjectSubmissions')
                BEGIN
                    CREATE TABLE [ProjectSubmissions] (
                        [Id] int NOT NULL IDENTITY,
                        [ProjectId] int NOT NULL,
                        [UserId] nvarchar(450) NOT NULL,
                        [GitHubRepoUrl] nvarchar(500) NOT NULL,
                        [LiveDemoUrl] nvarchar(500) NULL,
                        [Notes] nvarchar(2000) NOT NULL,
                        [Status] int NOT NULL DEFAULT 0,
                        [Score] int NULL,
                        [ReviewerFeedback] nvarchar(max) NULL,
                        [ReviewedByUserId] nvarchar(450) NULL,
                        [SubmittedAt] datetime2 NOT NULL,
                        [ReviewedAt] datetime2 NULL,
                        [XpAwarded] int NOT NULL DEFAULT 0,
                        CONSTRAINT [PK_ProjectSubmissions] PRIMARY KEY ([Id]),
                        CONSTRAINT [FK_ProjectSubmissions_CapstoneProjects_ProjectId] FOREIGN KEY ([ProjectId]) REFERENCES [CapstoneProjects] ([Id]) ON DELETE CASCADE,
                        CONSTRAINT [FK_ProjectSubmissions_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE,
                        CONSTRAINT [FK_ProjectSubmissions_AspNetUsers_ReviewedByUserId] FOREIGN KEY ([ReviewedByUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE SET NULL
                    );
                    CREATE INDEX [IX_ProjectSubmissions_ProjectId_UserId] ON [ProjectSubmissions] ([ProjectId], [UserId]);
                END
            ");
        }
    }

    private static async Task SeedCapstoneProjectsAsync(AppDbContext context)
    {
        var catWeb = await context.Categories.FirstOrDefaultAsync(c => c.Slug == "aspnet-core-mvc-api")
            ?? await context.Categories.OrderBy(c => c.OrderIndex).FirstOrDefaultAsync();

        if (catWeb == null) return;

        var catEf = await context.Categories.FirstOrDefaultAsync(c => c.Slug == "entity-framework-core") ?? catWeb;
        var catOop = await context.Categories.FirstOrDefaultAsync(c => c.Slug == "oop-csharp-nang-cao") ?? catWeb;

        var projects = new List<CapstoneProject>
        {
            new()
            {
                Title = "Xây dựng RESTful Web API Quản Lý Thư Viện Sách (Book Library API)",
                Slug = "xay-dung-restful-web-api-quan-ly-thu-vien-sach",
                ShortDescription = "Thiết kế và xây dựng dịch vụ RESTful API chuẩn mực bằng ASP.NET Core Web API kết hợp Entity Framework Core, áp dụng DTOs, Repository Pattern, Dependency Injection và Swagger UI.",
                TechStack = "ASP.NET Core 10 Web API, EF Core, SQLite/SQL Server, Swagger / OpenAPI, AutoMapper",
                Level = DifficultyLevel.Beginner,
                EstimatedHours = 10,
                RewardXp = 150,
                OrderIndex = 1,
                GitHubTemplateUrl = "https://github.com/dotnet/dotnet-docker",
                CategoryId = catWeb.Id,
                IsPublished = true,
                CreatedAt = DateTime.UtcNow.AddDays(-10),
                RequirementsMarkdown = @"### 🎯 Mục Tiêu Dự Án
Xây dựng một hệ thống Web API RESTful hoàn chỉnh hỗ trợ nghiệp vụ mượn/trả và quản lý kho sách thư viện. Dự án giúp bạn làm chủ cách xây dựng API chuẩn REST, xử lý dữ liệu với EF Core và tài liệu hóa qua Swagger.

---

### 📋 Yêu Cầu Chức Năng (Functional Requirements)
1. **Quản lý Danh mục Sách (Books CRUD)**:
   - `GET /api/books`: Lấy danh sách sách (hỗ trợ phân trang `pageIndex`, `pageSize`, lọc theo thể loại `genre` và tìm kiếm theo `title`).
   - `GET /api/books/{id}`: Xem chi tiết cuốn sách kèm thông tin tác giả và trạng thái còn hàng.
   - `POST /api/books`: Thêm sách mới (Validate dữ liệu đầu vào: Tiêu đề không rỗng, Năm xuất bản hợp lệ, Giá bán > 0).
   - `PUT /api/books/{id}`: Cập nhật thông tin sách.
   - `DELETE /api/books/{id}`: Xóa sách (chỉ cho phép xóa khi sách không có người đang mượn).
2. **Quản lý Độc Giả (Members)**:
   - Thêm độc giả mới kèm số điện thoại, email và mã thẻ thư viện.
3. **Nghiệp Vụ Mượn/Trả Sách (Borrowing Transactions)**:
   - `POST /api/borrow`: Tạo phiếu mượn sách. Tự động giảm số lượng tồn kho `AvailableCopies`.
   - `POST /api/return`: Ghi nhận trả sách và tính phí quá hạn nếu có.

---

### 🛡️ Tiêu Chuẩn Kỹ Thuật (Technical Rubrics & Clean Code)
- [ ] **Data Transfer Objects (DTOs)**: Tuyệt đối không trả trực tiếp Database Entity ra Controller. Dùng DTOs riêng cho Request và Response.
- [ ] **Repository Pattern & DI**: Tách tầng truy cập dữ liệu qua `IBookRepository` và đăng ký Scoped Service trong `Program.cs`.
- [ ] **Global Error Handling**: Xử lý ngoại lệ tập trung qua `UseExceptionHandler` hoặc `ExceptionFilter`, trả về định dạng `ProblemDetails` (RFC 7807).
- [ ] **API Documentation**: Tích hợp Swagger / OpenAPI với chú thích đầy đủ cho từng Endpoint.",
                FullContentMarkdown = @"# Hướng Dẫn Thực Hiện Đồ Án: Book Library RESTful API

Chào mừng bạn đến với đồ án thực chiến đầu tiên trong lộ trình trở thành **ASP.NET Core Backend Developer**! 

Trong dự án này, bạn sẽ đóng vai trò là một lập trình viên backend phụ trách thiết kế toàn bộ hệ thống API cho một ứng dụng quản lý thư viện sách trường học.

### 1. Kiến Trúc Khuyến Nghị (Project Architecture)
Bạn nên tổ chức solution theo cấu trúc phân tầng rõ ràng:
- `LibraryApi.Domain`: Chứa các Entities (`Book`, `Author`, `BorrowRecord`).
- `LibraryApi.Infrastructure`: Chứa `LibraryDbContext`, cấu hình EF Core Migrations và các Repositories.
- `LibraryApi.Application`: Chứa Interfaces, DTOs, Business Validators.
- `LibraryApi.Web`: ASP.NET Core Web API Controllers, cấu hình Swagger, Middleware.

### 2. Các Bước Nộp Bài
1. Tạo một repository mới trên GitHub (Public).
2. Viết mã nguồn dự án kèm tệp `README.md` mô tả cách chạy dự án, hình ảnh Swagger UI và hướng dẫn kết nối database.
3. Nhập đường dẫn GitHub repository vào form nộp bài bên cạnh và ghi chú tóm tắt kiến trúc bạn đã lựa chọn."
            },
            new()
            {
                Title = "Hệ Thống Đặt Hàng & Thanh Toán Mini với Clean Architecture & CQRS",
                Slug = "he-thong-dat-hang-mini-clean-architecture-cqrs",
                ShortDescription = "Áp dụng kiến trúc Clean Architecture (Domain-Driven Design), mẫu thiết kế CQRS với MediatR, FluentValidation, Unit Testing và xử lý giao dịch an toàn (ACID Transactions) trong ASP.NET Core.",
                TechStack = "ASP.NET Core 10, Clean Architecture, MediatR (CQRS), FluentValidation, EF Core, xUnit, Moq",
                Level = DifficultyLevel.Intermediate,
                EstimatedHours = 20,
                RewardXp = 250,
                OrderIndex = 2,
                GitHubTemplateUrl = "https://github.com/jasontaylordev/CleanArchitecture",
                CategoryId = catEf.Id,
                IsPublished = true,
                CreatedAt = DateTime.UtcNow.AddDays(-7),
                RequirementsMarkdown = @"### 🎯 Mục Tiêu Dự Án
Xây dựng module Đặt hàng (Ordering Module) chuẩn doanh nghiệp với Clean Architecture. Dự án tập trung vào tính phân tách trách nhiệm (Separation of Concerns), kiểm thử tự động (Unit Test) và kiến trúc mở rộng cao.

---

### 📋 Yêu Cầu Chức Năng (Functional Requirements)
1. **Quản lý Giỏ hàng & Sản phẩm**:
   - Kiểm tra tồn kho trước khi đặt hàng.
   - Tính toán tổng tiền, thuế VAT và mã giảm giá (Coupon).
2. **Quy trình Đặt hàng (Order Processing)**:
   - `CreateOrderCommand`: Tạo đơn hàng mới với trạng thái `Pending`.
   - `CancelOrderCommand`: Hủy đơn hàng và hoàn lại tồn kho nếu đơn chưa giao.
   - `GetOrderByIdQuery` & `GetOrdersByCustomerQuery`: Truy vấn đơn hàng tối ưu với `AsNoTracking`.
3. **Xử lý Sự kiện Nghiệp vụ (Domain Events)**:
   - Khi đơn hàng được tạo thành công: Phát sinh sự kiện `OrderCreatedDomainEvent` để gửi email thông báo và trừ kho.

---

### 🛡️ Tiêu Chuẩn Kỹ Thuật (Technical Rubrics & Clean Code)
- [ ] **Clean Architecture Layers**: Tách độc lập 4 tầng `Domain`, `Application`, `Infrastructure`, `WebApi`. Domain không phụ thuộc vào bất kỳ thư viện bên thứ 3 nào.
- [ ] **CQRS Pattern**: Tách biệt luồng Ghi (Command) và luồng Đọc (Query) sử dụng MediatR.
- [ ] **Validation Pipeline**: Tự động xác thực dữ liệu đầu vào qua MediatR Pipeline Behavior kết hợp FluentValidation.
- [ ] **Unit Tests**: Tối thiểu 5 Unit Test kiểm tra Domain Logic tính tiền và hủy đơn hàng với `xUnit` và `Moq` (Test coverage $\ge 70\%$).",
                FullContentMarkdown = @"# Hướng Dẫn Thực Hiện Đồ Án: Ordering System Clean Architecture

Đồ án này là bài kiểm tra toàn diện năng lực thiết kế phần mềm theo phong cách hiện đại của các tập đoàn công nghệ lớn: **Clean Architecture & Domain-Driven Design**.

### 1. Điểm Mấu Chốt Cần Đạt Được
- **Domain Centric**: Logic nghiệp vụ cốt lõi nằm hoàn toàn trong tầng Domain.
- **Fail-Fast**: Bắt mọi lỗi logic và dữ liệu đầu vào ngay tại Pipeline trước khi chạm tới Controller.
- **Unit Testing First**: Đảm bảo nghiệp vụ mua hàng và trừ tồn kho được bảo vệ bằng các bài kiểm thử tự động."
            },
            new()
            {
                Title = "Nền Tảng Đấu Giá Trực Tuyến Thời Gian Thực với ASP.NET Core & SignalR",
                Slug = "nen-tang-dau-gia-truc-tuyen-realtime-signalr",
                ShortDescription = "Xây dựng hệ thống đấu giá trực tiếp (Live Auction) đa người dùng: đếm ngược thời gian thực, đặt giá thầu tức thì với SignalR, đồng bộ trạng thái nhiều client và chống tranh chấp dữ liệu (Optimistic Concurrency Control).",
                TechStack = "ASP.NET Core 10, SignalR WebSocket, EF Core Concurrency Tokens, BackgroundService (Worker), Bootstrap 5",
                Level = DifficultyLevel.Advanced,
                EstimatedHours = 25,
                RewardXp = 350,
                OrderIndex = 3,
                GitHubTemplateUrl = "https://github.com/dotnet/aspnetcore",
                CategoryId = catOop.Id,
                IsPublished = true,
                CreatedAt = DateTime.UtcNow.AddDays(-3),
                RequirementsMarkdown = @"### 🎯 Mục Tiêu Dự Án
Xây dựng một sàn đấu giá trực tuyến hoạt động thời gian thực (Real-time). Hàng trăm người dùng có thể cùng theo dõi một phiên đấu giá, xem bước giá nhảy tức thì mà không cần tải lại trang, và hệ thống tự động chốt phiên khi hết thời gian.

---

### 📋 Yêu Cầu Chức Năng (Functional Requirements)
1. **Phòng Đấu Giá Trực Tiếp (Live Auction Room)**:
   - Kết nối SignalR Hub theo phòng `AuctionRoom_{id}`.
   - Đồng hồ đếm ngược thời gian phiên đấu giá đồng bộ chính xác tới từng giây giữa server và tất cả client.
2. **Đặt Giá Thầu Thời Gian Thực (Real-time Bidding)**:
   - Học viên nhập mức giá mới $\ge$ giá hiện tại + bước giá tối thiểu.
   - Phát sóng (Broadcast) giá mới kèm tên người trả giá cao nhất cho toàn bộ người xem trong phòng trong vòng < 100ms.
3. **Tự Động Kết Thúc Phiên (Background Worker Service)**:
   - Sử dụng `.NET BackgroundService` chạy ngầm định kỳ kiểm tra các phiên hết hạn, tự động đổi trạng thái `Ended`, ghi nhận người chiến thắng và gửi thông báo.

---

### 🛡️ Tiêu Chuẩn Kỹ Thuật (Technical Rubrics & Clean Code)
- [ ] **Concurrency Control**: Sử dụng `[Timestamp]` / `RowVersion` trong EF Core để xử lý xung đột khi 2 người cùng đặt giá tại cùng 1 phần nghìn giây.
- [ ] **SignalR Groups & Connection Management**: Quản lý join/leave group an toàn, hiển thị số lượng người đang xem trực tiếp.
- [ ] **Background Processing**: Tách biệt logic kiểm tra phiên đấu giá sang Hosted Service chạy nền độc lập với luồng Web request.
- [ ] **Resilience**: Tự động phục hồi kết nối SignalR (`withUrl().withAutomaticReconnect()`) khi mạng chập chờn.",
                FullContentMarkdown = @"# Hướng Dẫn Thực Hiện Đồ Án: Live Auction Real-time Platform

Đây là đồ án thực chiến cấp độ Nâng cao đòi hỏi sự kết hợp nhuần nhuyễn giữa kiến trúc Backend xử lý song song đa luồng, giao tiếp WebSocket thời gian thực và quản lý tranh chấp dữ liệu ngân hàng/tài chính."
            }
        };

        context.CapstoneProjects.AddRange(projects);
        await context.SaveChangesAsync();
    }

    private static async Task EnsureStudyPlannerTablesExistAsync(AppDbContext context)
    {
        var isSqlite = context.Database.IsSqlite();
        if (isSqlite)
        {
            await context.Database.ExecuteSqlRawAsync(@"
                CREATE TABLE IF NOT EXISTS [StudyPlans] (
                    [Id] INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    [UserId] TEXT NOT NULL,
                    [Title] TEXT NOT NULL,
                    [TrackType] INTEGER NOT NULL DEFAULT 2,
                    [FocusType] INTEGER NOT NULL DEFAULT 1,
                    [TargetMinutesPerDay] INTEGER NOT NULL DEFAULT 30,
                    [SelectedDaysOfWeek] TEXT NOT NULL DEFAULT '1,2,3,4,5',
                    [StartDate] TEXT NOT NULL,
                    [TargetEndDate] TEXT NOT NULL,
                    [IsActive] INTEGER NOT NULL DEFAULT 1,
                    [CreatedAt] TEXT NOT NULL,
                    [CompletedAt] TEXT NULL,
                    FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
                );

                CREATE INDEX IF NOT EXISTS [IX_StudyPlans_UserId] ON [StudyPlans] ([UserId]);
                CREATE INDEX IF NOT EXISTS [IX_StudyPlans_IsActive] ON [StudyPlans] ([IsActive]);

                CREATE TABLE IF NOT EXISTS [StudyPlanItems] (
                    [Id] INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    [StudyPlanId] INTEGER NOT NULL,
                    [LessonNumber] INTEGER NOT NULL,
                    [ScheduledDate] TEXT NOT NULL,
                    [IsCompleted] INTEGER NOT NULL DEFAULT 0,
                    [CompletedAt] TEXT NULL,
                    [Notes] TEXT NULL,
                    FOREIGN KEY ([StudyPlanId]) REFERENCES [StudyPlans] ([Id]) ON DELETE CASCADE
                );

                CREATE INDEX IF NOT EXISTS [IX_StudyPlanItems_StudyPlanId_LessonNumber] ON [StudyPlanItems] ([StudyPlanId], [LessonNumber]);
                CREATE INDEX IF NOT EXISTS [IX_StudyPlanItems_ScheduledDate] ON [StudyPlanItems] ([ScheduledDate]);
                CREATE INDEX IF NOT EXISTS [IX_StudyPlanItems_IsCompleted] ON [StudyPlanItems] ([IsCompleted]);
            ");
        }
        else if (context.Database.IsSqlServer())
        {
            await context.Database.ExecuteSqlRawAsync(@"
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'StudyPlans')
                BEGIN
                    CREATE TABLE [StudyPlans] (
                        [Id] int NOT NULL IDENTITY,
                        [UserId] nvarchar(450) NOT NULL,
                        [Title] nvarchar(200) NOT NULL,
                        [TrackType] int NOT NULL DEFAULT 2,
                        [FocusType] int NOT NULL DEFAULT 1,
                        [TargetMinutesPerDay] int NOT NULL DEFAULT 30,
                        [SelectedDaysOfWeek] nvarchar(100) NOT NULL DEFAULT '1,2,3,4,5',
                        [StartDate] datetime2 NOT NULL,
                        [TargetEndDate] datetime2 NOT NULL,
                        [IsActive] bit NOT NULL DEFAULT 1,
                        [CreatedAt] datetime2 NOT NULL,
                        [CompletedAt] datetime2 NULL,
                        CONSTRAINT [PK_StudyPlans] PRIMARY KEY ([Id]),
                        CONSTRAINT [FK_StudyPlans_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
                    );
                    CREATE INDEX [IX_StudyPlans_UserId] ON [StudyPlans] ([UserId]);
                    CREATE INDEX [IX_StudyPlans_IsActive] ON [StudyPlans] ([IsActive]);
                END;

                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'StudyPlanItems')
                BEGIN
                    CREATE TABLE [StudyPlanItems] (
                        [Id] int NOT NULL IDENTITY,
                        [StudyPlanId] int NOT NULL,
                        [LessonNumber] int NOT NULL,
                        [ScheduledDate] datetime2 NOT NULL,
                        [IsCompleted] bit NOT NULL DEFAULT 0,
                        [CompletedAt] datetime2 NULL,
                        [Notes] nvarchar(500) NULL,
                        CONSTRAINT [PK_StudyPlanItems] PRIMARY KEY ([Id]),
                        CONSTRAINT [FK_StudyPlanItems_StudyPlans_StudyPlanId] FOREIGN KEY ([StudyPlanId]) REFERENCES [StudyPlans] ([Id]) ON DELETE CASCADE
                    );
                    CREATE INDEX [IX_StudyPlanItems_StudyPlanId_LessonNumber] ON [StudyPlanItems] ([StudyPlanId], [LessonNumber]);
                    CREATE INDEX [IX_StudyPlanItems_ScheduledDate] ON [StudyPlanItems] ([ScheduledDate]);
                    CREATE INDEX [IX_StudyPlanItems_IsCompleted] ON [StudyPlanItems] ([IsCompleted]);
                END;
            ");
        }
    }

    private static async Task EnsureDeveloperProfileTableExistAsync(AppDbContext context)
    {
        var isSqlite = context.Database.IsSqlite();
        if (isSqlite)
        {
            await context.Database.ExecuteSqlRawAsync(@"
                CREATE TABLE IF NOT EXISTS [DeveloperProfiles] (
                    [Id] INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    [UserId] TEXT NOT NULL,
                    [Headline] TEXT NULL,
                    [GithubUrl] TEXT NULL,
                    [LinkedinUrl] TEXT NULL,
                    [WebsiteUrl] TEXT NULL,
                    [Location] TEXT NULL,
                    [SkillsCsv] TEXT NULL,
                    [CustomBio] TEXT NULL,
                    [IsPublic] INTEGER NOT NULL DEFAULT 1,
                    [ShowEmail] INTEGER NOT NULL DEFAULT 1,
                    [UpdatedAt] TEXT NOT NULL,
                    FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
                );
                CREATE UNIQUE INDEX IF NOT EXISTS [IX_DeveloperProfiles_UserId] ON [DeveloperProfiles] ([UserId]);
            ");
        }
        else if (context.Database.IsSqlServer())
        {
            await context.Database.ExecuteSqlRawAsync(@"
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'DeveloperProfiles')
                BEGIN
                    CREATE TABLE [DeveloperProfiles] (
                        [Id] int NOT NULL IDENTITY,
                        [UserId] nvarchar(450) NOT NULL,
                        [Headline] nvarchar(200) NULL,
                        [GithubUrl] nvarchar(300) NULL,
                        [LinkedinUrl] nvarchar(300) NULL,
                        [WebsiteUrl] nvarchar(300) NULL,
                        [Location] nvarchar(150) NULL,
                        [SkillsCsv] nvarchar(500) NULL,
                        [CustomBio] nvarchar(1000) NULL,
                        [IsPublic] bit NOT NULL DEFAULT 1,
                        [ShowEmail] bit NOT NULL DEFAULT 1,
                        [UpdatedAt] datetime2 NOT NULL,
                        CONSTRAINT [PK_DeveloperProfiles] PRIMARY KEY ([Id]),
                        CONSTRAINT [FK_DeveloperProfiles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
                    );
                    CREATE UNIQUE INDEX [IX_DeveloperProfiles_UserId] ON [DeveloperProfiles] ([UserId]);
                END;
            ");
        }
    }

    private static async Task EnsureAiChatHistoryTablesExistAsync(AppDbContext context)
    {
        var isSqlite = context.Database.IsSqlite();
        var isSqlServer = context.Database.IsSqlServer();

        if (isSqlite)
        {
            await context.Database.ExecuteSqlRawAsync(@"
                CREATE TABLE IF NOT EXISTS [AiConversations] (
                    [Id] TEXT NOT NULL PRIMARY KEY,
                    [UserId] TEXT NOT NULL,
                    [Title] TEXT NOT NULL,
                    [IsPinned] INTEGER NOT NULL DEFAULT 0,
                    [IsArchived] INTEGER NOT NULL DEFAULT 0,
                    [CreatedAt] TEXT NOT NULL,
                    [UpdatedAt] TEXT NOT NULL,
                    FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
                );
                CREATE INDEX IF NOT EXISTS [IX_AiConversations_UserId] ON [AiConversations] ([UserId]);

                CREATE TABLE IF NOT EXISTS [AiChatMessages] (
                    [Id] INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    [ConversationId] TEXT NOT NULL,
                    [Role] TEXT NOT NULL,
                    [Content] TEXT NOT NULL,
                    [CodeSnippet] TEXT NULL,
                    [SuggestedFollowUpsJson] TEXT NULL,
                    [ModelUsed] TEXT NULL,
                    [CreatedAt] TEXT NOT NULL,
                    FOREIGN KEY ([ConversationId]) REFERENCES [AiConversations] ([Id]) ON DELETE CASCADE
                );
                CREATE INDEX IF NOT EXISTS [IX_AiChatMessages_ConversationId] ON [AiChatMessages] ([ConversationId]);
            ");
        }
        else if (isSqlServer)
        {
            await context.Database.ExecuteSqlRawAsync(@"
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AiConversations')
                BEGIN
                    CREATE TABLE [AiConversations] (
                        [Id] uniqueidentifier NOT NULL PRIMARY KEY,
                        [UserId] nvarchar(450) NOT NULL,
                        [Title] nvarchar(200) NOT NULL,
                        [IsPinned] bit NOT NULL DEFAULT 0,
                        [IsArchived] bit NOT NULL DEFAULT 0,
                        [CreatedAt] datetime2 NOT NULL,
                        [UpdatedAt] datetime2 NOT NULL,
                        CONSTRAINT [FK_AiConversations_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
                    );
                    CREATE INDEX [IX_AiConversations_UserId] ON [AiConversations] ([UserId]);
                END;

                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AiChatMessages')
                BEGIN
                    CREATE TABLE [AiChatMessages] (
                        [Id] bigint NOT NULL IDENTITY PRIMARY KEY,
                        [ConversationId] uniqueidentifier NOT NULL,
                        [Role] nvarchar(20) NOT NULL,
                        [Content] nvarchar(max) NOT NULL,
                        [CodeSnippet] nvarchar(max) NULL,
                        [SuggestedFollowUpsJson] nvarchar(max) NULL,
                        [ModelUsed] nvarchar(50) NULL,
                        [CreatedAt] datetime2 NOT NULL,
                        CONSTRAINT [FK_AiChatMessages_AiConversations_ConversationId] FOREIGN KEY ([ConversationId]) REFERENCES [AiConversations] ([Id]) ON DELETE CASCADE
                    );
                    CREATE INDEX [IX_AiChatMessages_ConversationId] ON [AiChatMessages] ([ConversationId]);
                END;

                -- Ensure NVARCHAR Unicode support if table existed prior to Unicode migration
                IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('AiConversations') AND name = 'Title' AND system_type_id = 167)
                BEGIN
                    ALTER TABLE [AiConversations] ALTER COLUMN [Title] nvarchar(200) NOT NULL;
                END;
                IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('AiChatMessages') AND name = 'Content' AND system_type_id = 167)
                BEGIN
                    ALTER TABLE [AiChatMessages] ALTER COLUMN [Content] nvarchar(max) NOT NULL;
                END;
                IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('AiChatMessages') AND name = 'CodeSnippet' AND system_type_id = 167)
                BEGIN
                    ALTER TABLE [AiChatMessages] ALTER COLUMN [CodeSnippet] nvarchar(max) NULL;
                END;
            ");
        }
        else
        {
            // PostgreSQL
            await context.Database.ExecuteSqlRawAsync(@"
                CREATE TABLE IF NOT EXISTS ""AiConversations"" (
                    ""Id"" uuid NOT NULL PRIMARY KEY,
                    ""UserId"" text NOT NULL,
                    ""Title"" varchar(200) NOT NULL,
                    ""IsPinned"" boolean NOT NULL DEFAULT FALSE,
                    ""IsArchived"" boolean NOT NULL DEFAULT FALSE,
                    ""CreatedAt"" timestamp with time zone NOT NULL,
                    ""UpdatedAt"" timestamp with time zone NOT NULL,
                    CONSTRAINT ""FK_AiConversations_AspNetUsers_UserId"" FOREIGN KEY (""UserId"") REFERENCES ""AspNetUsers"" (""Id"") ON DELETE CASCADE
                );
                CREATE INDEX IF NOT EXISTS ""IX_AiConversations_UserId"" ON ""AiConversations"" (""UserId"");

                CREATE TABLE IF NOT EXISTS ""AiChatMessages"" (
                    ""Id"" bigserial NOT NULL PRIMARY KEY,
                    ""ConversationId"" uuid NOT NULL,
                    ""Role"" varchar(20) NOT NULL,
                    ""Content"" text NOT NULL,
                    ""CodeSnippet"" text NULL,
                    ""SuggestedFollowUpsJson"" text NULL,
                    ""ModelUsed"" varchar(50) NULL,
                    ""CreatedAt"" timestamp with time zone NOT NULL,
                    CONSTRAINT ""FK_AiChatMessages_AiConversations_ConversationId"" FOREIGN KEY (""ConversationId"") REFERENCES ""AiConversations"" (""Id"") ON DELETE CASCADE
                );
                CREATE INDEX IF NOT EXISTS ""IX_AiChatMessages_ConversationId"" ON ""AiChatMessages"" (""ConversationId"");
            ");
        }
    }

    private static async Task EnsureCodingArenaTablesExistAsync(AppDbContext context)
    {
        var isSqlite = context.Database.IsSqlite();
        var isSqlServer = context.Database.IsSqlServer();

        if (isSqlite)
        {
            await context.Database.ExecuteSqlRawAsync(@"
                CREATE TABLE IF NOT EXISTS [ArenaRooms] (
                    [Id] INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    [RoomCode] TEXT NOT NULL UNIQUE,
                    [TitleVi] TEXT NOT NULL,
                    [TitleEn] TEXT NOT NULL,
                    [DescriptionVi] TEXT NOT NULL,
                    [DescriptionEn] TEXT NOT NULL,
                    [Difficulty] TEXT NOT NULL,
                    [StarterCode] TEXT NOT NULL,
                    [ExpectedOutput] TEXT NOT NULL,
                    [RewardXp] INTEGER NOT NULL DEFAULT 120,
                    [TimeLimitSeconds] INTEGER NOT NULL DEFAULT 300,
                    [Status] TEXT NOT NULL DEFAULT 'Open',
                    [WinnerName] TEXT NULL,
                    [StartedAtUtc] TEXT NULL,
                    [CompletedAtUtc] TEXT NULL,
                    [CreatedAtUtc] TEXT NOT NULL,
                    [UpdatedAtUtc] TEXT NOT NULL
                );
                CREATE UNIQUE INDEX IF NOT EXISTS [IX_ArenaRooms_RoomCode] ON [ArenaRooms] ([RoomCode]);

                CREATE TABLE IF NOT EXISTS [ArenaPlayerRatings] (
                    [Id] INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    [PlayerName] TEXT NOT NULL UNIQUE,
                    [EloRating] INTEGER NOT NULL DEFAULT 1200,
                    [MatchesPlayed] INTEGER NOT NULL DEFAULT 0,
                    [Wins] INTEGER NOT NULL DEFAULT 0,
                    [Losses] INTEGER NOT NULL DEFAULT 0,
                    [BestExecutionTimeMs] INTEGER NULL,
                    [TotalXpEarned] INTEGER NOT NULL DEFAULT 0,
                    [UpdatedAtUtc] TEXT NOT NULL
                );
                CREATE UNIQUE INDEX IF NOT EXISTS [IX_ArenaPlayerRatings_PlayerName] ON [ArenaPlayerRatings] ([PlayerName]);

                CREATE TABLE IF NOT EXISTS [ArenaMatchRecords] (
                    [Id] INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    [ArenaRoomId] INTEGER NOT NULL,
                    [RoomCode] TEXT NOT NULL,
                    [PlayerName] TEXT NOT NULL,
                    [IsSuccess] INTEGER NOT NULL DEFAULT 0,
                    [IsCorrectOutput] INTEGER NOT NULL DEFAULT 0,
                    [IsWinner] INTEGER NOT NULL DEFAULT 0,
                    [ExecutionTimeMs] INTEGER NOT NULL DEFAULT 0,
                    [EloDelta] INTEGER NOT NULL DEFAULT 0,
                    [NewEloRating] INTEGER NOT NULL DEFAULT 1200,
                    [AwardedXp] INTEGER NOT NULL DEFAULT 0,
                    [SubmittedAtUtc] TEXT NOT NULL,
                    FOREIGN KEY ([ArenaRoomId]) REFERENCES [ArenaRooms] ([Id]) ON DELETE CASCADE
                );
                CREATE INDEX IF NOT EXISTS [IX_ArenaMatchRecords_RoomCode] ON [ArenaMatchRecords] ([RoomCode]);
                CREATE INDEX IF NOT EXISTS [IX_ArenaMatchRecords_SubmittedAtUtc] ON [ArenaMatchRecords] ([SubmittedAtUtc]);
            ");
        }
        else if (!isSqlServer)
        {
            // PostgreSQL
            await context.Database.ExecuteSqlRawAsync(@"
                CREATE TABLE IF NOT EXISTS ""ArenaRooms"" (
                    ""Id"" serial NOT NULL PRIMARY KEY,
                    ""RoomCode"" varchar(40) NOT NULL UNIQUE,
                    ""TitleVi"" varchar(200) NOT NULL,
                    ""TitleEn"" varchar(200) NOT NULL,
                    ""DescriptionVi"" text NOT NULL,
                    ""DescriptionEn"" text NOT NULL,
                    ""Difficulty"" varchar(40) NOT NULL,
                    ""StarterCode"" text NOT NULL,
                    ""ExpectedOutput"" text NOT NULL,
                    ""RewardXp"" integer NOT NULL DEFAULT 120,
                    ""TimeLimitSeconds"" integer NOT NULL DEFAULT 300,
                    ""Status"" varchar(40) NOT NULL DEFAULT 'Open',
                    ""WinnerName"" varchar(120) NULL,
                    ""StartedAtUtc"" timestamp with time zone NULL,
                    ""CompletedAtUtc"" timestamp with time zone NULL,
                    ""CreatedAtUtc"" timestamp with time zone NOT NULL,
                    ""UpdatedAtUtc"" timestamp with time zone NOT NULL
                );
                CREATE UNIQUE INDEX IF NOT EXISTS ""IX_ArenaRooms_RoomCode"" ON ""ArenaRooms"" (""RoomCode"");

                CREATE TABLE IF NOT EXISTS ""ArenaPlayerRatings"" (
                    ""Id"" serial NOT NULL PRIMARY KEY,
                    ""PlayerName"" varchar(120) NOT NULL UNIQUE,
                    ""EloRating"" integer NOT NULL DEFAULT 1200,
                    ""MatchesPlayed"" integer NOT NULL DEFAULT 0,
                    ""Wins"" integer NOT NULL DEFAULT 0,
                    ""Losses"" integer NOT NULL DEFAULT 0,
                    ""BestExecutionTimeMs"" bigint NULL,
                    ""TotalXpEarned"" integer NOT NULL DEFAULT 0,
                    ""UpdatedAtUtc"" timestamp with time zone NOT NULL
                );
                CREATE UNIQUE INDEX IF NOT EXISTS ""IX_ArenaPlayerRatings_PlayerName"" ON ""ArenaPlayerRatings"" (""PlayerName"");

                CREATE TABLE IF NOT EXISTS ""ArenaMatchRecords"" (
                    ""Id"" bigserial NOT NULL PRIMARY KEY,
                    ""ArenaRoomId"" integer NOT NULL,
                    ""RoomCode"" varchar(40) NOT NULL,
                    ""PlayerName"" varchar(120) NOT NULL,
                    ""IsSuccess"" boolean NOT NULL DEFAULT FALSE,
                    ""IsCorrectOutput"" boolean NOT NULL DEFAULT FALSE,
                    ""IsWinner"" boolean NOT NULL DEFAULT FALSE,
                    ""ExecutionTimeMs"" bigint NOT NULL DEFAULT 0,
                    ""EloDelta"" integer NOT NULL DEFAULT 0,
                    ""NewEloRating"" integer NOT NULL DEFAULT 1200,
                    ""AwardedXp"" integer NOT NULL DEFAULT 0,
                    ""SubmittedAtUtc"" timestamp with time zone NOT NULL,
                    CONSTRAINT ""FK_ArenaMatchRecords_ArenaRooms_ArenaRoomId"" FOREIGN KEY (""ArenaRoomId"") REFERENCES ""ArenaRooms"" (""Id"") ON DELETE CASCADE
                );
                CREATE INDEX IF NOT EXISTS ""IX_ArenaMatchRecords_RoomCode"" ON ""ArenaMatchRecords"" (""RoomCode"");
                CREATE INDEX IF NOT EXISTS ""IX_ArenaMatchRecords_SubmittedAtUtc"" ON ""ArenaMatchRecords"" (""SubmittedAtUtc"");
            ");
        }
    }

    private static async Task EnsureKnowledgeEmbeddingsTableExistAsync(AppDbContext context)
    {
        var isSqlite = context.Database.IsSqlite();
        var isSqlServer = context.Database.IsSqlServer();

        if (isSqlite)
        {
            await context.Database.ExecuteSqlRawAsync(@"
                CREATE TABLE IF NOT EXISTS [KnowledgeEmbeddings] (
                    [Id] INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    [DocumentKey] TEXT NOT NULL UNIQUE,
                    [SourceType] TEXT NOT NULL,
                    [TitleVi] TEXT NOT NULL,
                    [TitleEn] TEXT NOT NULL,
                    [SummaryVi] TEXT NOT NULL,
                    [SummaryEn] TEXT NOT NULL,
                    [UrlVi] TEXT NOT NULL,
                    [UrlEn] TEXT NOT NULL,
                    [ContentHash] TEXT NOT NULL,
                    [EmbeddingModel] TEXT NOT NULL,
                    [Dimensions] INTEGER NOT NULL DEFAULT 768,
                    [VectorJson] TEXT NOT NULL,
                    [UpdatedAtUtc] TEXT NOT NULL
                );
                CREATE UNIQUE INDEX IF NOT EXISTS [IX_KnowledgeEmbeddings_DocumentKey] ON [KnowledgeEmbeddings] ([DocumentKey]);
                CREATE INDEX IF NOT EXISTS [IX_KnowledgeEmbeddings_SourceType] ON [KnowledgeEmbeddings] ([SourceType]);
            ");
        }
        else if (!isSqlServer)
        {
            await context.Database.ExecuteSqlRawAsync(@"
                CREATE TABLE IF NOT EXISTS ""KnowledgeEmbeddings"" (
                    ""Id"" serial NOT NULL PRIMARY KEY,
                    ""DocumentKey"" varchar(160) NOT NULL UNIQUE,
                    ""SourceType"" varchar(40) NOT NULL,
                    ""TitleVi"" text NOT NULL,
                    ""TitleEn"" text NOT NULL,
                    ""SummaryVi"" text NOT NULL,
                    ""SummaryEn"" text NOT NULL,
                    ""UrlVi"" text NOT NULL,
                    ""UrlEn"" text NOT NULL,
                    ""ContentHash"" varchar(64) NOT NULL,
                    ""EmbeddingModel"" varchar(80) NOT NULL,
                    ""Dimensions"" integer NOT NULL DEFAULT 768,
                    ""VectorJson"" text NOT NULL,
                    ""UpdatedAtUtc"" timestamp with time zone NOT NULL
                );
                CREATE UNIQUE INDEX IF NOT EXISTS ""IX_KnowledgeEmbeddings_DocumentKey"" ON ""KnowledgeEmbeddings"" (""DocumentKey"");
                CREATE INDEX IF NOT EXISTS ""IX_KnowledgeEmbeddings_SourceType"" ON ""KnowledgeEmbeddings"" (""SourceType"");
            ");

            // Enable pgvector extension & HNSW cosine vector(768) column when pgvector image is running
            try
            {
                await context.Database.ExecuteSqlRawAsync(@"
                    CREATE EXTENSION IF NOT EXISTS vector;
                    ALTER TABLE ""KnowledgeEmbeddings"" ADD COLUMN IF NOT EXISTS ""EmbeddingVector"" vector(768);
                    CREATE INDEX IF NOT EXISTS ""IX_KnowledgeEmbeddings_EmbeddingVector"" ON ""KnowledgeEmbeddings"" USING hnsw (""EmbeddingVector"" vector_cosine_ops);
                ");
            }
            catch
            {
                // Standard PostgreSQL without pgvector extension falls back cleanly to VectorJson similarity
            }
        }
    }
}