-- ============================================================================
-- James Thew Culinary Platform — Comprehensive Multi-Database Demo Seed Script
-- Idempotent: safe to re-run to refresh/restore clean demo data across all
-- microservices (Identity, Catalog, Contest, Community, Billing, Payment, Notification).
-- ============================================================================
SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;

-- ============================================================================
-- 1. IDENTITY DB (JamesThewDb) — Clean E2E test users & keep demo members active
-- ============================================================================
USE JamesThewDb;
GO

-- Remove temporary E2E test users and their refresh tokens
DELETE rt
FROM RefreshTokens rt
INNER JOIN Users u ON rt.UserId = u.UserId
WHERE u.Username LIKE 'e2e_%';

DELETE FROM Users
WHERE Username LIKE 'e2e_%';

-- Ensure core demo members have active subscriptions and polished avatars
UPDATE Users
SET SubscriptionPlan = 'MONTHLY',
    SubscriptionAmount = 10.00,
    SubscriptionStart = DATEADD(day, -5, SYSUTCDATETIME()),
    SubscriptionEnd = DATEADD(day, 25, SYSUTCDATETIME()),
    AvatarUrl = COALESCE(AvatarUrl, 'https://images.unsplash.com/photo-1534528741775-53994a69daeb?auto=format&fit=crop&w=400&q=80'),
    IsEmailVerified = 1
WHERE Email = 'sophia@culinaryart.com';

UPDATE Users
SET SubscriptionPlan = 'ANNUAL',
    SubscriptionAmount = 100.00,
    SubscriptionStart = DATEADD(day, -30, SYSUTCDATETIME()),
    SubscriptionEnd = DATEADD(day, 335, SYSUTCDATETIME()),
    AvatarUrl = COALESCE(AvatarUrl, 'https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?auto=format&fit=crop&w=400&q=80'),
    IsEmailVerified = 1
WHERE Email = 'marcus@greenkitchen.org';

UPDATE Users
SET SubscriptionPlan = 'ANNUAL',
    SubscriptionAmount = 100.00,
    SubscriptionStart = DATEADD(day, -45, SYSUTCDATETIME()),
    SubscriptionEnd = DATEADD(day, 320, SYSUTCDATETIME()),
    AvatarUrl = COALESCE(AvatarUrl, 'https://images.unsplash.com/photo-1544005313-94ddf0286df2?auto=format&fit=crop&w=400&q=80'),
    IsEmailVerified = 1
WHERE Email = 'elena@gourmetjourney.net';
GO

-- ============================================================================
-- 2. CATALOG DB (JamesThewCatalogDb) — Recipes, Tips, Entitlements
-- ============================================================================
USE JamesThewCatalogDb;
GO

-- Remove E2E test artifacts
DELETE FROM Recipes WHERE Title LIKE 'Salmon Saffron Atelier %';
DELETE FROM Tips WHERE Title LIKE 'Crispy Salmon Skin Secret %';
DELETE FROM UserEntitlementProjections
WHERE UserId NOT IN (SELECT UserId FROM JamesThewDb.dbo.Users);

-- Sync UserEntitlementProjections for all active members
MERGE UserEntitlementProjections AS target
USING (
    SELECT UserId,
           COALESCE(SubscriptionPlan, 'MONTHLY') AS PlanType,
           CASE WHEN SubscriptionEnd IS NOT NULL AND SubscriptionEnd > SYSUTCDATETIME() THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS IsActive,
           COALESCE(SubscriptionEnd, DATEADD(day, 30, SYSUTCDATETIME())) AS EndDateUtc
    FROM JamesThewDb.dbo.Users
    WHERE Role = 'MEMBER'
) AS src
ON target.UserId = src.UserId
WHEN MATCHED THEN
    UPDATE SET PlanType = src.PlanType, IsActive = src.IsActive, EndDateUtc = src.EndDateUtc, UpdatedAtUtc = SYSUTCDATETIME()
WHEN NOT MATCHED THEN
    INSERT (UserId, PlanType, IsActive, EndDateUtc, UpdatedAtUtc)
    VALUES (src.UserId, src.PlanType, src.IsActive, src.EndDateUtc, SYSUTCDATETIME());

DECLARE @AdminId INT = COALESCE((SELECT TOP 1 UserId FROM JamesThewDb.dbo.Users WHERE Role = 'ADMIN'), 1);
DECLARE @SophiaId INT = COALESCE((SELECT TOP 1 UserId FROM JamesThewDb.dbo.Users WHERE Email = 'sophia@culinaryart.com'), @AdminId);
DECLARE @MarcusId INT = COALESCE((SELECT TOP 1 UserId FROM JamesThewDb.dbo.Users WHERE Email = 'marcus@greenkitchen.org'), @AdminId);
DECLARE @ElenaId INT = COALESCE((SELECT TOP 1 UserId FROM JamesThewDb.dbo.Users WHERE Email = 'elena@gourmetjourney.net'), @AdminId);
DECLARE @MarcoId INT = COALESCE((SELECT TOP 1 UserId FROM JamesThewDb.dbo.Users WHERE Email = 'marco@jamesthew.com'), @AdminId);

DECLARE @JuicesId INT = (SELECT TOP 1 CategoryId FROM Categories WHERE CategoryName = 'Juices');
DECLARE @VegetarianId INT = (SELECT TOP 1 CategoryId FROM Categories WHERE CategoryName = 'Vegetarian');
DECLARE @NonVegetarianId INT = (SELECT TOP 1 CategoryId FROM Categories WHERE CategoryName = 'Non-Vegetarian');
DECLARE @ItalianId INT = (SELECT TOP 1 CategoryId FROM Categories WHERE CategoryName = 'Italian');

-- Additional Demo Recipes: rich mix of VIDEO, TALKSHOW, LIVESHOW, ARTICLE & Member-authored dishes
IF NOT EXISTS (SELECT 1 FROM Recipes WHERE Title = N'Chef James Live Atelier: Seared Hokkaido Scallops & Champagne Beurre Blanc')
BEGIN
    INSERT INTO Recipes (AuthorId, AuthorName, CategoryId, Title, Ingredients, CookingProcedure, ImageUrl, IsFree, ContentType, VideoUrl, ThumbnailUrl, ShareCount, FeedbackCount, CreatedAt)
    VALUES (@AdminId, N'James Thew', @NonVegetarianId,
        N'Chef James Live Atelier: Seared Hokkaido Scallops & Champagne Beurre Blanc',
        N'8 Dry-Packed Hokkaido Scallops (U-10)
120ml Brut Champagne
2 Banana Shallots (finely minced)
150g Cold Cultured French Butter (cubed)
15g Oscietra Caviar (optional garnish)
Micro Chervil & Fleur de Sel',
        N'1. Pat scallops completely dry on linen towels for 20 minutes; moisture is the enemy of a golden caramel crust.
2. Reduce Champagne and minced shallots over gentle heat until only 2 tablespoons of syrupy reduction remain.
3. Off-heat, whisk in cold butter cubes gradually to form a glossy, stable Champagne Beurre Blanc.
4. Sear scallops in clarified butter over high heat for 90 seconds per side until mahogany crust forms while centers remain translucent.
5. Pool warm beurre blanc onto heated porcelain plates, set scallops on top, and crown with caviar and chervil.',
        N'https://images.unsplash.com/photo-1559737558-2f5a35f4523b?auto=format&fit=crop&w=1200&q=80',
        1, N'LIVESHOW', N'https://www.youtube.com/watch?v=UHikt76MUOw',
        N'https://images.unsplash.com/photo-1559737558-2f5a35f4523b?auto=format&fit=crop&w=600&q=80',
        89, 0, DATEADD(day, -2, SYSUTCDATETIME()));
END;

IF NOT EXISTS (SELECT 1 FROM Recipes WHERE Title = N'Fireside Culinary Talkshow: The Philosophy of Cold-Pressed Botanicals')
BEGIN
    INSERT INTO Recipes (AuthorId, AuthorName, CategoryId, Title, Ingredients, CookingProcedure, ImageUrl, IsFree, ContentType, VideoUrl, ThumbnailUrl, ShareCount, FeedbackCount, CreatedAt)
    VALUES (@AdminId, N'James Thew', @JuicesId,
        N'Fireside Culinary Talkshow: The Philosophy of Cold-Pressed Botanicals',
        N'3 Ruby Grapefruits (peeled)
1 Bulb Fresh Fennel (with fronds)
25g Fresh Galangal Root
10g Hibiscus Petals (cold-steeped)
1 tbsp Raw Acacia Honey',
        N'1. Cold-steep dried hibiscus petals in filtered water overnight for a jewel-red infusion without bitter tannins.
2. Masticate ruby grapefruit segments, crisp fennel bulb, and galangal at 40 RPM.
3. Blend botanical juice with chilled hibiscus infusion and delicate acacia honey.
4. Strain through silk chinois and serve in chilled coupe glasses garnished with feathery fennel fronds.',
        N'https://images.unsplash.com/photo-1546173159-315724a31696?auto=format&fit=crop&w=1200&q=80',
        1, N'TALKSHOW', N'https://www.youtube.com/watch?v=VI6EBGyStf0',
        N'https://images.unsplash.com/photo-1546173159-315724a31696?auto=format&fit=crop&w=600&q=80',
        54, 0, DATEADD(day, -3, SYSUTCDATETIME()));
END;

IF NOT EXISTS (SELECT 1 FROM Recipes WHERE Title = N'Weekend Liveshow: Hand-Rolled Ricotta Gnudi with Sage Brown Butter')
BEGIN
    INSERT INTO Recipes (AuthorId, AuthorName, CategoryId, Title, Ingredients, CookingProcedure, ImageUrl, IsFree, ContentType, VideoUrl, ThumbnailUrl, ShareCount, FeedbackCount, CreatedAt)
    VALUES (@MarcoId, N'Chef Marco Rossi', @ItalianId,
        N'Weekend Liveshow: Hand-Rolled Ricotta Gnudi with Sage Brown Butter',
        N'500g Sheep Milk Ricotta (drained 24 hours)
120g Parmigiano Reggiano (finely grated)
2 Organic Egg Yolks
200g Fine Semolina Flour (for coating)
80g Unsalted Butter
16 Fresh Sage Leaves
Freshly Grated Nutmeg',
        N'1. Fold drained ricotta with Parmigiano, egg yolks, nutmeg, and sea salt until smooth.
2. Roll into delicate walnut-sized pillows and nestle in a tray of semolina flour overnight to form a whisper-thin skin.
3. Poach gently in barely simmering salted water for 3 minutes until gnudi float gracefully to the surface.
4. Brown butter in a copper pan with sage leaves until nutty and amber; toss gnudi with a splash of poaching water and serve immediately.',
        N'https://images.unsplash.com/photo-1473093295043-cdd812d0e601?auto=format&fit=crop&w=1200&q=80',
        0, N'LIVESHOW', N'https://www.youtube.com/watch?v=a5L7jQoX7fA',
        N'https://images.unsplash.com/photo-1473093295043-cdd812d0e601?auto=format&fit=crop&w=600&q=80',
        76, 0, DATEADD(day, -4, SYSUTCDATETIME()));
END;

IF NOT EXISTS (SELECT 1 FROM Recipes WHERE Title = N'Sophia''s Caramelized Shallot & Wild Thyme Tarte Tatin')
BEGIN
    INSERT INTO Recipes (AuthorId, AuthorName, CategoryId, Title, Ingredients, CookingProcedure, ImageUrl, IsFree, ContentType, VideoUrl, ThumbnailUrl, ShareCount, FeedbackCount, CreatedAt)
    VALUES (@SophiaId, N'Sophia Laurent', @VegetarianId,
        N'Sophia''s Caramelized Shallot & Wild Thyme Tarte Tatin',
        N'500g Baby Banana Shallots (peeled whole)
1 Sheet All-Butter Puff Pastry
60g Muscovado Sugar
40ml Aged Sherry Vinegar
50g Cultured Butter
Fresh Thyme Sprigs & Crumbled Chèvre',
        N'1. Caramelize butter and muscovado sugar in an ovenproof tatin skillet; deglaze with aged sherry vinegar.
2. Pack peeled shallots snugly cut-side up with fresh thyme sprigs and braise gently for 15 minutes.
3. Drape puff pastry over the skillet, tuck edges neatly inside the rim, and pierce twice for steam.
4. Bake at 200°C for 28 minutes until deep golden; rest 5 minutes, invert onto a serving platter, and finish with crumbled chèvre.',
        N'https://images.unsplash.com/photo-1519708227418-c8fd9a32b7a2?auto=format&fit=crop&w=1200&q=80',
        1, N'ARTICLE', NULL,
        N'https://images.unsplash.com/photo-1519708227418-c8fd9a32b7a2?auto=format&fit=crop&w=600&q=80',
        41, 0, DATEADD(day, -5, SYSUTCDATETIME()));
END;

IF NOT EXISTS (SELECT 1 FROM Recipes WHERE Title = N'Marcus''s Charred Broccolini, Miso Tahini & Crispy Quinoa Bowl')
BEGIN
    INSERT INTO Recipes (AuthorId, AuthorName, CategoryId, Title, Ingredients, CookingProcedure, ImageUrl, IsFree, ContentType, VideoUrl, ThumbnailUrl, ShareCount, FeedbackCount, CreatedAt)
    VALUES (@MarcusId, N'Marcus Chen', @VegetarianId,
        N'Marcus''s Charred Broccolini, Miso Tahini & Crispy Quinoa Bowl',
        N'300g Tenderstem Broccolini
120g Tri-Color Quinoa (cooked and dried)
3 tbsp Roasted White Sesame Tahini
1 tbsp Shiro (White) Miso Paste
1 Yuzu or Meyer Lemon (juiced)
2 tbsp Extra Virgin Olive Oil
Toasted Black Sesame & Chili Threads',
        N'1. Toss cooked quinoa with olive oil and bake at 200°C for 18 minutes until nutty and crackling crisp.
2. Whisk tahini, white miso, yuzu juice, and warm water until velvety and pourable.
3. Blister broccolini in a smoking cast-iron pan for 3 minutes until stems are tender-crisp and florets lightly charred.
4. Swirl miso tahini across shallow stoneware bowls, pile charred broccolini high, and shower with crispy quinoa and sesame.',
        N'https://images.unsplash.com/photo-1512621776951-a57141f2eefd?auto=format&fit=crop&w=1200&q=80',
        0, N'VIDEO', N'https://www.youtube.com/watch?v=54qrYulKPsE',
        N'https://images.unsplash.com/photo-1512621776951-a57141f2eefd?auto=format&fit=crop&w=600&q=80',
        63, 0, DATEADD(day, -6, SYSUTCDATETIME()));
END;

IF NOT EXISTS (SELECT 1 FROM Recipes WHERE Title = N'Elena''s Amalfi Lemon & Pistachio Bronte Gelato Semifreddo')
BEGIN
    INSERT INTO Recipes (AuthorId, AuthorName, CategoryId, Title, Ingredients, CookingProcedure, ImageUrl, IsFree, ContentType, VideoUrl, ThumbnailUrl, ShareCount, FeedbackCount, CreatedAt)
    VALUES (@ElenaId, N'Elena Rostova', @ItalianId,
        N'Elena''s Amalfi Lemon & Pistachio Bronte Gelato Semifreddo',
        N'400ml Chilled Heavy Whipping Cream
4 Organic Egg Yolks
100g Caster Sugar
Zest & Juice of 3 Amalfi Lemons
90g Roasted Bronte Pistachios (roughly chopped)
2 tbsp Limoncello',
        N'1. Whip egg yolks, sugar, lemon zest, and limoncello over a gentle bain-marie until thick pale ribbons form.
2. Whip chilled cream to soft peaks and fold carefully into cooled lemon sabayon along with two-thirds of the pistachios.
3. Pour into a parchment-lined terrine mold and freeze for at least 6 hours.
4. Unmold onto a chilled marble slab, garnish with remaining pistachios and candied lemon ribbons before slicing.',
        N'https://images.unsplash.com/photo-1488477181946-6428a0291777?auto=format&fit=crop&w=1200&q=80',
        0, N'ARTICLE', NULL,
        N'https://images.unsplash.com/photo-1488477181946-6428a0291777?auto=format&fit=crop&w=600&q=80',
        52, 0, DATEADD(day, -7, SYSUTCDATETIME()));
END;

-- Additional Demo Culinary Tips (Free + Members-Only, with VideoUrl & Member authors)
IF NOT EXISTS (SELECT 1 FROM Tips WHERE Title = N'Dry-Brining Proteins Overnight for Glass-Crisp Skin')
BEGIN
    INSERT INTO Tips (AuthorId, AuthorName, Title, Content, IsFree, VideoUrl, CreatedAt)
    VALUES (@AdminId, N'James Thew',
        N'Dry-Brining Proteins Overnight for Glass-Crisp Skin',
        N'Season duck breast, sea bass, or poultry with 1% kosher salt by weight and leave uncovered on a wire rack in the refrigerator for 12–24 hours. Salt draws moisture out, dissolves into a concentrated brine, then reabsorbs to season the interior deeply while cold fridge air desiccates the skin for effortless crackling sear.',
        1, N'https://www.youtube.com/watch?v=UHikt76MUOw', DATEADD(day, -6, SYSUTCDATETIME()));
END;

IF NOT EXISTS (SELECT 1 FROM Tips WHERE Title = N'Resting Steaks on a Warm Rack Instead of a Cold Plate')
BEGIN
    INSERT INTO Tips (AuthorId, AuthorName, Title, Content, IsFree, VideoUrl, CreatedAt)
    VALUES (@AdminId, N'James Thew',
        N'Resting Steaks on a Warm Rack Instead of a Cold Plate',
        N'Never rest a freshly seared ribeye or lamb rack flat on a cold ceramic plate—trapped steam softens the crust in seconds. Rest proteins elevated on a warm wire rack brushed with thyme-infused butter for 8–10 minutes so juices redistribute evenly while the crust stays audibly crisp.',
        1, NULL, DATEADD(day, -5, SYSUTCDATETIME()));
END;

IF NOT EXISTS (SELECT 1 FROM Tips WHERE Title = N'Clarifying Consommé with an Egg-White Raft (Classical French Method)')
BEGIN
    INSERT INTO Tips (AuthorId, AuthorName, Title, Content, IsFree, VideoUrl, CreatedAt)
    VALUES (@AdminId, N'James Thew',
        N'Clarifying Consommé with an Egg-White Raft (Classical French Method)',
        N'Whisk lightly beaten egg whites with finely brunoised mirepoix and crushed tomato into cold stock, then bring slowly to a bare shimmer without stirring once the raft forms. Proteins trap microscopic impurities, yielding crystal-clear golden consommé worthy of a 5-star tasting menu.',
        0, N'https://www.youtube.com/watch?v=7zF0ySWHlRQ', DATEADD(day, -4, SYSUTCDATETIME()));
END;

IF NOT EXISTS (SELECT 1 FROM Tips WHERE Title = N'Infusing Finishing Oils at 65°C Without Scorching Delicate Herbs')
BEGIN
    INSERT INTO Tips (AuthorId, AuthorName, Title, Content, IsFree, VideoUrl, CreatedAt)
    VALUES (@SophiaId, N'Sophia Laurent',
        N'Infusing Finishing Oils at 65°C Without Scorching Delicate Herbs',
        N'Blanch basil, chive, or tarragon for exactly 8 seconds in boiling salted water, shock in ice water, squeeze completely dry, then blend with neutral grapeseed oil until warm (60–65°C). Strain overnight through a coffee filter for luminous emerald herb oil that stays vibrant for a full week.',
        1, NULL, DATEADD(day, -3, SYSUTCDATETIME()));
END;

IF NOT EXISTS (SELECT 1 FROM Tips WHERE Title = N'Toasting Whole Spices in Clarified Butter (Blooming Aromatics)')
BEGIN
    INSERT INTO Tips (AuthorId, AuthorName, Title, Content, IsFree, VideoUrl, CreatedAt)
    VALUES (@MarcusId, N'Marcus Chen',
        N'Toasting Whole Spices in Clarified Butter (Blooming Aromatics)',
        N'Most spice flavor compounds are fat-soluble rather than water-soluble. Gently blooming cracked Tellicherry pepper, fennel seeds, and saffron in warm clarified butter for 45 seconds before adding stock multiplies aromatic depth without bitterness.',
        0, NULL, DATEADD(day, -2, SYSUTCDATETIME()));
END;
GO

-- ============================================================================
-- 3. CONTEST DB (JamesThewContestDb) — Active Recipe & Tip Contests, Entries, Announcements
-- ============================================================================
USE JamesThewContestDb;
GO

-- Clean up test contest 1001 ("thịt luộc") and duplicate announcement 1002
DELETE FROM Announcements WHERE ContestId = 1001 OR AnnouncementId = 1002;
DELETE FROM ContestVotes WHERE ContestEntryId IN (SELECT EntryId FROM ContestEntries WHERE ContestId = 1001);
DELETE FROM ContestEntries WHERE ContestId = 1001;
DELETE FROM Contests WHERE ContestId = 1001;

-- Normalize Contest dates and statuses relative to today
-- Contest 1: Keep active & open for submissions/voting
UPDATE Contests
SET IsActive = 1,
    StartDate = DATEADD(day, -12, SYSUTCDATETIME()),
    EndDate = DATEADD(day, 28, SYSUTCDATETIME())
WHERE ContestId = 1;

-- Contest 2: Completed contest with crowned winner
UPDATE Contests
SET IsActive = 0
WHERE ContestId = 2;

-- Contest 3: Completed TIP contest with crowned winner (Announcement 1001)
UPDATE Contests
SET IsActive = 0
WHERE ContestId = 3;

-- Contest 2001: Active Winter Grand Prix
UPDATE Contests
SET IsActive = 1,
    StartDate = DATEADD(day, -10, SYSUTCDATETIME()),
    EndDate = DATEADD(day, 34, SYSUTCDATETIME())
WHERE ContestId = 2001;

-- Enrich existing ContestEntries with curated food photography
UPDATE ContestEntries SET ImageUrl = N'https://images.unsplash.com/photo-1551183053-bf91a1d81141?auto=format&fit=crop&w=1000&q=80'
WHERE EntryId = 3 AND (ImageUrl IS NULL OR ImageUrl = '');
UPDATE ContestEntries SET ImageUrl = N'https://images.unsplash.com/photo-1563379926898-05f4575a45d8?auto=format&fit=crop&w=1000&q=80'
WHERE EntryId = 4 AND (ImageUrl IS NULL OR ImageUrl = '');
UPDATE ContestEntries SET ImageUrl = N'https://images.unsplash.com/photo-1540420773420-3366772f4999?auto=format&fit=crop&w=1000&q=80'
WHERE EntryId = 1 AND (ImageUrl IS NULL OR ImageUrl = '');
UPDATE ContestEntries SET ImageUrl = N'https://images.unsplash.com/photo-1476718406336-bb5a9690ee2a?auto=format&fit=crop&w=1000&q=80'
WHERE EntryId = 2 AND (ImageUrl IS NULL OR ImageUrl = '');
UPDATE ContestEntries SET ImageUrl = N'https://images.unsplash.com/photo-1559737558-2f5a35f4523b?auto=format&fit=crop&w=1000&q=80', VoteCount = 47
WHERE EntryId = 1002;
UPDATE ContestEntries SET ImageUrl = N'https://images.unsplash.com/photo-1633964913295-ceb43826e7c9?auto=format&fit=crop&w=1000&q=80', VoteCount = 39
WHERE EntryId = 1003;

DECLARE @AdminIdC INT = COALESCE((SELECT TOP 1 UserId FROM JamesThewDb.dbo.Users WHERE Role = 'ADMIN'), 1);
DECLARE @SophiaIdC INT = COALESCE((SELECT TOP 1 UserId FROM JamesThewDb.dbo.Users WHERE Email = 'sophia@culinaryart.com'), 2);
DECLARE @MarcusIdC INT = COALESCE((SELECT TOP 1 UserId FROM JamesThewDb.dbo.Users WHERE Email = 'marcus@greenkitchen.org'), 3);
DECLARE @ElenaIdC INT = COALESCE((SELECT TOP 1 UserId FROM JamesThewDb.dbo.Users WHERE Email = 'elena@gourmetjourney.net'), 4);

-- Add extra entries to Contest 1 (Italian Cook-Off)
IF NOT EXISTS (SELECT 1 FROM ContestEntries WHERE ContestId = 1 AND Title = N'Saffron Risotto alla Milanese with Braised Ossobuco Gremolata')
BEGIN
    INSERT INTO ContestEntries (ContestId, UserId, GuestName, GuestEmail, SubmitterName, SubmitterEmail, Title, Ingredients, CookingProcedure, TipContent, SubmittedAt, IsWinner, VoteCount, ImageUrl)
    VALUES (1, @ElenaIdC, NULL, NULL, N'Elena Rostova', N'elena@gourmetjourney.net',
        N'Saffron Risotto alla Milanese with Braised Ossobuco Gremolata',
        N'320g Acquerello Carnaroli Rice, Iranian Saffron Threads, Bone Marrow, Dry White Wine, 1.2L Veal Stock, Parmigiano Reggiano 36-Month, Lemon Zest & Parsley Gremolata',
        N'1. Steep saffron threads in warm stock for 30 minutes. 2. Toast rice in rendered bone marrow and shallot. 3. Build creamy risotto ladle by ladle and finish with bright lemon gremolata.',
        NULL, DATEADD(day, -4, SYSUTCDATETIME()), 0, 44,
        N'https://images.unsplash.com/photo-1633964913295-ceb43826e7c9?auto=format&fit=crop&w=1000&q=80');
END;

IF NOT EXISTS (SELECT 1 FROM ContestEntries WHERE ContestId = 1 AND Title = N'Wood-Fired Burrata & Fig Prosciutto di Parma Tart')
BEGIN
    INSERT INTO ContestEntries (ContestId, UserId, GuestName, GuestEmail, SubmitterName, SubmitterEmail, Title, Ingredients, CookingProcedure, TipContent, SubmittedAt, IsWinner, VoteCount, ImageUrl)
    VALUES (1, @SophiaIdC, NULL, NULL, N'Sophia Laurent', N'sophia@culinaryart.com',
        N'Wood-Fired Burrata & Fig Prosciutto di Parma Tart',
        N'72-Hour Cold-Fermented Dough, Pugliese Burrata, Black Mission Figs, 24-Month Prosciutto di Parma, Wild Arugula, Aged Balsamic Glaze',
        N'1. Stretch fermented dough thin and bake at 250°C on a baking steel until blistered. 2. Layer torn burrata, quartered figs, and prosciutto ribbons; drizzle aged balsamic.',
        NULL, DATEADD(day, -2, SYSUTCDATETIME()), 0, 29,
        N'https://images.unsplash.com/photo-1565299624946-b28f40a0ae38?auto=format&fit=crop&w=1000&q=80');
END;

-- Add Member entries to Contest 2001 (Winter Culinary Grand Prix 2026)
IF NOT EXISTS (SELECT 1 FROM ContestEntries WHERE ContestId = 2001 AND Title = N'Glazed Venison Loin with Juniper Berry Jus & Celeriac Silk')
BEGIN
    INSERT INTO ContestEntries (ContestId, UserId, GuestName, GuestEmail, SubmitterName, SubmitterEmail, Title, Ingredients, CookingProcedure, TipContent, SubmittedAt, IsWinner, VoteCount, ImageUrl)
    VALUES (2001, @MarcusIdC, NULL, NULL, N'Marcus Chen', N'marcus@greenkitchen.org',
        N'Glazed Venison Loin with Juniper Berry Jus & Celeriac Silk',
        N'400g Venison Striploin, 1 Celeriac Root, Crushed Juniper Berries, 150ml Pinot Noir, Dark Chocolate 70% (10g), Butter & Thyme',
        N'1. Sear venison in foaming thyme butter to 52°C core and rest 10 minutes. 2. Purée milk-braised celeriac until satin smooth. 3. Finish Pinot Noir juniper jus with a single square of dark chocolate.',
        NULL, DATEADD(day, -3, SYSUTCDATETIME()), 0, 52,
        N'https://images.unsplash.com/photo-1544025162-d76694265947?auto=format&fit=crop&w=1000&q=80');
END;

IF NOT EXISTS (SELECT 1 FROM ContestEntries WHERE ContestId = 2001 AND Title = N'Spiced Poached Pear & Chestnut Mont Blanc Mille-Feuille')
BEGIN
    INSERT INTO ContestEntries (ContestId, UserId, GuestName, GuestEmail, SubmitterName, SubmitterEmail, Title, Ingredients, CookingProcedure, TipContent, SubmittedAt, IsWinner, VoteCount, ImageUrl)
    VALUES (2001, @ElenaIdC, NULL, NULL, N'Elena Rostova', N'elena@gourmetjourney.net',
        N'Spiced Poached Pear & Chestnut Mont Blanc Mille-Feuille',
        N'Inverted Puff Pastry, 4 Comice Pears, Tahitian Vanilla Bean, Star Anise, French Chestnut Purée, Chantilly Cream',
        N'1. Caramelize inverted puff pastry between weighted trays at 190°C. 2. Poach pears gently in spiced vanilla syrup. 3. Pipe chestnut vermicelli over Chantilly and layer with glistening pear slices.',
        NULL, DATEADD(day, -1, SYSUTCDATETIME()), 0, 36,
        N'https://images.unsplash.com/photo-1571877227200-a0d98ea607e9?auto=format&fit=crop&w=1000&q=80');
END;

-- Add an ACTIVE TIP Contest so users can demo submitting & voting on TIP contests
DECLARE @TipContestId INT = (SELECT TOP 1 ContestId FROM Contests WHERE Title = N'Atelier Kitchen Mastery: Pro Culinary Tips Challenge 2027');
IF @TipContestId IS NULL
BEGIN
    INSERT INTO Contests (Title, Description, ContestType, StartDate, EndDate, IsActive, CreatedBy, CreatorName)
    VALUES (
        N'Atelier Kitchen Mastery: Pro Culinary Tips Challenge 2027',
        N'Share your sharpest chef technique, flavor-balancing hack, or time-saving kitchen secret. Both registered members and guest home cooks may submit entries and compete for Chef James Thew''s signed book collection.',
        N'TIP',
        DATEADD(day, -7, SYSUTCDATETIME()),
        DATEADD(day, 45, SYSUTCDATETIME()),
        1,
        @AdminIdC,
        N'James Thew'
    );
    SET @TipContestId = SCOPE_IDENTITY();
END;

IF NOT EXISTS (SELECT 1 FROM ContestEntries WHERE ContestId = @TipContestId AND Title = N'Freezing Herb Butter Coins for 10-Second Pan Sauces')
BEGIN
    INSERT INTO ContestEntries (ContestId, UserId, GuestName, GuestEmail, SubmitterName, SubmitterEmail, Title, Ingredients, CookingProcedure, TipContent, SubmittedAt, IsWinner, VoteCount, ImageUrl)
    VALUES (@TipContestId, @SophiaIdC, NULL, NULL, N'Sophia Laurent', N'sophia@culinaryart.com',
        N'Freezing Herb Butter Coins for 10-Second Pan Sauces',
        NULL, NULL,
        N'Whip softened cultured butter with finely chopped tarragon, shallots, lemon zest, and flaky salt. Roll into a tight parchment log and freeze. Whenever you finish a seared fish or steak, drop two frozen coins straight into the warm pan off-heat—the cold butter emulsifies instantly without splitting.',
        DATEADD(day, -5, SYSUTCDATETIME()), 0, 38,
        N'https://images.unsplash.com/photo-1556910103-1c02745aae4d?auto=format&fit=crop&w=1000&q=80');
END;

IF NOT EXISTS (SELECT 1 FROM ContestEntries WHERE ContestId = @TipContestId AND Title = N'Saving Parmigiano Rinds to Transform Everyday Broths')
BEGIN
    INSERT INTO ContestEntries (ContestId, UserId, GuestName, GuestEmail, SubmitterName, SubmitterEmail, Title, Ingredients, CookingProcedure, TipContent, SubmittedAt, IsWinner, VoteCount, ImageUrl)
    VALUES (@TipContestId, NULL, N'Lucas Fernandez', N'lucas.fernandez@example.com', N'Lucas Fernandez', N'lucas.fernandez@example.com',
        N'Saving Parmigiano Rinds to Transform Everyday Broths',
        NULL, NULL,
        N'Never discard aged Parmigiano Reggiano rinds. Store them in an airtight freezer bag and drop one rind into simmering minestrone, tomato sauce, or mushroom risotto stock for 35 minutes. It releases natural glutamates and velvety richness without adding extra cream.',
        DATEADD(day, -3, SYSUTCDATETIME()), 0, 27,
        N'https://images.unsplash.com/photo-1486297678162-eb2a19b0a32d?auto=format&fit=crop&w=1000&q=80');
END;

IF NOT EXISTS (SELECT 1 FROM ContestEntries WHERE ContestId = @TipContestId AND Title = N'Ice-Bath Shocking Red Onions for Crisp, Sweet Salad Garnish')
BEGIN
    INSERT INTO ContestEntries (ContestId, UserId, GuestName, GuestEmail, SubmitterName, SubmitterEmail, Title, Ingredients, CookingProcedure, TipContent, SubmittedAt, IsWinner, VoteCount, ImageUrl)
    VALUES (@TipContestId, @MarcusIdC, NULL, NULL, N'Marcus Chen', N'marcus@greenkitchen.org',
        N'Ice-Bath Shocking Red Onions for Crisp, Sweet Salad Garnish',
        NULL, NULL,
        N'Slice red onions paper-thin on a mandoline and submerge them in ice water with a pinch of sea salt for 10 minutes. The cold soak washes away harsh sulfur compounds while supercharging crispness, leaving sweet, jewel-toned ribbons perfect for carpaccio and salads.',
        DATEADD(day, -1, SYSUTCDATETIME()), 0, 19,
        N'https://images.unsplash.com/photo-1512621776951-a57141f2eefd?auto=format&fit=crop&w=1000&q=80');
END;

-- Add a 3rd polished Hall of Fame Announcement for Season Spotlight
IF NOT EXISTS (SELECT 1 FROM Announcements WHERE Title = N'Winter 2026–2027 Culinary Grand Prix & Tips Challenge Now Open!')
BEGIN
    INSERT INTO Announcements (ContestId, ContestTitle, WinnerEntryId, WinnerTitle, WinnerName, WinnerEmail, Title, Content, PublishedAt, IsEmailSent)
    VALUES (2001, N'Winter Culinary Grand Prix 2026', NULL, NULL, NULL, NULL,
        N'Winter 2026–2027 Culinary Grand Prix & Tips Challenge Now Open!',
        N'Chef James Thew invites both Registered Members and Guest Home Cooks to enter our Winter Culinary Grand Prix and the new Atelier Kitchen Mastery Tips Challenge. Submit your signature creation, invite the community to vote, and compete for a private weekend masterclass seat plus a signed boxed set of Chef James''s four bestselling culinary books.',
        DATEADD(day, -2, SYSUTCDATETIME()), 1);
END;
GO

-- ============================================================================
-- 4. COMMUNITY DB (JamesThewCommunityDb) — Clean Reviews & Site Feedbacks
-- ============================================================================
USE JamesThewCommunityDb;
GO

-- Remove noisy E2E/manual test feedbacks
DELETE FROM Feedbacks
WHERE FeedbackId IN (1001, 1002, 2001, 2002, 2003, 2004, 2005, 2006, 2007)
   OR SenderName LIKE 'Chef VIEWER%';

DECLARE @SophiaIdF INT = COALESCE((SELECT TOP 1 UserId FROM JamesThewDb.dbo.Users WHERE Email = 'sophia@culinaryart.com'), 2);
DECLARE @MarcusIdF INT = COALESCE((SELECT TOP 1 UserId FROM JamesThewDb.dbo.Users WHERE Email = 'marcus@greenkitchen.org'), 3);
DECLARE @ElenaIdF INT = COALESCE((SELECT TOP 1 UserId FROM JamesThewDb.dbo.Users WHERE Email = 'elena@gourmetjourney.net'), 4);

-- Curated Recipe Reviews across multiple dishes (with ratings and optional practice photos)
IF NOT EXISTS (SELECT 1 FROM Feedbacks WHERE RecipeId = 9 AND SenderName = N'Elena Rostova')
BEGIN
    INSERT INTO Feedbacks (RecipeId, RecipeTitle, UserId, SenderName, SenderEmail, Comment, MediaUrl, Rating, CreatedAt)
    VALUES (9, N'Classic Venetian Tiramisù with Single-Origin Espresso & Zabaglione Cream', @ElenaIdF, N'Elena Rostova', N'elena@gourmetjourney.net',
        N'Whipping the Marsala zabaglione over gentle steam made the mascarpone cream impossibly light. Guests at our Sunday dinner asked for the recipe immediately!',
        N'https://images.unsplash.com/photo-1571877227200-a0d98ea607e9?auto=format&fit=crop&w=800&q=80',
        5, DATEADD(day, -6, SYSUTCDATETIME()));
END;

IF NOT EXISTS (SELECT 1 FROM Feedbacks WHERE RecipeId = 6 AND SenderName = N'Marcus Chen')
BEGIN
    INSERT INTO Feedbacks (RecipeId, RecipeTitle, UserId, SenderName, SenderEmail, Comment, MediaUrl, Rating, CreatedAt)
    VALUES (6, N'Slow-Roasted Butternut Squash Velouté with Crispy Sage & White Truffle Oil', @MarcusIdF, N'Marcus Chen', N'marcus@greenkitchen.org',
        N'Roasting the squash cut-side down created incredible natural sweetness. The crispy fried sage leaves and truffle oil elevate it to fine-dining level.',
        NULL, 5, DATEADD(day, -5, SYSUTCDATETIME()));
END;

IF NOT EXISTS (SELECT 1 FROM Feedbacks WHERE RecipeId = 7 AND SenderName = N'Sophia Laurent')
BEGIN
    INSERT INTO Feedbacks (RecipeId, RecipeTitle, UserId, SenderName, SenderEmail, Comment, MediaUrl, Rating, CreatedAt)
    VALUES (7, N'Herb-Crusted Australian Rack of Lamb with Red Wine & Rosemary Jus', @SophiaIdF, N'Sophia Laurent', N'sophia@culinaryart.com',
        N'Pulled the rack out at exactly 54°C as Chef James instructed and rested for 10 minutes. Perfectly rosy from edge to edge with a fragrant herb crust.',
        N'https://images.unsplash.com/photo-1544025162-d76694265947?auto=format&fit=crop&w=800&q=80',
        5, DATEADD(day, -4, SYSUTCDATETIME()));
END;

IF NOT EXISTS (SELECT 1 FROM Feedbacks WHERE RecipeId = 12 AND SenderName = N'Olivia Mercer')
BEGIN
    INSERT INTO Feedbacks (RecipeId, RecipeTitle, UserId, SenderName, SenderEmail, Comment, MediaUrl, Rating, CreatedAt)
    VALUES (12, N'Artisanal Wild Forest Mushroom & Truffle Risotto with Aged Parmigiano', NULL, N'Olivia Mercer', N'olivia.mercer@example.com',
        N'The mantecatura technique with ice-cold butter cubes gave me that restaurant-style all''onda sheen on my very first try.',
        NULL, 5, DATEADD(day, -4, SYSUTCDATETIME()));
END;

IF NOT EXISTS (SELECT 1 FROM Feedbacks WHERE RecipeId = 5 AND SenderName = N'Marcus Chen')
BEGIN
    INSERT INTO Feedbacks (RecipeId, RecipeTitle, UserId, SenderName, SenderEmail, Comment, MediaUrl, Rating, CreatedAt)
    VALUES (5, N'Emerald Botanical Detox: Spirulina, Cucumber & Wild Mint', @MarcusIdF, N'Marcus Chen', N'marcus@greenkitchen.org',
        N'Dissolving spirulina in fresh lime juice first completely eliminated clumping. Crisp, bright, and refreshing after a morning run.',
        NULL, 4, DATEADD(day, -3, SYSUTCDATETIME()));
END;

IF NOT EXISTS (SELECT 1 FROM Feedbacks WHERE RecipeId = 14 AND SenderName = N'Daniel Park')
BEGIN
    INSERT INTO Feedbacks (RecipeId, RecipeTitle, UserId, SenderName, SenderEmail, Comment, MediaUrl, Rating, CreatedAt)
    VALUES (14, N'Crispy Skin French Duck Breast with Blackberry-Port Wine Reduction & Parsnip Purée', NULL, N'Daniel Park', N'daniel.park@example.com',
        N'Starting the duck breast in a cold dry skillet rendered the fat so cleanly. The blackberry-port sauce balances the richness beautifully.',
        NULL, 5, DATEADD(day, -2, SYSUTCDATETIME()));
END;

IF NOT EXISTS (SELECT 1 FROM Feedbacks WHERE RecipeId = 16 AND SenderName = N'Sophia Laurent')
BEGIN
    INSERT INTO Feedbacks (RecipeId, RecipeTitle, UserId, SenderName, SenderEmail, Comment, MediaUrl, Rating, CreatedAt)
    VALUES (16, N'Handmade Tagliolini with White Truffle Butter & 36-Month Parmigiano', @SophiaIdF, N'Sophia Laurent', N'sophia@culinaryart.com',
        N'Simple ingredients, extraordinary technique. Saving a full cup of starchy pasta water is truly the secret to silky emulsion.',
        NULL, 5, DATEADD(day, -1, SYSUTCDATETIME()));
END;

-- General Site Feedbacks (RecipeId IS NULL) for Feedback page & Admin Dashboard
IF NOT EXISTS (SELECT 1 FROM Feedbacks WHERE RecipeId IS NULL AND SenderName = N'Marcus Chen')
BEGIN
    INSERT INTO Feedbacks (RecipeId, RecipeTitle, UserId, SenderName, SenderEmail, Comment, MediaUrl, Rating, CreatedAt)
    VALUES (NULL, NULL, @MarcusIdF, N'Marcus Chen', N'marcus@greenkitchen.org',
        N'The annual membership is worth every penny. The step-by-step video masterclasses and weekend liveshows feel like being right inside Chef James''s hotel kitchen.',
        NULL, 5, DATEADD(day, -5, SYSUTCDATETIME()));
END;

IF NOT EXISTS (SELECT 1 FROM Feedbacks WHERE RecipeId IS NULL AND SenderName = N'Sophia Laurent')
BEGIN
    INSERT INTO Feedbacks (RecipeId, RecipeTitle, UserId, SenderName, SenderEmail, Comment, MediaUrl, Rating, CreatedAt)
    VALUES (NULL, NULL, @SophiaIdF, N'Sophia Laurent', N'sophia@culinaryart.com',
        N'Love how effortless it is to browse by cookbook category and publish my own recipes. Would love a future weekend workshop dedicated to French pastry!',
        NULL, 5, DATEADD(day, -3, SYSUTCDATETIME()));
END;

IF NOT EXISTS (SELECT 1 FROM Feedbacks WHERE RecipeId IS NULL AND SenderName = N'Hannah Brooks')
BEGIN
    INSERT INTO Feedbacks (RecipeId, RecipeTitle, UserId, SenderName, SenderEmail, Comment, MediaUrl, Rating, CreatedAt)
    VALUES (NULL, NULL, NULL, N'Hannah Brooks', N'hannah.brooks@example.com',
        N'Thank you for keeping so many foundational recipes and cooking contests open to guests. Entering the Italian Cook-Off inspired me to upgrade to a full membership.',
        NULL, 5, DATEADD(day, -1, SYSUTCDATETIME()));
END;

-- Sync Recipe FeedbackCount in CatalogDb to match actual review counts
UPDATE r
SET r.FeedbackCount = COALESCE(fc.Cnt, 0)
FROM JamesThewCatalogDb.dbo.Recipes r
LEFT JOIN (
    SELECT RecipeId, COUNT(*) AS Cnt
    FROM JamesThewCommunityDb.dbo.Feedbacks
    WHERE RecipeId IS NOT NULL
    GROUP BY RecipeId
) fc ON r.RecipeId = fc.RecipeId;
GO

-- ============================================================================
-- 5. BILLING & PAYMENT DBs — Clean E2E records & enrich realistic revenue history
-- ============================================================================
USE JamesThewBillingDb;
GO

DELETE FROM Payments WHERE UserId NOT IN (SELECT UserId FROM JamesThewDb.dbo.Users);
DELETE FROM Subscriptions WHERE UserId NOT IN (SELECT UserId FROM JamesThewDb.dbo.Users);
DELETE FROM BillingSubscriberContacts WHERE UserId NOT IN (SELECT UserId FROM JamesThewDb.dbo.Users);

DECLARE @SophiaIdB INT = COALESCE((SELECT TOP 1 UserId FROM JamesThewDb.dbo.Users WHERE Email = 'sophia@culinaryart.com'), 2);

-- Keep Sophia's latest subscription active in BillingDb
UPDATE Subscriptions
SET Status = 'ACTIVE',
    StartDateUtc = DATEADD(day, -5, SYSUTCDATETIME()),
    EndDateUtc = DATEADD(day, 25, SYSUTCDATETIME())
WHERE UserId = @SophiaIdB;

-- Add a recent renewal payment for Sophia (idempotent via IdempotencyKey)
DECLARE @SophiaPayId UNIQUEIDENTIFIER = '11111111-2222-3333-4444-555555555501';
IF NOT EXISTS (SELECT 1 FROM Payments WHERE IdempotencyKey = 'demo-seed-sophia-renewal-2026-12')
BEGIN
    INSERT INTO Payments (PaymentId, UserId, SubscriptionId, PlanType, Amount, PaymentDateUtc, Status, IdempotencyKey, LegacySourcePaymentId, AdminShareAmount, ChefShareAmount)
    VALUES (@SophiaPayId, @SophiaIdB, (SELECT TOP 1 SubscriptionId FROM Subscriptions WHERE UserId = @SophiaIdB),
        'MONTHLY', 10.00, DATEADD(day, -5, SYSUTCDATETIME()), 'SUCCESS', 'demo-seed-sophia-renewal-2026-12', NULL, 7.00, 3.00);
END;

USE JamesThewPaymentDb;
GO

DELETE FROM Payments WHERE UserId NOT IN (SELECT UserId FROM JamesThewDb.dbo.Users);

DECLARE @SophiaIdP INT = COALESCE((SELECT TOP 1 UserId FROM JamesThewDb.dbo.Users WHERE Email = 'sophia@culinaryart.com'), 2);
IF NOT EXISTS (SELECT 1 FROM Payments WHERE IdempotencyKey = 'demo-seed-sophia-renewal-2026-12')
BEGIN
    INSERT INTO Payments (PaymentId, UserId, SubscriptionId, PlanType, Amount, CardLast4, CardHolderName, PaymentDateUtc, Status, IdempotencyKey, LegacySourcePaymentId)
    VALUES ('11111111-2222-3333-4444-555555555501', @SophiaIdP, NULL,
        'MONTHLY', 10.00, '4242', N'Sophia Laurent', DATEADD(day, -5, SYSUTCDATETIME()), 'SUCCESS', 'demo-seed-sophia-renewal-2026-12', NULL);
END;
GO

-- ============================================================================
-- 6. NOTIFICATION DB (JamesThewNotificationDb) — Clean test noise & add demo alerts
-- ============================================================================
USE JamesThewNotificationDb;
GO

DELETE FROM Notifications
WHERE UserId NOT IN (SELECT UserId FROM JamesThewDb.dbo.Users)
   OR Title LIKE '%6028%'
   OR Title LIKE '%A877%'
   OR Title LIKE N'%thịt luộc%'
   OR Message LIKE '%6028%'
   OR Message LIKE '%A877%'
   OR Message LIKE N'%thịt luộc%'
   OR Message LIKE '%e2e_%';

DELETE FROM NotificationRecipients
WHERE UserId NOT IN (SELECT UserId FROM JamesThewDb.dbo.Users);

DECLARE @AdminIdN INT = COALESCE((SELECT TOP 1 UserId FROM JamesThewDb.dbo.Users WHERE Role = 'ADMIN'), 1);
DECLARE @SophiaIdN INT = COALESCE((SELECT TOP 1 UserId FROM JamesThewDb.dbo.Users WHERE Email = 'sophia@culinaryart.com'), 2);
DECLARE @MarcusIdN INT = COALESCE((SELECT TOP 1 UserId FROM JamesThewDb.dbo.Users WHERE Email = 'marcus@greenkitchen.org'), 3);

IF NOT EXISTS (SELECT 1 FROM Notifications WHERE EventKey = 'demo-notif-admin-winter-contest')
BEGIN
    INSERT INTO Notifications (UserId, Title, Message, TargetUrl, IsRead, CreatedAt, EventKey)
    VALUES (@AdminIdN,
        N'Winter Culinary Grand Prix — New Entries Received',
        N'4 gourmet submissions are now competing in the Winter Culinary Grand Prix 2026. Review entries and community votes in the Contest Arena.',
        N'/admin?tab=contests', 0, DATEADD(hour, -4, SYSUTCDATETIME()), 'demo-notif-admin-winter-contest');
END;

IF NOT EXISTS (SELECT 1 FROM Notifications WHERE EventKey = 'demo-notif-admin-feedback')
BEGIN
    INSERT INTO Notifications (UserId, Title, Message, TargetUrl, IsRead, CreatedAt, EventKey)
    VALUES (@AdminIdN,
        N'New 5-Star Reviews Across Your Atelier',
        N'Members Sophia Laurent, Marcus Chen, and Elena Rostova left fresh 5-star reviews on your latest recipes.',
        N'/admin?tab=feedback', 0, DATEADD(hour, -2, SYSUTCDATETIME()), 'demo-notif-admin-feedback');
END;

IF NOT EXISTS (SELECT 1 FROM Notifications WHERE EventKey = 'demo-notif-sophia-welcome')
BEGIN
    INSERT INTO Notifications (UserId, Title, Message, TargetUrl, IsRead, CreatedAt, EventKey)
    VALUES (@SophiaIdN,
        N'Atelier Kitchen Mastery Tips Challenge Is Live!',
        N'Your entry "Freezing Herb Butter Coins" has already climbed to 38 community votes. Share it with fellow chefs!',
        N'/contests', 0, DATEADD(hour, -3, SYSUTCDATETIME()), 'demo-notif-sophia-welcome');
END;

IF NOT EXISTS (SELECT 1 FROM Notifications WHERE EventKey = 'demo-notif-marcus-grandprix')
BEGIN
    INSERT INTO Notifications (UserId, Title, Message, TargetUrl, IsRead, CreatedAt, EventKey)
    VALUES (@MarcusIdN,
        N'Leading the Winter Culinary Grand Prix!',
        N'Your "Glazed Venison Loin with Juniper Berry Jus" is currently #1 with 52 votes in the Winter Culinary Grand Prix 2026.',
        N'/contests/2001', 0, DATEADD(hour, -1, SYSUTCDATETIME()), 'demo-notif-marcus-grandprix');
END;
GO

PRINT 'James Thew Demo Data successfully applied across all microservice databases.';
