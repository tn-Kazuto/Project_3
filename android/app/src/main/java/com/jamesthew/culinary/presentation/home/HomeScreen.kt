package com.jamesthew.culinary.presentation.home

import androidx.compose.foundation.BorderStroke
import androidx.compose.foundation.background
import androidx.compose.foundation.clickable
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.lazy.LazyColumn
import androidx.compose.foundation.lazy.LazyRow
import androidx.compose.foundation.lazy.items
import androidx.compose.foundation.lazy.rememberLazyListState
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.automirrored.filled.HelpOutline
import androidx.compose.material.icons.automirrored.filled.KeyboardArrowRight
import androidx.compose.material.icons.automirrored.filled.Login
import androidx.compose.material.icons.automirrored.filled.Logout
import androidx.compose.material.icons.filled.*
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.draw.clip
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.graphics.vector.ImageVector
import androidx.compose.ui.layout.ContentScale
import androidx.compose.ui.text.font.FontFamily
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.style.TextOverflow
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import androidx.compose.ui.window.Dialog
import androidx.compose.ui.window.DialogProperties
import androidx.lifecycle.Lifecycle
import androidx.lifecycle.LifecycleEventObserver
import androidx.lifecycle.compose.LocalLifecycleOwner
import coil.compose.AsyncImage
import com.jamesthew.culinary.core.i18n.AppLanguage
import com.jamesthew.culinary.core.i18n.LocalAppStrings
import com.jamesthew.culinary.core.theme.*
import com.jamesthew.culinary.data.remote.model.*
import com.jamesthew.culinary.presentation.common.LuxuryBadge
import com.jamesthew.culinary.presentation.common.LuxuryButton
import com.jamesthew.culinary.presentation.common.LuxuryCard
import com.jamesthew.culinary.presentation.common.LuxurySearchBar
import com.jamesthew.culinary.presentation.common.LuxuryTopBar
import com.jamesthew.culinary.presentation.recipe.BlurredCoverImage

@Composable
fun HomeScreen(
    viewModel: HomeViewModel,
    onNavigateToLogin: () -> Unit,
    onNavigateToRegister: () -> Unit,
    onOpenRecipeDetail: (recipeId: Int) -> Unit,
    onStartCookingMode: (recipeId: Int, title: String) -> Unit,
    onOpenMyStudio: (initialTab: Int) -> Unit,
    onOpenFaq: () -> Unit,
    onOpenFeedback: () -> Unit,
    onOpenAdminHub: () -> Unit,
    onOpenNotifications: () -> Unit,
    onOpenAccountAndPassword: () -> Unit,
    onOpenRenewVip: () -> Unit
) {
    val uiState by viewModel.uiState.collectAsState()
    val s = LocalAppStrings.current
    var selectedTip by remember { mutableStateOf<TipDto?>(null) }
    var contestToEnter by remember { mutableStateOf<ContestDto?>(null) }
    var contestToVote by remember { mutableStateOf<ContestDto?>(null) }

    val lifecycleOwner = LocalLifecycleOwner.current
    var hasResumedOnce by remember { mutableStateOf(false) }
    DisposableEffect(lifecycleOwner, uiState.userRole) {
        val observer = LifecycleEventObserver { _, event ->
            if (event == Lifecycle.Event.ON_RESUME) {
                if (uiState.userRole != null) {
                    viewModel.loadNotifications()
                    viewModel.loadUserProfile()
                }
                if (hasResumedOnce) {
                    viewModel.loadRecipes()
                    viewModel.loadTips()
                } else {
                    hasResumedOnce = true
                }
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
                    icon = { Icon(Icons.Default.RestaurantMenu, contentDescription = s.navRecipes) },
                    label = { Text(s.navRecipes, fontSize = 11.sp, fontWeight = FontWeight.SemiBold) },
                    colors = luxuryNavItemColors()
                )
                NavigationBarItem(
                    selected = uiState.selectedTab == 1,
                    onClick = { viewModel.selectTab(1) },
                    icon = { Icon(Icons.Default.Lightbulb, contentDescription = s.navTips) },
                    label = { Text(s.navTips, fontSize = 11.sp, fontWeight = FontWeight.SemiBold) },
                    colors = luxuryNavItemColors()
                )
                NavigationBarItem(
                    selected = uiState.selectedTab == 2,
                    onClick = { viewModel.selectTab(2) },
                    icon = { Icon(Icons.Default.EmojiEvents, contentDescription = s.navContests) },
                    label = { Text(s.navContests, fontSize = 11.sp, fontWeight = FontWeight.SemiBold) },
                    colors = luxuryNavItemColors()
                )
                NavigationBarItem(
                    selected = uiState.selectedTab == 3,
                    onClick = { viewModel.selectTab(3) },
                    icon = { Icon(Icons.Default.Person, contentDescription = s.navAccount) },
                    label = { Text(s.navAccount, fontSize = 11.sp, fontWeight = FontWeight.SemiBold) },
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
                    onSelectPage = viewModel::goToRecipePage,
                    onRetry = { viewModel.loadRecipes() },
                    onNavigateToLogin = onNavigateToLogin,
                    onOpenRecipeDetail = onOpenRecipeDetail,
                    onStartCookingMode = onStartCookingMode,
                    onOpenMyStudio = { onOpenMyStudio(0) }
                )
                1 -> TipsTab(
                    tips = uiState.tips,
                    searchQuery = uiState.tipSearchQuery,
                    languageCode = uiState.languageCode,
                    currentPage = uiState.tipPage,
                    totalPages = uiState.tipTotalPages,
                    totalItems = uiState.tipTotalCount,
                    isLoading = uiState.isTipsLoading,
                    canPostTip = uiState.userRole != null && !uiState.userRole.equals("CHEF", ignoreCase = true),
                    onSearchChange = viewModel::searchTips,
                    onSelectPage = viewModel::goToTipPage,
                    onRefresh = { viewModel.loadTips() },
                    onSelectTip = { selectedTip = it },
                    onOpenMyStudio = { onOpenMyStudio(1) }
                )
                2 -> ContestsTab(
                    contests = uiState.contests,
                    announcements = uiState.announcements,
                    searchQuery = uiState.contestSearchQuery,
                    languageCode = uiState.languageCode,
                    isLoading = uiState.isLoading,
                    actionMessage = uiState.actionMessage,
                    onSearchChange = viewModel::searchContests,
                    onRefresh = {
                        viewModel.loadContests()
                        viewModel.loadAnnouncements()
                    },
                    onEnterContest = {
                        viewModel.clearContestModalState()
                        contestToEnter = it
                    },
                    onVoteContest = { contest ->
                        viewModel.clearContestModalState()
                        contestToVote = contest
                        viewModel.loadCommunityEntries(contest.contestId, orderByVotes = true)
                    }
                )
                3 -> AccountTab(
                    uiState = uiState,
                    onNavigateToLogin = onNavigateToLogin,
                    onNavigateToRegister = onNavigateToRegister,
                    onLogout = viewModel::logout,
                    onOpenMyStudio = { onOpenMyStudio(0) },
                    onOpenAccountAndPassword = onOpenAccountAndPassword,
                    onOpenRenewVip = onOpenRenewVip,
                    onOpenFeedback = onOpenFeedback,
                    onOpenFaq = onOpenFaq,
                    onOpenAdminHub = onOpenAdminHub,
                    onSelectLanguage = viewModel::selectLanguage
                )
            }
        }
    }

    contestToEnter?.let { contest ->
        SubmitContestEntryDialog(
            contest = contest,
            isAuthenticated = uiState.userRole != null,
            userProfile = uiState.userProfile,
            isSubmitting = uiState.isSubmittingEntry,
            errorMessage = uiState.contestModalError,
            onDismiss = {
                viewModel.clearContestModalState()
                contestToEnter = null
            },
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
            sortByVotes = uiState.votingSortByVotes,
            isAuthenticated = uiState.userRole != null,
            feedbackMessage = uiState.votingFeedbackMessage,
            feedbackIsError = uiState.votingFeedbackIsError,
            onToggleSort = { orderByVotes ->
                viewModel.loadCommunityEntries(contest.contestId, orderByVotes = orderByVotes)
            },
            onDismiss = {
                viewModel.clearContestModalState()
                contestToVote = null
            },
            onOpenSubmit = {
                contestToVote = null
                viewModel.clearContestModalState()
                contestToEnter = contest
            },
            onVote = { entryId, guestEmail -> viewModel.voteContestEntry(entryId, guestEmail) }
        )
    }

    selectedTip?.let { tip ->
        TipDetailDialog(
            tip = tip,
            onDismiss = { selectedTip = null }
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
    onSelectPage: (Int) -> Unit,
    onRetry: () -> Unit,
    onNavigateToLogin: () -> Unit,
    onOpenRecipeDetail: (Int) -> Unit,
    onStartCookingMode: (Int, String) -> Unit,
    onOpenMyStudio: () -> Unit
) {
    val s = LocalAppStrings.current
    val listState = rememberLazyListState()
    LaunchedEffect(uiState.recipePage) {
        if (listState.firstVisibleItemIndex > 0 || listState.firstVisibleItemScrollOffset > 0) {
            listState.animateScrollToItem(0)
        }
    }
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
                        text = when (uiState.userRole?.uppercase()) {
                            "ADMIN" -> "Chef Executive James Thew"
                            "MEMBER", "USER" -> uiState.userProfile?.fullName?.ifBlank { s.vipMemberDefault } ?: s.vipMemberDefault
                            else -> s.guestExplorer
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
                            s.welcomeAuthSubtitle
                        } else {
                            s.welcomeGuestSubtitle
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
                        Text(s.signIn, fontWeight = FontWeight.Bold, fontSize = 12.sp)
                    }
                } else {
                    Spacer(modifier = Modifier.width(8.dp))
                    Button(
                        onClick = onOpenMyStudio,
                        shape = RoundedCornerShape(6.dp),
                        colors = ButtonDefaults.buttonColors(
                            containerColor = LuxuryGoldLight,
                            contentColor = LuxuryCharcoal
                        ),
                        contentPadding = PaddingValues(horizontal = 12.dp, vertical = 6.dp)
                    ) {
                        Text(s.quickPostBtn, fontWeight = FontWeight.Bold, fontSize = 12.sp)
                    }
                }
            }
        }

        // Search Field with Voice Recognition
        LuxurySearchBar(
            value = uiState.searchQuery,
            onValueChange = onSearchChange,
            placeholder = s.searchPlaceholder,
            languageCode = uiState.languageCode,
            modifier = Modifier.padding(horizontal = 16.dp)
        )

        // Access Tier Filter Row (guests see VIP recipes as locked previews)
        Row(
            modifier = Modifier
                .fillMaxWidth()
                .padding(horizontal = 16.dp, vertical = 8.dp),
            horizontalArrangement = Arrangement.spacedBy(8.dp)
        ) {
            listOf("ALL" to s.filterAll, "FREE" to s.filterFree, "VIP" to s.filterVip).forEach { (key, label) ->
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

        // Category Filter Row
        if (uiState.categories.isNotEmpty()) {
            LazyRow(
                modifier = Modifier.fillMaxWidth(),
                contentPadding = PaddingValues(horizontal = 16.dp, vertical = 4.dp),
                horizontalArrangement = Arrangement.spacedBy(8.dp)
            ) {
                item {
                    CategoryPill(
                        label = s.allCategories,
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
                    title = s.unableLoadRecipes,
                    subtitle = uiState.error,
                    actionLabel = s.retry,
                    onAction = onRetry
                )
            }
            uiState.recipes.isEmpty() -> {
                EmptyOrErrorState(
                    icon = Icons.Default.RestaurantMenu,
                    title = s.noRecipesTitle,
                    subtitle = s.noRecipesSubtitle,
                    actionLabel = s.showAll,
                    onAction = {
                        onSearchChange("")
                        onSelectAccessTier("ALL")
                        onSelectCategory(null)
                    }
                )
            }
            else -> {
                LazyColumn(
                    state = listState,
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
                    if (uiState.recipeTotalPages > 1) {
                        item(key = "recipes_pagination") {
                            LuxuryPaginationBar(
                                currentPage = uiState.recipePage,
                                totalPages = uiState.recipeTotalPages,
                                totalItems = uiState.recipeTotalCount,
                                isLoading = uiState.isLoading,
                                onSelectPage = onSelectPage
                            )
                        }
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
    val s = LocalAppStrings.current
    LuxuryCard(onClick = onOpenDetail) {
        Column {
            val cover = recipe.coverImageUrl
            if (!cover.isNullOrBlank()) {
                BlurredCoverImage(
                    imageUrl = cover,
                    contentDescription = recipe.title,
                    isLocked = recipe.isLocked,
                    modifier = Modifier
                        .fillMaxWidth()
                        .height(190.dp)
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
                    Row(
                        horizontalArrangement = Arrangement.spacedBy(6.dp),
                        verticalAlignment = Alignment.CenterVertically
                    ) {
                        if (recipe.hasVideoContent) {
                            Icon(
                                imageVector = Icons.Default.PlayCircleOutline,
                                contentDescription = "Includes video",
                                tint = LuxuryGoldDark,
                                modifier = Modifier.size(18.dp)
                            )
                        }
                        if (recipe.isLocked) {
                            Icon(
                                imageVector = Icons.Default.Lock,
                                contentDescription = "Members only",
                                tint = LuxuryGoldDark,
                                modifier = Modifier.size(16.dp)
                            )
                        }
                        LuxuryBadge(
                            text = if (recipe.isFree) s.freeLabel else s.vipMembersLabel,
                            isVip = !recipe.isFree
                        )
                    }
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
                            text = s.details,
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
                            text = s.cookNow,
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
    searchQuery: String,
    languageCode: String,
    currentPage: Int,
    totalPages: Int,
    totalItems: Int,
    isLoading: Boolean,
    canPostTip: Boolean,
    onSearchChange: (String) -> Unit,
    onSelectPage: (Int) -> Unit,
    onRefresh: () -> Unit,
    onSelectTip: (TipDto) -> Unit,
    onOpenMyStudio: () -> Unit
) {
    val s = LocalAppStrings.current
    val listState = rememberLazyListState()
    LaunchedEffect(currentPage) {
        if (listState.firstVisibleItemIndex > 0 || listState.firstVisibleItemScrollOffset > 0) {
            listState.animateScrollToItem(0)
        }
    }
    Column(modifier = Modifier.fillMaxSize()) {
        LuxurySearchBar(
            value = searchQuery,
            onValueChange = onSearchChange,
            placeholder = s.tipsSearchPlaceholder,
            languageCode = languageCode,
            modifier = Modifier.padding(start = 16.dp, end = 16.dp, top = 12.dp, bottom = 4.dp)
        )
        when {
            isLoading && tips.isEmpty() -> {
                Box(modifier = Modifier.fillMaxSize(), contentAlignment = Alignment.Center) {
                    CircularProgressIndicator(color = LuxuryGoldDark)
                }
            }
            tips.isEmpty() -> {
                EmptyOrErrorState(
                    icon = Icons.Default.Lightbulb,
                    title = s.noTipsTitle,
                    subtitle = s.noTipsSubtitle,
                    actionLabel = if (searchQuery.isNotBlank()) s.showAll else s.refresh,
                    onAction = if (searchQuery.isNotBlank()) ({ onSearchChange("") }) else onRefresh
                )
            }
            else -> {
                LazyColumn(
                    state = listState,
                    modifier = Modifier.fillMaxSize(),
                    contentPadding = PaddingValues(16.dp),
                    verticalArrangement = Arrangement.spacedBy(12.dp)
                ) {
                    item {
                        Row(
                            modifier = Modifier.fillMaxWidth(),
                            horizontalArrangement = Arrangement.SpaceBetween,
                            verticalAlignment = Alignment.CenterVertically
                        ) {
                            Box(modifier = Modifier.weight(1f)) {
                                SectionHeading(
                                    eyebrow = s.tipsEyebrow,
                                    title = s.tipsTitle
                                )
                            }
                            if (canPostTip) {
                                Spacer(modifier = Modifier.width(8.dp))
                                Button(
                                    onClick = onOpenMyStudio,
                                    shape = RoundedCornerShape(6.dp),
                                    colors = ButtonDefaults.buttonColors(
                                        containerColor = LuxuryCharcoal,
                                        contentColor = LuxuryGoldLight
                                    ),
                                    contentPadding = PaddingValues(horizontal = 12.dp, vertical = 6.dp)
                                ) {
                                    Text(s.quickPostBtn, fontWeight = FontWeight.Bold, fontSize = 12.sp)
                                }
                            }
                        }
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
                    if (totalPages > 1) {
                        item(key = "tips_pagination") {
                            LuxuryPaginationBar(
                                currentPage = currentPage,
                                totalPages = totalPages,
                                totalItems = totalItems,
                                isLoading = isLoading,
                                onSelectPage = onSelectPage
                            )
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
    searchQuery: String,
    languageCode: String,
    isLoading: Boolean,
    actionMessage: String?,
    onSearchChange: (String) -> Unit,
    onRefresh: () -> Unit,
    onEnterContest: (ContestDto) -> Unit,
    onVoteContest: (ContestDto) -> Unit
) {
    val s = LocalAppStrings.current
    val trimmedQuery = searchQuery.trim()
    val filteredContests = remember(contests, trimmedQuery) {
        if (trimmedQuery.isEmpty()) contests
        else contests.filter {
            it.title.contains(trimmedQuery, ignoreCase = true) ||
                it.description.contains(trimmedQuery, ignoreCase = true) ||
                it.contestType.contains(trimmedQuery, ignoreCase = true)
        }
    }
    val filteredAnnouncements = remember(announcements, trimmedQuery) {
        if (trimmedQuery.isEmpty()) announcements
        else announcements.filter {
            it.title.contains(trimmedQuery, ignoreCase = true) ||
                it.content.contains(trimmedQuery, ignoreCase = true) ||
                (it.winnerName?.contains(trimmedQuery, ignoreCase = true) == true) ||
                (it.contestTitle?.contains(trimmedQuery, ignoreCase = true) == true)
        }
    }

    if (isLoading && contests.isEmpty() && announcements.isEmpty()) {
        Box(modifier = Modifier.fillMaxSize(), contentAlignment = Alignment.Center) {
            CircularProgressIndicator(color = LuxuryGoldDark)
        }
        return
    }

    Column(modifier = Modifier.fillMaxSize()) {
        LuxurySearchBar(
            value = searchQuery,
            onValueChange = onSearchChange,
            placeholder = s.contestsSearchPlaceholder,
            languageCode = languageCode,
            modifier = Modifier.padding(start = 16.dp, end = 16.dp, top = 12.dp, bottom = 4.dp)
        )

        if (filteredContests.isEmpty() && filteredAnnouncements.isEmpty()) {
            EmptyOrErrorState(
                icon = Icons.Default.EmojiEvents,
                title = s.noContestsEmptyTitle,
                subtitle = s.noContestsEmptySubtitle,
                actionLabel = if (trimmedQuery.isNotEmpty()) s.showAll else s.refresh,
                onAction = if (trimmedQuery.isNotEmpty()) ({ onSearchChange("") }) else onRefresh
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
                    eyebrow = s.contestsEyebrow,
                    title = s.contestsTitle
                )
            }
            if (filteredContests.isEmpty()) {
                item {
                    Text(
                        text = s.noContestsYet,
                        style = MaterialTheme.typography.bodyMedium.copy(color = LuxuryInkSecondary)
                    )
                }
            } else {
                items(filteredContests, key = { "contest_${it.contestId}" }) { contest ->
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
                                text = if (contest.isActive) s.activeLabel else s.closedLabel,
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
                            text = "${s.entriesLabel}: ${contest.entryCount}",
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
                                    Text(s.enterContest, fontSize = 12.sp, fontWeight = FontWeight.Bold)
                                }
                            }
                            OutlinedButton(
                                onClick = { onVoteContest(contest) },
                                modifier = Modifier.weight(1f).height(40.dp),
                                shape = RoundedCornerShape(6.dp),
                                border = BorderStroke(1.dp, LuxuryGoldDark),
                                colors = ButtonDefaults.outlinedButtonColors(contentColor = LuxuryCharcoal)
                            ) {
                                Text(s.voteEntries, fontSize = 12.sp, fontWeight = FontWeight.Bold)
                            }
                        }
                    }
                }
            }
        }

        item {
            Spacer(modifier = Modifier.height(6.dp))
            SectionHeading(
                eyebrow = s.hallOfFameEyebrow,
                title = s.winnerAnnouncementsTitle
            )
        }
        if (filteredAnnouncements.isEmpty()) {
            item {
                Text(
                    text = s.noAnnouncementsYet,
                    style = MaterialTheme.typography.bodyMedium.copy(color = LuxuryInkSecondary)
                )
            }
        } else {
            items(filteredAnnouncements, key = { "announcement_${it.announcementId}" }) { ann ->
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
    onOpenAdminHub: () -> Unit,
    onSelectLanguage: (String) -> Unit
) {
    val s = LocalAppStrings.current
    var showLanguageDialog by remember { mutableStateOf(false) }

    if (showLanguageDialog) {
        LanguagePickerDialog(
            selectedLanguageCode = uiState.languageCode,
            onSelectLanguage = { code ->
                onSelectLanguage(code)
                showLanguageDialog = false
            },
            onDismiss = { showLanguageDialog = false }
        )
    }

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
                            text = s.joinVipTitle,
                            style = MaterialTheme.typography.titleLarge.copy(
                                fontFamily = FontFamily.Serif,
                                color = LuxuryInkPrimary,
                                fontWeight = FontWeight.Bold
                            )
                        )
                        Text(
                            text = s.joinVipSubtitle,
                            style = MaterialTheme.typography.bodyMedium.copy(color = LuxuryInkSecondary)
                        )
                        LuxuryButton(text = s.signIn, onClick = onNavigateToLogin)
                        LuxuryButton(
                            text = s.registerVipBtn,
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
                    ) { Text(s.faqsTitle, fontWeight = FontWeight.Bold) }
                    OutlinedButton(
                        onClick = onOpenFeedback,
                        modifier = Modifier.weight(1f),
                        border = BorderStroke(1.dp, LuxuryCharcoal),
                        colors = ButtonDefaults.outlinedButtonColors(contentColor = LuxuryCharcoal)
                    ) { Text(s.feedbackTitle, fontWeight = FontWeight.Bold) }
                }
            }
            item {
                LuxuryCard {
                    AccountToolRow(
                        icon = Icons.Default.Language,
                        title = s.languageTitle,
                        subtitle = s.currentLanguageName,
                        onClick = { showLanguageDialog = true }
                    )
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
                        text = profile?.fullName?.ifBlank { s.vipMemberDefault } ?: s.vipMemberDefault,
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
                            Text(s.myStudioBtn, fontWeight = FontWeight.Bold, fontSize = 12.sp)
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
                            Text(s.signOut, fontWeight = FontWeight.Bold, fontSize = 12.sp)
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
                        text = s.memberToolsHeading,
                        style = MaterialTheme.typography.labelSmall.copy(
                            color = LuxuryGoldDark,
                            letterSpacing = 1.2.sp,
                            fontWeight = FontWeight.Bold
                        ),
                        modifier = Modifier.padding(horizontal = 16.dp, vertical = 8.dp)
                    )
                    AccountToolRow(
                        icon = Icons.Default.EditNote,
                        title = if (uiState.userRole.equals("CHEF", ignoreCase = true)) {
                            s.myRecipesOnlyTitle
                        } else {
                            s.myRecipesAndTipsTitle
                        },
                        subtitle = s.myRecipesAndTipsSubtitle,
                        accentColor = LuxuryGoldDark,
                        onClick = onOpenMyStudio
                    )
                    HorizontalDivider(color = LuxuryBorderLight, modifier = Modifier.padding(horizontal = 16.dp))
                    AccountToolRow(
                        icon = Icons.Default.ManageAccounts,
                        title = s.accountAndPasswordTitle,
                        subtitle = s.accountAndPasswordSubtitle,
                        onClick = onOpenAccountAndPassword
                    )
                    HorizontalDivider(color = LuxuryBorderLight, modifier = Modifier.padding(horizontal = 16.dp))
                    AccountToolRow(
                        icon = Icons.Default.WorkspacePremium,
                        title = s.renewVipTitle,
                        subtitle = s.renewVipSubtitle,
                        accentColor = LuxuryGoldDark,
                        onClick = onOpenRenewVip
                    )
                    HorizontalDivider(color = LuxuryBorderLight, modifier = Modifier.padding(horizontal = 16.dp))
                    AccountToolRow(
                        icon = Icons.AutoMirrored.Filled.HelpOutline,
                        title = s.faqsTitle,
                        subtitle = s.faqsSubtitle,
                        onClick = onOpenFaq
                    )
                    HorizontalDivider(color = LuxuryBorderLight, modifier = Modifier.padding(horizontal = 16.dp))
                    AccountToolRow(
                        icon = Icons.Default.RateReview,
                        title = s.feedbackTitle,
                        subtitle = s.feedbackSubtitle,
                        onClick = onOpenFeedback
                    )
                    HorizontalDivider(color = LuxuryBorderLight, modifier = Modifier.padding(horizontal = 16.dp))
                    AccountToolRow(
                        icon = Icons.Default.Language,
                        title = s.languageTitle,
                        subtitle = s.currentLanguageName,
                        onClick = { showLanguageDialog = true }
                    )
                    if (uiState.userRole.equals("ADMIN", ignoreCase = true)) {
                        HorizontalDivider(color = LuxuryBorderLight, modifier = Modifier.padding(horizontal = 16.dp))
                        AccountToolRow(
                            icon = Icons.Default.AdminPanelSettings,
                            title = s.adminHubTitle,
                            subtitle = s.adminHubSubtitle,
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
private fun LanguagePickerDialog(
    selectedLanguageCode: String,
    onSelectLanguage: (String) -> Unit,
    onDismiss: () -> Unit
) {
    val s = LocalAppStrings.current
    Dialog(
        onDismissRequest = onDismiss,
        properties = DialogProperties(usePlatformDefaultWidth = false)
    ) {
        Surface(
            modifier = Modifier.fillMaxWidth(0.90f),
            shape = RoundedCornerShape(14.dp),
            color = LuxuryAlabaster,
            border = BorderStroke(1.dp, LuxuryGold.copy(alpha = 0.75f)),
            shadowElevation = 12.dp
        ) {
            Column(modifier = Modifier.fillMaxWidth()) {
                // Charcoal + Gold Header
                Row(
                    modifier = Modifier
                        .fillMaxWidth()
                        .background(LuxuryCharcoal)
                        .padding(horizontal = 18.dp, vertical = 14.dp),
                    verticalAlignment = Alignment.CenterVertically
                ) {
                    Surface(
                        shape = RoundedCornerShape(8.dp),
                        color = LuxuryGold.copy(alpha = 0.16f),
                        border = BorderStroke(1.dp, LuxuryGold.copy(alpha = 0.5f)),
                        modifier = Modifier.size(38.dp)
                    ) {
                        Box(contentAlignment = Alignment.Center) {
                            Icon(
                                imageVector = Icons.Default.Language,
                                contentDescription = null,
                                tint = LuxuryGoldLight,
                                modifier = Modifier.size(20.dp)
                            )
                        }
                    }
                    Spacer(modifier = Modifier.width(12.dp))
                    Column(modifier = Modifier.weight(1f)) {
                        Text(
                            text = s.languageHeading,
                            style = MaterialTheme.typography.labelSmall.copy(
                                color = LuxuryGoldLight,
                                fontWeight = FontWeight.Bold,
                                letterSpacing = 1.2.sp,
                                fontSize = 10.sp
                            )
                        )
                        Text(
                            text = s.chooseLanguageTitle,
                            style = MaterialTheme.typography.titleMedium.copy(
                                fontFamily = FontFamily.Serif,
                                color = LuxuryTextOnDark,
                                fontWeight = FontWeight.Bold
                            )
                        )
                    }
                    IconButton(onClick = onDismiss) {
                        Icon(Icons.Default.Close, contentDescription = s.close, tint = LuxuryTextOnDark)
                    }
                }

                HorizontalDivider(color = LuxuryGold, thickness = 1.dp)

                // Language Options
                Column(
                    modifier = Modifier
                        .fillMaxWidth()
                        .padding(16.dp),
                    verticalArrangement = Arrangement.spacedBy(10.dp)
                ) {
                    AppLanguage.entries.forEach { lang ->
                        val isSelected = selectedLanguageCode == lang.code
                        Surface(
                            onClick = { onSelectLanguage(lang.code) },
                            modifier = Modifier.fillMaxWidth(),
                            shape = RoundedCornerShape(10.dp),
                            color = if (isSelected) LuxuryCharcoal else LuxuryCardWhite,
                            border = BorderStroke(
                                width = if (isSelected) 1.5.dp else 1.dp,
                                color = if (isSelected) LuxuryGold else LuxuryBorderLight
                            ),
                            shadowElevation = if (isSelected) 3.dp else 1.dp
                        ) {
                            Row(
                                modifier = Modifier.padding(horizontal = 14.dp, vertical = 14.dp),
                                verticalAlignment = Alignment.CenterVertically
                            ) {
                                Surface(
                                    shape = RoundedCornerShape(6.dp),
                                    color = if (isSelected) LuxuryGold else LuxuryGoldSoftBg,
                                    modifier = Modifier.size(38.dp)
                                ) {
                                    Box(contentAlignment = Alignment.Center) {
                                        Text(
                                            text = lang.code.uppercase(),
                                            style = MaterialTheme.typography.labelMedium.copy(
                                                color = if (isSelected) LuxuryCharcoal else LuxuryGoldDark,
                                                fontWeight = FontWeight.Bold,
                                                letterSpacing = 0.8.sp
                                            )
                                        )
                                    }
                                }
                                Spacer(modifier = Modifier.width(12.dp))
                                Column(modifier = Modifier.weight(1f)) {
                                    Text(
                                        text = lang.label,
                                        style = MaterialTheme.typography.titleSmall.copy(
                                            fontFamily = FontFamily.Serif,
                                            color = if (isSelected) LuxuryGoldLight else LuxuryInkPrimary,
                                            fontWeight = FontWeight.Bold
                                        )
                                    )
                                    Text(
                                        text = lang.subtitle,
                                        style = MaterialTheme.typography.bodySmall.copy(
                                            color = if (isSelected) LuxuryTextMutedOnDark else LuxuryInkSecondary,
                                            fontSize = 12.sp
                                        )
                                    )
                                }
                                if (isSelected) {
                                    Icon(
                                        imageVector = Icons.Default.CheckCircle,
                                        contentDescription = null,
                                        tint = LuxuryGoldLight,
                                        modifier = Modifier.size(22.dp)
                                    )
                                } else {
                                    Icon(
                                        imageVector = Icons.Default.RadioButtonUnchecked,
                                        contentDescription = null,
                                        tint = LuxuryBorderLight,
                                        modifier = Modifier.size(22.dp)
                                    )
                                }
                            }
                        }
                    }
                }

                HorizontalDivider(color = LuxuryBorderLight)

                // Footer
                Box(
                    modifier = Modifier
                        .fillMaxWidth()
                        .background(LuxuryCardWhite)
                        .padding(horizontal = 16.dp, vertical = 12.dp)
                ) {
                    Button(
                        onClick = onDismiss,
                        modifier = Modifier.fillMaxWidth().height(44.dp),
                        shape = RoundedCornerShape(8.dp),
                        colors = ButtonDefaults.buttonColors(
                            containerColor = LuxuryCharcoal,
                            contentColor = LuxuryTextOnDark
                        )
                    ) {
                        Text(s.close, fontWeight = FontWeight.Bold, fontSize = 13.sp)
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

private fun buildPaginationItems(currentPage: Int, totalPages: Int): List<Int?> {
    if (totalPages <= 5) return (1..totalPages).toList()
    val pages = sortedSetOf(1, totalPages)
    val start = maxOf(2, currentPage - 1)
    val end = minOf(totalPages - 1, currentPage + 1)
    for (p in start..end) pages.add(p)
    val result = mutableListOf<Int?>()
    var prev: Int? = null
    for (p in pages) {
        if (prev != null && p - prev > 1) result.add(null)
        result.add(p)
        prev = p
    }
    return result
}

@Composable
private fun LuxuryPaginationBar(
    currentPage: Int,
    totalPages: Int,
    totalItems: Int,
    isLoading: Boolean,
    onSelectPage: (Int) -> Unit
) {
    if (totalPages <= 1) return
    val s = LocalAppStrings.current
    val pageItems = remember(currentPage, totalPages) {
        buildPaginationItems(currentPage, totalPages)
    }

    Surface(
        modifier = Modifier
            .fillMaxWidth()
            .padding(top = 2.dp, bottom = 8.dp),
        shape = RoundedCornerShape(8.dp),
        color = LuxuryCanvasSecondary,
        border = BorderStroke(1.dp, LuxuryBorderLight)
    ) {
        Column(
            modifier = Modifier
                .fillMaxWidth()
                .padding(horizontal = 10.dp, vertical = 8.dp),
            horizontalAlignment = Alignment.CenterHorizontally,
            verticalArrangement = Arrangement.spacedBy(6.dp)
        ) {
            Text(
                text = "${s.pageLabel} $currentPage / $totalPages · $totalItems ${s.itemsTotalLabel}",
                style = MaterialTheme.typography.labelSmall.copy(
                    color = LuxuryInkSecondary,
                    fontWeight = FontWeight.Medium,
                    fontSize = 11.5.sp
                )
            )

            Row(
                modifier = Modifier.fillMaxWidth(),
                horizontalArrangement = Arrangement.Center,
                verticalAlignment = Alignment.CenterVertically
            ) {
                val canGoPrev = currentPage > 1 && !isLoading
                Surface(
                    onClick = { if (canGoPrev) onSelectPage(currentPage - 1) },
                    enabled = canGoPrev,
                    shape = RoundedCornerShape(6.dp),
                    color = if (canGoPrev) LuxuryAlabaster else LuxuryCanvasSecondary,
                    border = BorderStroke(1.dp, if (canGoPrev) LuxuryBorderLight else LuxuryBorderLight.copy(alpha = 0.5f))
                ) {
                    Row(
                        modifier = Modifier.padding(horizontal = 8.dp, vertical = 5.dp),
                        verticalAlignment = Alignment.CenterVertically
                    ) {
                        Icon(
                            imageVector = Icons.Default.ChevronLeft,
                            contentDescription = s.prevPage,
                            tint = if (canGoPrev) LuxuryInkPrimary else LuxuryInkSecondary.copy(alpha = 0.4f),
                            modifier = Modifier.size(14.dp)
                        )
                        Spacer(modifier = Modifier.width(2.dp))
                        Text(
                            text = s.prevPage,
                            style = MaterialTheme.typography.labelSmall.copy(
                                fontWeight = FontWeight.SemiBold,
                                color = if (canGoPrev) LuxuryInkPrimary else LuxuryInkSecondary.copy(alpha = 0.4f),
                                fontSize = 11.5.sp
                            )
                        )
                    }
                }

                Spacer(modifier = Modifier.width(4.dp))

                pageItems.forEach { item ->
                    if (item == null) {
                        Text(
                            text = "...",
                            style = MaterialTheme.typography.labelSmall.copy(
                                color = LuxuryInkSecondary,
                                fontSize = 11.5.sp
                            ),
                            modifier = Modifier.padding(horizontal = 2.dp)
                        )
                    } else {
                        val selected = item == currentPage
                        Surface(
                            onClick = { if (!selected && !isLoading) onSelectPage(item) },
                            enabled = !selected && !isLoading,
                            shape = RoundedCornerShape(6.dp),
                            color = if (selected) LuxuryCharcoal else LuxuryAlabaster,
                            border = BorderStroke(1.dp, if (selected) LuxuryGold else LuxuryBorderLight),
                            modifier = Modifier.padding(horizontal = 1.5.dp)
                        ) {
                            Box(
                                modifier = Modifier
                                    .defaultMinSize(minWidth = 28.dp, minHeight = 28.dp)
                                    .padding(horizontal = 6.dp, vertical = 4.dp),
                                contentAlignment = Alignment.Center
                            ) {
                                Text(
                                    text = item.toString(),
                                    style = MaterialTheme.typography.labelSmall.copy(
                                        fontWeight = if (selected) FontWeight.Bold else FontWeight.Medium,
                                        color = if (selected) LuxuryGold else LuxuryInkPrimary,
                                        fontSize = 11.5.sp
                                    )
                                )
                            }
                        }
                    }
                }

                Spacer(modifier = Modifier.width(4.dp))

                val canGoNext = currentPage < totalPages && !isLoading
                Surface(
                    onClick = { if (canGoNext) onSelectPage(currentPage + 1) },
                    enabled = canGoNext,
                    shape = RoundedCornerShape(6.dp),
                    color = if (canGoNext) LuxuryAlabaster else LuxuryCanvasSecondary,
                    border = BorderStroke(1.dp, if (canGoNext) LuxuryBorderLight else LuxuryBorderLight.copy(alpha = 0.5f))
                ) {
                    Row(
                        modifier = Modifier.padding(horizontal = 8.dp, vertical = 5.dp),
                        verticalAlignment = Alignment.CenterVertically
                    ) {
                        Text(
                            text = s.nextPage,
                            style = MaterialTheme.typography.labelSmall.copy(
                                fontWeight = FontWeight.SemiBold,
                                color = if (canGoNext) LuxuryInkPrimary else LuxuryInkSecondary.copy(alpha = 0.4f),
                                fontSize = 11.5.sp
                            )
                        )
                        Spacer(modifier = Modifier.width(2.dp))
                        Icon(
                            imageVector = Icons.Default.ChevronRight,
                            contentDescription = s.nextPage,
                            tint = if (canGoNext) LuxuryInkPrimary else LuxuryInkSecondary.copy(alpha = 0.4f),
                            modifier = Modifier.size(14.dp)
                        )
                    }
                }
            }
        }
    }
}
