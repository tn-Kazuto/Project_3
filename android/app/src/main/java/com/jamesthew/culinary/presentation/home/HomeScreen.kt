package com.jamesthew.culinary.presentation.home

import androidx.compose.foundation.BorderStroke
import androidx.compose.foundation.background
import androidx.compose.foundation.clickable
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.lazy.LazyColumn
import androidx.compose.foundation.lazy.LazyRow
import androidx.compose.foundation.lazy.items
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.automirrored.filled.KeyboardArrowRight
import androidx.compose.material.icons.automirrored.filled.Login
import androidx.compose.material.icons.automirrored.filled.Logout
import androidx.compose.material.icons.filled.*
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.graphics.vector.ImageVector
import androidx.compose.ui.layout.ContentScale
import androidx.compose.ui.text.font.FontFamily
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.style.TextOverflow
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import androidx.lifecycle.Lifecycle
import androidx.lifecycle.LifecycleEventObserver
import androidx.lifecycle.compose.LocalLifecycleOwner
import coil.compose.AsyncImage
import com.jamesthew.culinary.core.theme.*
import com.jamesthew.culinary.data.remote.model.*
import com.jamesthew.culinary.presentation.common.LuxuryBadge
import com.jamesthew.culinary.presentation.common.LuxuryButton
import com.jamesthew.culinary.presentation.common.LuxuryCard
import com.jamesthew.culinary.presentation.common.LuxuryTopBar

@Composable
fun HomeScreen(
    viewModel: HomeViewModel,
    onNavigateToLogin: () -> Unit,
    onNavigateToRegister: () -> Unit,
    onOpenRecipeDetail: (recipeId: Int) -> Unit,
    onStartCookingMode: (recipeId: Int, title: String) -> Unit,
    onOpenMyStudio: () -> Unit,
    onOpenFaq: () -> Unit,
    onOpenFeedback: () -> Unit,
    onOpenAdminHub: () -> Unit,
    onOpenNotifications: () -> Unit,
    onOpenAccountAndPassword: () -> Unit,
    onOpenRenewVip: () -> Unit
) {
    val uiState by viewModel.uiState.collectAsState()
    var selectedTip by remember { mutableStateOf<TipDto?>(null) }
    var contestToEnter by remember { mutableStateOf<ContestDto?>(null) }
    var contestToVote by remember { mutableStateOf<ContestDto?>(null) }

    val lifecycleOwner = LocalLifecycleOwner.current
    DisposableEffect(lifecycleOwner, uiState.userRole) {
        val observer = LifecycleEventObserver { _, event ->
            if (event == Lifecycle.Event.ON_RESUME && uiState.userRole != null) {
                viewModel.loadNotifications()
                viewModel.loadUserProfile()
            }
        }
        lifecycleOwner.lifecycle.addObserver(observer)
        onDispose { lifecycleOwner.lifecycle.removeObserver(observer) }
    }

    Scaffold(
        containerColor = LuxuryAlabaster,
        topBar = {
            LuxuryTopBar(
                title = "James Thew Culinary",
                subtitle = "5-STAR ATELIER",
                actions = {
                    if (uiState.userRole != null) {
                        IconButton(onClick = onOpenNotifications) {
                            BadgedBox(
                                badge = {
                                    if (uiState.unreadCount > 0) {
                                        Badge(
                                            containerColor = LuxuryGoldLight,
                                            contentColor = LuxuryCharcoal
                                        ) {
                                            Text(
                                                text = if (uiState.unreadCount > 99) "99+" else uiState.unreadCount.toString(),
                                                fontSize = 10.sp,
                                                fontWeight = FontWeight.Bold
                                            )
                                        }
                                    }
                                }
                            ) {
                                Icon(
                                    imageVector = Icons.Default.Notifications,
                                    contentDescription = "Notifications",
                                    tint = LuxuryGoldLight
                                )
                            }
                        }
                    }
                    IconButton(onClick = { viewModel.loadInitialData() }) {
                        Icon(
                            imageVector = Icons.Default.Refresh,
                            contentDescription = "Refresh",
                            tint = LuxuryTextOnDark
                        )
                    }
                    if (uiState.userRole != null) {
                        IconButton(onClick = { viewModel.logout() }) {
                            Icon(
                                imageVector = Icons.AutoMirrored.Filled.Logout,
                                contentDescription = "Sign Out",
                                tint = LuxuryGoldLight
                            )
                        }
                    } else {
                        IconButton(onClick = onNavigateToLogin) {
                            Icon(
                                imageVector = Icons.AutoMirrored.Filled.Login,
                                contentDescription = "Sign In",
                                tint = LuxuryGoldLight
                            )
                        }
                    }
                }
            )
        },
        bottomBar = {
            NavigationBar(
                containerColor = LuxuryCardWhite,
                tonalElevation = 4.dp
            ) {
                NavigationBarItem(
                    selected = uiState.selectedTab == 0,
                    onClick = { viewModel.selectTab(0) },
                    icon = { Icon(Icons.Default.RestaurantMenu, contentDescription = "Recipes") },
                    label = { Text("Recipes", fontSize = 11.sp, fontWeight = FontWeight.SemiBold) },
                    colors = luxuryNavItemColors()
                )
                NavigationBarItem(
                    selected = uiState.selectedTab == 1,
                    onClick = { viewModel.selectTab(1) },
                    icon = { Icon(Icons.Default.Lightbulb, contentDescription = "Tips") },
                    label = { Text("Tips", fontSize = 11.sp, fontWeight = FontWeight.SemiBold) },
                    colors = luxuryNavItemColors()
                )
                NavigationBarItem(
                    selected = uiState.selectedTab == 2,
                    onClick = { viewModel.selectTab(2) },
                    icon = { Icon(Icons.Default.EmojiEvents, contentDescription = "Contests") },
                    label = { Text("Contests", fontSize = 11.sp, fontWeight = FontWeight.SemiBold) },
                    colors = luxuryNavItemColors()
                )
                NavigationBarItem(
                    selected = uiState.selectedTab == 3,
                    onClick = { viewModel.selectTab(3) },
                    icon = { Icon(Icons.Default.Person, contentDescription = "Account") },
                    label = { Text("Account", fontSize = 11.sp, fontWeight = FontWeight.SemiBold) },
                    colors = luxuryNavItemColors()
                )
            }
        }
    ) { paddingValues ->
        Box(
            modifier = Modifier
                .fillMaxSize()
                .padding(paddingValues)
                .background(LuxuryAlabaster)
        ) {
            when (uiState.selectedTab) {
                0 -> RecipesTab(
                    uiState = uiState,
                    onSearchChange = viewModel::searchRecipes,
                    onSelectAccessTier = viewModel::selectAccessTier,
                    onSelectCategory = viewModel::selectCategory,
                    onRetry = viewModel::loadRecipes,
                    onNavigateToLogin = onNavigateToLogin,
                    onOpenRecipeDetail = onOpenRecipeDetail,
                    onStartCookingMode = onStartCookingMode
                )
                1 -> TipsTab(
                    tips = uiState.tips,
                    isLoading = uiState.isLoading,
                    onRefresh = viewModel::loadTips,
                    onSelectTip = { selectedTip = it }
                )
                2 -> ContestsTab(
                    contests = uiState.contests,
                    announcements = uiState.announcements,
                    isLoading = uiState.isLoading,
                    actionMessage = uiState.actionMessage,
                    onRefresh = {
                        viewModel.loadContests()
                        viewModel.loadAnnouncements()
                    },
                    onEnterContest = { contestToEnter = it },
                    onVoteContest = { contest ->
                        contestToVote = contest
                        viewModel.loadCommunityEntries(contest.contestId)
                    }
                )
                3 -> AccountTab(
                    uiState = uiState,
                    onNavigateToLogin = onNavigateToLogin,
                    onNavigateToRegister = onNavigateToRegister,
                    onLogout = viewModel::logout,
                    onOpenMyStudio = onOpenMyStudio,
                    onOpenAccountAndPassword = onOpenAccountAndPassword,
                    onOpenRenewVip = onOpenRenewVip,
                    onOpenFeedback = onOpenFeedback,
                    onOpenFaq = onOpenFaq,
                    onOpenAdminHub = onOpenAdminHub
                )
            }
        }
    }

    contestToEnter?.let { contest ->
        SubmitContestEntryDialog(
            contest = contest,
            isAuthenticated = uiState.userRole != null,
            onDismiss = { contestToEnter = null },
            onSubmit = { req ->
                viewModel.submitContestEntry(contest.contestId, req) { contestToEnter = null }
            }
        )
    }

    contestToVote?.let { contest ->
        CommunityVotingDialog(
            contest = contest,
            entries = uiState.votingEntries,
            isLoading = uiState.isVotingLoading,
            isAuthenticated = uiState.userRole != null,
            onDismiss = { contestToVote = null },
            onVote = { entryId, guestEmail -> viewModel.voteContestEntry(entryId, guestEmail) }
        )
    }

    selectedTip?.let { tip ->
        AlertDialog(
            onDismissRequest = { selectedTip = null },
            containerColor = LuxuryCardWhite,
            title = {
                Column {
                    LuxuryBadge(
                        text = if (tip.isFree) "Free" else "VIP Members",
                        isVip = !tip.isFree
                    )
                    Spacer(modifier = Modifier.height(8.dp))
                    Text(
                        text = tip.title,
                        style = MaterialTheme.typography.titleLarge.copy(
                            fontFamily = FontFamily.Serif,
                            color = LuxuryInkPrimary
                        )
                    )
                }
            },
            text = {
                Column {
                    Text(
                        text = "By ${tip.authorName}",
                        style = MaterialTheme.typography.labelMedium.copy(color = LuxuryGoldDark)
                    )
                    Spacer(modifier = Modifier.height(10.dp))
                    Text(
                        text = tip.content.ifBlank { "Exclusive culinary tip from Chef James Thew." },
                        style = MaterialTheme.typography.bodyMedium.copy(
                            color = LuxuryInkPrimary,
                            lineHeight = 22.sp
                        )
                    )
                }
            },
            confirmButton = {
                TextButton(onClick = { selectedTip = null }) {
                    Text("Close", color = LuxuryCharcoal, fontWeight = FontWeight.Bold)
                }
            }
        )
    }
}

@Composable
private fun luxuryNavItemColors() = NavigationBarItemDefaults.colors(
    selectedIconColor = LuxuryCharcoal,
    selectedTextColor = LuxuryCharcoal,
    indicatorColor = LuxuryGoldSoftBg,
    unselectedIconColor = LuxuryInkSecondary,
    unselectedTextColor = LuxuryInkSecondary
)

@Composable
private fun RecipesTab(
    uiState: HomeUiState,
    onSearchChange: (String) -> Unit,
    onSelectAccessTier: (String) -> Unit,
    onSelectCategory: (Int?) -> Unit,
    onRetry: () -> Unit,
    onNavigateToLogin: () -> Unit,
    onOpenRecipeDetail: (Int) -> Unit,
    onStartCookingMode: (Int, String) -> Unit
) {
    Column(modifier = Modifier.fillMaxSize()) {
        // High-Contrast Charcoal Welcome Banner
        Surface(
            modifier = Modifier
                .fillMaxWidth()
                .padding(horizontal = 16.dp, vertical = 12.dp),
            shape = RoundedCornerShape(8.dp),
            color = LuxuryCharcoal,
            border = BorderStroke(1.dp, LuxuryGold.copy(alpha = 0.45f))
        ) {
            Row(
                modifier = Modifier.padding(14.dp),
                verticalAlignment = Alignment.CenterVertically,
                horizontalArrangement = Arrangement.SpaceBetween
            ) {
                Column(modifier = Modifier.weight(1f)) {
                    Text(
                        text = when (uiState.userRole) {
                            "ADMIN" -> "Chef Executive James Thew"
                            "USER" -> uiState.userProfile?.fullName?.ifBlank { "VIP Member" } ?: "VIP Member"
                            else -> "Guest Explorer"
                        },
                        style = MaterialTheme.typography.titleMedium.copy(
                            fontFamily = FontFamily.Serif,
                            color = LuxuryGoldLight,
                            fontWeight = FontWeight.Bold
                        )
                    )
                    Spacer(modifier = Modifier.height(2.dp))
                    Text(
                        text = if (uiState.userRole != null) {
                            "Full access to 5-star recipes & interactive Cooking Mode"
                        } else {
                            "Sign in to unlock exclusive VIP culinary recipes"
                        },
                        style = MaterialTheme.typography.bodySmall.copy(color = LuxuryTextMutedOnDark)
                    )
                }
                if (uiState.userRole == null) {
                    Spacer(modifier = Modifier.width(8.dp))
                    Button(
                        onClick = onNavigateToLogin,
                        shape = RoundedCornerShape(6.dp),
                        colors = ButtonDefaults.buttonColors(
                            containerColor = LuxuryGoldLight,
                            contentColor = LuxuryCharcoal
                        ),
                        contentPadding = PaddingValues(horizontal = 12.dp, vertical = 6.dp)
                    ) {
                        Text("Sign In", fontWeight = FontWeight.Bold, fontSize = 12.sp)
                    }
                }
            }
        }

        // Search Field
        OutlinedTextField(
            value = uiState.searchQuery,
            onValueChange = onSearchChange,
            modifier = Modifier
                .fillMaxWidth()
                .padding(horizontal = 16.dp),
            placeholder = {
                Text("Search recipes (e.g., Wagyu, Risotto, Scallops...)", color = LuxuryTextMuted, fontSize = 14.sp)
            },
            leadingIcon = {
                Icon(Icons.Default.Search, contentDescription = "Search", tint = LuxuryGoldDark)
            },
            trailingIcon = {
                if (uiState.searchQuery.isNotEmpty()) {
                    IconButton(onClick = { onSearchChange("") }) {
                        Icon(Icons.Default.Close, contentDescription = "Clear", tint = LuxuryInkSecondary)
                    }
                }
            },
            singleLine = true,
            shape = RoundedCornerShape(8.dp),
            colors = OutlinedTextFieldDefaults.colors(
                focusedContainerColor = LuxuryCardWhite,
                unfocusedContainerColor = LuxuryCardWhite,
                focusedBorderColor = LuxuryCharcoal,
                unfocusedBorderColor = LuxuryBorderLight,
                focusedTextColor = LuxuryInkPrimary,
                unfocusedTextColor = LuxuryInkPrimary
            )
        )

        // Access Tier Filter Row (when authenticated)
        if (uiState.userRole != null) {
            Row(
                modifier = Modifier
                    .fillMaxWidth()
                    .padding(horizontal = 16.dp, vertical = 8.dp),
                horizontalArrangement = Arrangement.spacedBy(8.dp)
            ) {
                listOf("ALL" to "All", "FREE" to "Free", "VIP" to "VIP Members").forEach { (key, label) ->
                    val selected = uiState.accessTierFilter == key
                    FilterChip(
                        selected = selected,
                        onClick = { onSelectAccessTier(key) },
                        label = {
                            Text(
                                text = label,
                                fontSize = 12.sp,
                                fontWeight = if (selected) FontWeight.Bold else FontWeight.Medium,
                                color = if (selected) LuxuryTextOnDark else LuxuryInkPrimary
                            )
                        },
                        colors = FilterChipDefaults.filterChipColors(
                            selectedContainerColor = LuxuryCharcoal,
                            containerColor = LuxuryCardWhite
                        ),
                        border = FilterChipDefaults.filterChipBorder(
                            enabled = true,
                            selected = selected,
                            borderColor = LuxuryBorderLight,
                            selectedBorderColor = LuxuryCharcoal
                        )
                    )
                }
            }
        } else {
            Spacer(modifier = Modifier.height(8.dp))
        }

        // Category Filter Row
        if (uiState.categories.isNotEmpty()) {
            LazyRow(
                modifier = Modifier.fillMaxWidth(),
                contentPadding = PaddingValues(horizontal = 16.dp, vertical = 4.dp),
                horizontalArrangement = Arrangement.spacedBy(8.dp)
            ) {
                item {
                    CategoryPill(
                        label = "All Categories",
                        selected = uiState.selectedCategoryId == null,
                        onClick = { onSelectCategory(null) }
                    )
                }
                items(uiState.categories, key = { it.categoryId }) { cat ->
                    CategoryPill(
                        label = cat.categoryName,
                        selected = uiState.selectedCategoryId == cat.categoryId,
                        onClick = { onSelectCategory(cat.categoryId) }
                    )
                }
            }
        }

        Spacer(modifier = Modifier.height(6.dp))

        // Recipe List States
        when {
            uiState.isLoading && uiState.recipes.isEmpty() -> {
                Box(modifier = Modifier.fillMaxSize(), contentAlignment = Alignment.Center) {
                    CircularProgressIndicator(color = LuxuryGoldDark)
                }
            }
            uiState.error != null && uiState.recipes.isEmpty() -> {
                EmptyOrErrorState(
                    icon = Icons.Default.CloudOff,
                    title = "Unable to load recipes",
                    subtitle = uiState.error,
                    actionLabel = "Retry",
                    onAction = onRetry
                )
            }
            uiState.recipes.isEmpty() -> {
                EmptyOrErrorState(
                    icon = Icons.Default.RestaurantMenu,
                    title = "No matching recipes found",
                    subtitle = "Try another keyword or choose a different category.",
                    actionLabel = "Show All",
                    onAction = {
                        onSearchChange("")
                        onSelectAccessTier("ALL")
                        onSelectCategory(null)
                    }
                )
            }
            else -> {
                LazyColumn(
                    modifier = Modifier.fillMaxSize(),
                    contentPadding = PaddingValues(horizontal = 16.dp, vertical = 8.dp),
                    verticalArrangement = Arrangement.spacedBy(14.dp)
                ) {
                    items(uiState.recipes, key = { it.recipeId }) { recipe ->
                        RecipeCard(
                            recipe = recipe,
                            onOpenDetail = { onOpenRecipeDetail(recipe.recipeId) },
                            onStartCooking = { onStartCookingMode(recipe.recipeId, recipe.title) }
                        )
                    }
                }
            }
        }
    }
}

@Composable
private fun CategoryPill(
    label: String,
    selected: Boolean,
    onClick: () -> Unit
) {
    Surface(
        onClick = onClick,
        shape = RoundedCornerShape(20.dp),
        color = if (selected) LuxuryGold else LuxuryCanvasSecondary,
        border = BorderStroke(1.dp, if (selected) LuxuryGoldDark else LuxuryBorderLight)
    ) {
        Text(
            text = label,
            modifier = Modifier.padding(horizontal = 14.dp, vertical = 7.dp),
            style = MaterialTheme.typography.labelMedium.copy(
                color = if (selected) LuxuryCharcoal else LuxuryInkPrimary,
                fontWeight = if (selected) FontWeight.Bold else FontWeight.Medium
            )
        )
    }
}

@Composable
private fun RecipeCard(
    recipe: RecipeDto,
    onOpenDetail: () -> Unit,
    onStartCooking: () -> Unit
) {
    LuxuryCard(onClick = onOpenDetail) {
        Column {
            val cover = recipe.coverImageUrl
            if (!cover.isNullOrBlank()) {
                AsyncImage(
                    model = cover,
                    contentDescription = recipe.title,
                    modifier = Modifier
                        .fillMaxWidth()
                        .height(190.dp),
                    contentScale = ContentScale.Crop
                )
            }

            Column(modifier = Modifier.padding(16.dp)) {
                Row(
                    modifier = Modifier.fillMaxWidth(),
                    horizontalArrangement = Arrangement.SpaceBetween,
                    verticalAlignment = Alignment.CenterVertically
                ) {
                    Text(
                        text = recipe.categoryName.uppercase(),
                        style = MaterialTheme.typography.labelSmall.copy(
                            color = LuxuryGoldDark,
                            fontWeight = FontWeight.Bold,
                            letterSpacing = 1.sp
                        )
                    )
                    LuxuryBadge(
                        text = if (recipe.isFree) "Free" else "VIP Members",
                        isVip = !recipe.isFree
                    )
                }

                Spacer(modifier = Modifier.height(8.dp))

                Text(
                    text = recipe.title,
                    style = MaterialTheme.typography.titleLarge.copy(
                        fontFamily = FontFamily.Serif,
                        color = LuxuryInkPrimary,
                        fontWeight = FontWeight.Bold
                    ),
                    maxLines = 2,
                    overflow = TextOverflow.Ellipsis
                )

                Spacer(modifier = Modifier.height(4.dp))

                Text(
                    text = "Chef: ${recipe.authorName}",
                    style = MaterialTheme.typography.bodySmall.copy(color = LuxuryInkSecondary)
                )

                Spacer(modifier = Modifier.height(14.dp))

                Row(
                    modifier = Modifier.fillMaxWidth(),
                    horizontalArrangement = Arrangement.spacedBy(10.dp)
                ) {
                    OutlinedButton(
                        onClick = onOpenDetail,
                        modifier = Modifier
                            .weight(1f)
                            .height(44.dp),
                        shape = RoundedCornerShape(6.dp),
                        border = BorderStroke(1.dp, LuxuryCharcoal),
                        colors = ButtonDefaults.outlinedButtonColors(contentColor = LuxuryCharcoal)
                    ) {
                        Text(
                            text = "Details",
                            fontWeight = FontWeight.Bold,
                            fontSize = 13.sp,
                            color = LuxuryCharcoal
                        )
                    }

                    Button(
                        onClick = onStartCooking,
                        modifier = Modifier
                            .weight(1.25f)
                            .height(44.dp),
                        shape = RoundedCornerShape(6.dp),
                        colors = ButtonDefaults.buttonColors(
                            containerColor = LuxuryCharcoal,
                            contentColor = LuxuryTextOnDark
                        )
                    ) {
                        Icon(
                            imageVector = Icons.Default.Restaurant,
                            contentDescription = null,
                            tint = LuxuryGoldLight,
                            modifier = Modifier.size(16.dp)
                        )
                        Spacer(modifier = Modifier.width(6.dp))
                        Text(
                            text = "Cook Now",
                            fontWeight = FontWeight.Bold,
                            fontSize = 13.sp,
                            color = LuxuryTextOnDark
                        )
                    }
                }
            }
        }
    }
}

@Composable
private fun TipsTab(
    tips: List<TipDto>,
    isLoading: Boolean,
    onRefresh: () -> Unit,
    onSelectTip: (TipDto) -> Unit
) {
    when {
        isLoading && tips.isEmpty() -> {
            Box(modifier = Modifier.fillMaxSize(), contentAlignment = Alignment.Center) {
                CircularProgressIndicator(color = LuxuryGoldDark)
            }
        }
        tips.isEmpty() -> {
            EmptyOrErrorState(
                icon = Icons.Default.Lightbulb,
                title = "No culinary tips yet",
                subtitle = "Tap refresh to load kitchen secrets from Chef James Thew.",
                actionLabel = "Refresh",
                onAction = onRefresh
            )
        }
        else -> {
            LazyColumn(
                modifier = Modifier.fillMaxSize(),
                contentPadding = PaddingValues(16.dp),
                verticalArrangement = Arrangement.spacedBy(12.dp)
            ) {
                item {
                    SectionHeading(
                        eyebrow = "CHEF'S SECRETS",
                        title = "Culinary Tips & Techniques"
                    )
                }
                items(tips, key = { it.tipId }) { tip ->
                    LuxuryCard(onClick = { onSelectTip(tip) }) {
                        Column(modifier = Modifier.padding(16.dp)) {
                            Row(
                                modifier = Modifier.fillMaxWidth(),
                                horizontalArrangement = Arrangement.SpaceBetween,
                                verticalAlignment = Alignment.CenterVertically
                            ) {
                                Text(
                                    text = (tip.categoryName ?: "Kitchen Technique").uppercase(),
                                    style = MaterialTheme.typography.labelSmall.copy(
                                        color = LuxuryGoldDark,
                                        fontWeight = FontWeight.Bold
                                    )
                                )
                                LuxuryBadge(
                                    text = if (tip.isFree) "Free" else "VIP",
                                    isVip = !tip.isFree
                                )
                            }
                            Spacer(modifier = Modifier.height(8.dp))
                            Text(
                                text = tip.title,
                                style = MaterialTheme.typography.titleMedium.copy(
                                    fontFamily = FontFamily.Serif,
                                    color = LuxuryInkPrimary,
                                    fontWeight = FontWeight.Bold
                                )
                            )
                            if (tip.content.isNotBlank()) {
                                Spacer(modifier = Modifier.height(6.dp))
                                Text(
                                    text = tip.content,
                                    style = MaterialTheme.typography.bodyMedium.copy(color = LuxuryInkSecondary),
                                    maxLines = 3,
                                    overflow = TextOverflow.Ellipsis
                                )
                            }
                        }
                    }
                }
            }
        }
    }
}

@Composable
private fun ContestsTab(
    contests: List<ContestDto>,
    announcements: List<AnnouncementDto>,
    isLoading: Boolean,
    actionMessage: String?,
    onRefresh: () -> Unit,
    onEnterContest: (ContestDto) -> Unit,
    onVoteContest: (ContestDto) -> Unit
) {
    if (isLoading && contests.isEmpty() && announcements.isEmpty()) {
        Box(modifier = Modifier.fillMaxSize(), contentAlignment = Alignment.Center) {
            CircularProgressIndicator(color = LuxuryGoldDark)
        }
        return
    }

    if (contests.isEmpty() && announcements.isEmpty()) {
        EmptyOrErrorState(
            icon = Icons.Default.EmojiEvents,
            title = "No contests or announcements",
            subtitle = "Tap refresh to check the latest culinary competitions.",
            actionLabel = "Refresh",
            onAction = onRefresh
        )
        return
    }

    LazyColumn(
        modifier = Modifier.fillMaxSize(),
        contentPadding = PaddingValues(16.dp),
        verticalArrangement = Arrangement.spacedBy(14.dp)
    ) {
        if (!actionMessage.isNullOrBlank()) {
            item {
                Surface(
                    color = LuxuryGoldSoftBg,
                    shape = RoundedCornerShape(6.dp),
                    border = BorderStroke(1.dp, LuxuryGold),
                    modifier = Modifier.fillMaxWidth()
                ) {
                    Text(
                        text = actionMessage,
                        color = LuxuryInkPrimary,
                        style = MaterialTheme.typography.bodySmall,
                        modifier = Modifier.padding(12.dp)
                    )
                }
            }
        }
        item {
            SectionHeading(
                eyebrow = "CULINARY COMPETITIONS",
                title = "Active Contests"
            )
        }
        if (contests.isEmpty()) {
            item {
                Text(
                    text = "There are no active contests right now.",
                    style = MaterialTheme.typography.bodyMedium.copy(color = LuxuryInkSecondary)
                )
            }
        } else {
            items(contests, key = { it.contestId }) { contest ->
                LuxuryCard {
                    Column(modifier = Modifier.padding(16.dp)) {
                        Row(
                            modifier = Modifier.fillMaxWidth(),
                            horizontalArrangement = Arrangement.SpaceBetween,
                            verticalAlignment = Alignment.CenterVertically
                        ) {
                            LuxuryBadge(
                                text = if (contest.contestType.equals("TIP", ignoreCase = true)) "Tip Contest" else "Recipe Contest",
                                isVip = true
                            )
                            Text(
                                text = if (contest.isActive) "Active" else "Closed",
                                style = MaterialTheme.typography.labelSmall.copy(
                                    color = if (contest.isActive) LuxurySuccess else LuxuryTextMuted,
                                    fontWeight = FontWeight.Bold
                                )
                            )
                        }
                        Spacer(modifier = Modifier.height(8.dp))
                        Text(
                            text = contest.title,
                            style = MaterialTheme.typography.titleMedium.copy(
                                fontFamily = FontFamily.Serif,
                                color = LuxuryInkPrimary,
                                fontWeight = FontWeight.Bold
                            )
                        )
                        if (contest.description.isNotBlank()) {
                            Spacer(modifier = Modifier.height(6.dp))
                            Text(
                                text = contest.description,
                                style = MaterialTheme.typography.bodyMedium.copy(color = LuxuryInkSecondary)
                            )
                        }
                        Spacer(modifier = Modifier.height(10.dp))
                        Text(
                            text = "Entries: ${contest.entryCount}",
                            style = MaterialTheme.typography.labelMedium.copy(
                                color = LuxuryGoldDark,
                                fontWeight = FontWeight.SemiBold
                            )
                        )
                        Spacer(modifier = Modifier.height(12.dp))
                        Row(
                            modifier = Modifier.fillMaxWidth(),
                            horizontalArrangement = Arrangement.spacedBy(8.dp)
                        ) {
                            if (contest.isActive) {
                                Button(
                                    onClick = { onEnterContest(contest) },
                                    modifier = Modifier.weight(1f).height(40.dp),
                                    shape = RoundedCornerShape(6.dp),
                                    colors = ButtonDefaults.buttonColors(
                                        containerColor = LuxuryCharcoal,
                                        contentColor = LuxuryTextOnDark
                                    )
                                ) {
                                    Text("Enter Contest", fontSize = 12.sp, fontWeight = FontWeight.Bold)
                                }
                            }
                            OutlinedButton(
                                onClick = { onVoteContest(contest) },
                                modifier = Modifier.weight(1f).height(40.dp),
                                shape = RoundedCornerShape(6.dp),
                                border = BorderStroke(1.dp, LuxuryGoldDark),
                                colors = ButtonDefaults.outlinedButtonColors(contentColor = LuxuryCharcoal)
                            ) {
                                Text("Vote Entries", fontSize = 12.sp, fontWeight = FontWeight.Bold)
                            }
                        }
                    }
                }
            }
        }

        item {
            Spacer(modifier = Modifier.height(6.dp))
            SectionHeading(
                eyebrow = "HALL OF FAME",
                title = "Winner Announcements"
            )
        }
        if (announcements.isEmpty()) {
            item {
                Text(
                    text = "No winner announcements published yet.",
                    style = MaterialTheme.typography.bodyMedium.copy(color = LuxuryInkSecondary)
                )
            }
        } else {
            items(announcements, key = { it.announcementId }) { ann ->
                LuxuryCard(
                    containerColor = LuxuryGoldSoftBg,
                    border = BorderStroke(1.dp, LuxuryGold)
                ) {
                    Column(modifier = Modifier.padding(16.dp)) {
                        if (!ann.winnerName.isNullOrBlank()) {
                            Text(
                                text = "CHAMPION: ${ann.winnerName.uppercase()}",
                                style = MaterialTheme.typography.labelSmall.copy(
                                    color = LuxuryGoldDark,
                                    fontWeight = FontWeight.Bold,
                                    letterSpacing = 0.8.sp
                                )
                            )
                            Spacer(modifier = Modifier.height(4.dp))
                        }
                        Text(
                            text = ann.title,
                            style = MaterialTheme.typography.titleMedium.copy(
                                fontFamily = FontFamily.Serif,
                                color = LuxuryInkPrimary,
                                fontWeight = FontWeight.Bold
                            )
                        )
                        if (ann.content.isNotBlank()) {
                            Spacer(modifier = Modifier.height(6.dp))
                            Text(
                                text = ann.content,
                                style = MaterialTheme.typography.bodyMedium.copy(color = LuxuryInkSecondary)
                            )
                        }
                    }
                }
            }
        }
    }
}

@Composable
private fun AccountTab(
    uiState: HomeUiState,
    onNavigateToLogin: () -> Unit,
    onNavigateToRegister: () -> Unit,
    onLogout: () -> Unit,
    onOpenMyStudio: () -> Unit,
    onOpenAccountAndPassword: () -> Unit,
    onOpenRenewVip: () -> Unit,
    onOpenFeedback: () -> Unit,
    onOpenFaq: () -> Unit,
    onOpenAdminHub: () -> Unit
) {
    if (uiState.userRole == null) {
        LazyColumn(
            modifier = Modifier.fillMaxSize(),
            contentPadding = PaddingValues(16.dp),
            verticalArrangement = Arrangement.spacedBy(14.dp)
        ) {
            item {
                LuxuryCard {
                    Column(
                        modifier = Modifier.padding(24.dp),
                        horizontalAlignment = Alignment.CenterHorizontally,
                        verticalArrangement = Arrangement.spacedBy(12.dp)
                    ) {
                        Icon(Icons.Default.Person, contentDescription = null, tint = LuxuryGoldDark, modifier = Modifier.size(44.dp))
                        Text(
                            text = "Join James Thew VIP Circle",
                            style = MaterialTheme.typography.titleLarge.copy(
                                fontFamily = FontFamily.Serif,
                                color = LuxuryInkPrimary,
                                fontWeight = FontWeight.Bold
                            )
                        )
                        Text(
                            text = "Sign in or register to unlock VIP recipes, publish in your Culinary Studio, and receive instant Chef alerts.",
                            style = MaterialTheme.typography.bodyMedium.copy(color = LuxuryInkSecondary)
                        )
                        LuxuryButton(text = "Sign In", onClick = onNavigateToLogin)
                        LuxuryButton(
                            text = "Register VIP Membership",
                            containerColor = LuxuryGold,
                            contentColor = LuxuryCharcoal,
                            onClick = onNavigateToRegister
                        )
                    }
                }
            }
            item {
                Row(horizontalArrangement = Arrangement.spacedBy(10.dp), modifier = Modifier.fillMaxWidth()) {
                    OutlinedButton(
                        onClick = onOpenFaq,
                        modifier = Modifier.weight(1f),
                        border = BorderStroke(1.dp, LuxuryCharcoal),
                        colors = ButtonDefaults.outlinedButtonColors(contentColor = LuxuryCharcoal)
                    ) { Text("FAQs", fontWeight = FontWeight.Bold) }
                    OutlinedButton(
                        onClick = onOpenFeedback,
                        modifier = Modifier.weight(1f),
                        border = BorderStroke(1.dp, LuxuryCharcoal),
                        colors = ButtonDefaults.outlinedButtonColors(contentColor = LuxuryCharcoal)
                    ) { Text("Send Feedback", fontWeight = FontWeight.Bold) }
                }
            }
        }
        return
    }

    val profile = uiState.userProfile
    LazyColumn(
        modifier = Modifier.fillMaxSize(),
        contentPadding = PaddingValues(16.dp),
        verticalArrangement = Arrangement.spacedBy(14.dp)
    ) {
        if (!uiState.actionMessage.isNullOrBlank()) {
            item {
                Surface(
                    color = LuxuryGoldSoftBg,
                    shape = RoundedCornerShape(6.dp),
                    border = BorderStroke(1.dp, LuxuryGold),
                    modifier = Modifier.fillMaxWidth()
                ) {
                    Text(
                        text = uiState.actionMessage,
                        color = LuxuryInkPrimary,
                        style = MaterialTheme.typography.bodySmall,
                        modifier = Modifier.padding(12.dp)
                    )
                }
            }
        }

        // VIP Membership Pass Card
        item {
            Surface(
                modifier = Modifier.fillMaxWidth(),
                shape = RoundedCornerShape(10.dp),
                color = LuxuryCharcoal,
                border = BorderStroke(1.dp, LuxuryGold)
            ) {
                Column(modifier = Modifier.padding(20.dp)) {
                    Row(
                        modifier = Modifier.fillMaxWidth(),
                        horizontalArrangement = Arrangement.SpaceBetween,
                        verticalAlignment = Alignment.CenterVertically
                    ) {
                        Text(
                            text = "JAMES THEW ATELIER PASS",
                            style = MaterialTheme.typography.labelSmall.copy(
                                color = LuxuryGoldLight,
                                letterSpacing = 1.5.sp,
                                fontWeight = FontWeight.Bold
                            )
                        )
                        LuxuryBadge(
                            text = profile?.subscriptionPlan ?: uiState.userRole,
                            isVip = true
                        )
                    }
                    Spacer(modifier = Modifier.height(14.dp))
                    Text(
                        text = profile?.fullName?.ifBlank { "VIP Member" } ?: "VIP Member",
                        style = MaterialTheme.typography.headlineSmall.copy(
                            fontFamily = FontFamily.Serif,
                            color = LuxuryTextOnDark,
                            fontWeight = FontWeight.Bold
                        )
                    )
                    if (!profile?.email.isNullOrBlank()) {
                        Spacer(modifier = Modifier.height(4.dp))
                        Text(
                            text = profile?.email.orEmpty(),
                            style = MaterialTheme.typography.bodyMedium.copy(color = LuxuryTextMutedOnDark)
                        )
                    }
                    Spacer(modifier = Modifier.height(16.dp))
                    Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                        Button(
                            onClick = onOpenMyStudio,
                            shape = RoundedCornerShape(6.dp),
                            colors = ButtonDefaults.buttonColors(
                                containerColor = LuxuryGoldLight,
                                contentColor = LuxuryCharcoal
                            )
                        ) {
                            Text("My Studio", fontWeight = FontWeight.Bold, fontSize = 12.sp)
                        }
                        OutlinedButton(
                            onClick = onLogout,
                            shape = RoundedCornerShape(6.dp),
                            border = BorderStroke(1.dp, LuxuryGoldLight),
                            colors = ButtonDefaults.outlinedButtonColors(contentColor = LuxuryGoldLight)
                        ) {
                            Icon(
                                imageVector = Icons.AutoMirrored.Filled.Logout,
                                contentDescription = null,
                                modifier = Modifier.size(16.dp)
                            )
                            Spacer(modifier = Modifier.width(4.dp))
                            Text("Sign Out", fontWeight = FontWeight.Bold, fontSize = 12.sp)
                        }
                    }
                }
            }
        }

        // Member & Platform Tools (1 feature per row)
        item {
            LuxuryCard {
                Column(modifier = Modifier.padding(vertical = 8.dp)) {
                    Text(
                        text = "MEMBER & PLATFORM TOOLS",
                        style = MaterialTheme.typography.labelSmall.copy(
                            color = LuxuryGoldDark,
                            letterSpacing = 1.2.sp,
                            fontWeight = FontWeight.Bold
                        ),
                        modifier = Modifier.padding(horizontal = 16.dp, vertical = 8.dp)
                    )
                    AccountToolRow(
                        icon = Icons.Default.ManageAccounts,
                        title = "Account & Password",
                        subtitle = "Edit profile & change password",
                        onClick = onOpenAccountAndPassword
                    )
                    HorizontalDivider(color = LuxuryBorderLight, modifier = Modifier.padding(horizontal = 16.dp))
                    AccountToolRow(
                        icon = Icons.Default.WorkspacePremium,
                        title = "Renew VIP",
                        subtitle = "Extend your VIP membership",
                        accentColor = LuxuryGoldDark,
                        onClick = onOpenRenewVip
                    )
                    HorizontalDivider(color = LuxuryBorderLight, modifier = Modifier.padding(horizontal = 16.dp))
                    AccountToolRow(
                        icon = Icons.Default.HelpOutline,
                        title = "FAQs",
                        subtitle = "Frequently asked questions",
                        onClick = onOpenFaq
                    )
                    HorizontalDivider(color = LuxuryBorderLight, modifier = Modifier.padding(horizontal = 16.dp))
                    AccountToolRow(
                        icon = Icons.Default.RateReview,
                        title = "Feedback",
                        subtitle = "Send feedback to Chef James Thew",
                        onClick = onOpenFeedback
                    )
                    if (uiState.userRole.equals("ADMIN", ignoreCase = true)) {
                        HorizontalDivider(color = LuxuryBorderLight, modifier = Modifier.padding(horizontal = 16.dp))
                        AccountToolRow(
                            icon = Icons.Default.AdminPanelSettings,
                            title = "Admin Hub",
                            subtitle = "Manage platform & contests",
                            accentColor = LuxuryCharcoal,
                            isBadgeStyle = true,
                            onClick = onOpenAdminHub
                        )
                    }
                }
            }
        }
    }
}

@Composable
private fun AccountToolRow(
    icon: ImageVector,
    title: String,
    subtitle: String,
    accentColor: Color = LuxuryCharcoal,
    isBadgeStyle: Boolean = false,
    onClick: () -> Unit
) {
    Row(
        modifier = Modifier
            .fillMaxWidth()
            .clickable(onClick = onClick)
            .padding(horizontal = 16.dp, vertical = 14.dp),
        verticalAlignment = Alignment.CenterVertically
    ) {
        Surface(
            shape = RoundedCornerShape(8.dp),
            color = if (isBadgeStyle) LuxuryCharcoal else LuxuryGoldSoftBg,
            modifier = Modifier.size(38.dp)
        ) {
            Box(contentAlignment = Alignment.Center) {
                Icon(
                    imageVector = icon,
                    contentDescription = null,
                    tint = if (isBadgeStyle) LuxuryGoldLight else accentColor,
                    modifier = Modifier.size(20.dp)
                )
            }
        }
        Spacer(modifier = Modifier.width(14.dp))
        Column(modifier = Modifier.weight(1f)) {
            Text(
                text = title,
                style = MaterialTheme.typography.titleSmall.copy(
                    color = accentColor,
                    fontWeight = FontWeight.Bold
                )
            )
            Text(
                text = subtitle,
                style = MaterialTheme.typography.bodySmall.copy(color = LuxuryInkSecondary)
            )
        }
        Icon(
            imageVector = Icons.AutoMirrored.Filled.KeyboardArrowRight,
            contentDescription = null,
            tint = LuxuryTextMuted
        )
    }
}

@Composable
private fun SectionHeading(eyebrow: String, title: String) {
    Column(modifier = Modifier.padding(bottom = 4.dp)) {
        Text(
            text = eyebrow,
            style = MaterialTheme.typography.labelSmall.copy(
                color = LuxuryGoldDark,
                letterSpacing = 1.4.sp,
                fontWeight = FontWeight.Bold
            )
        )
        Text(
            text = title,
            style = MaterialTheme.typography.headlineSmall.copy(
                fontFamily = FontFamily.Serif,
                color = LuxuryInkPrimary,
                fontWeight = FontWeight.Bold
            )
        )
    }
}

@Composable
private fun EmptyOrErrorState(
    icon: androidx.compose.ui.graphics.vector.ImageVector,
    title: String,
    subtitle: String,
    actionLabel: String,
    onAction: () -> Unit
) {
    Column(
        modifier = Modifier
            .fillMaxSize()
            .padding(32.dp),
        horizontalAlignment = Alignment.CenterHorizontally,
        verticalArrangement = Arrangement.Center
    ) {
        Icon(
            imageVector = icon,
            contentDescription = null,
            tint = LuxuryGoldDark,
            modifier = Modifier.size(48.dp)
        )
        Spacer(modifier = Modifier.height(14.dp))
        Text(
            text = title,
            style = MaterialTheme.typography.titleLarge.copy(
                fontFamily = FontFamily.Serif,
                color = LuxuryInkPrimary,
                fontWeight = FontWeight.Bold
            )
        )
        Spacer(modifier = Modifier.height(8.dp))
        Text(
            text = subtitle,
            style = MaterialTheme.typography.bodyMedium.copy(color = LuxuryInkSecondary)
        )
        Spacer(modifier = Modifier.height(20.dp))
        LuxuryButton(
            text = actionLabel,
            onClick = onAction,
            modifier = Modifier.width(220.dp)
        )
    }
}
