package com.jamesthew.culinary.presentation.studio

import androidx.compose.foundation.BorderStroke
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.lazy.LazyColumn
import androidx.compose.foundation.lazy.items
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.automirrored.filled.ArrowBack
import androidx.compose.material.icons.filled.*
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.draw.clip
import androidx.compose.ui.layout.ContentScale
import androidx.compose.ui.text.font.FontFamily
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.style.TextOverflow
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import coil.compose.AsyncImage
import com.jamesthew.culinary.core.i18n.LocalAppStrings
import com.jamesthew.culinary.core.network.resolveMediaUrl
import com.jamesthew.culinary.core.theme.*
import com.jamesthew.culinary.data.remote.model.*
import com.jamesthew.culinary.presentation.common.LuxuryBadge
import com.jamesthew.culinary.presentation.common.LuxuryButton
import com.jamesthew.culinary.presentation.common.LuxuryCard
import com.jamesthew.culinary.presentation.common.LuxuryTopBar
import com.jamesthew.culinary.presentation.home.TipDetailDialog
import com.jamesthew.culinary.presentation.home.formatShortDate

@Composable
fun MyRecipesScreen(
    viewModel: MyRecipesViewModel,
    initialTab: Int = 0,
    onBack: () -> Unit,
    onOpenRecipeDetail: (Int) -> Unit
) {
    val uiState by viewModel.uiState.collectAsState()
    val s = LocalAppStrings.current

    var activeTab by remember(initialTab) { mutableStateOf(initialTab.coerceIn(0, 1)) }
    LaunchedEffect(uiState.canManageTips) {
        if (!uiState.canManageTips && activeTab != 0) {
            activeTab = 0
        }
    }

    var showRecipeModal by remember { mutableStateOf(false) }
    var editingRecipe by remember { mutableStateOf<RecipeDto?>(null) }

    var showTipModal by remember { mutableStateOf(false) }
    var editingTip by remember { mutableStateOf<TipDto?>(null) }
    var previewTip by remember { mutableStateOf<TipDto?>(null) }

    var recipePendingDelete by remember { mutableStateOf<RecipeDto?>(null) }
    var tipPendingDelete by remember { mutableStateOf<TipDto?>(null) }

    val effectiveTab = if (uiState.canManageTips) activeTab else 0

    Scaffold(
        topBar = {
            LuxuryTopBar(
                title = if (uiState.isAdmin) s.studioAdminTitle else s.studioTitle,
                subtitle = s.studioEyebrow,
                navigationIcon = {
                    IconButton(onClick = onBack) {
                        Icon(
                            imageVector = Icons.AutoMirrored.Filled.ArrowBack,
                            contentDescription = "Back",
                            tint = LuxuryTextOnDark
                        )
                    }
                },
                actions = {
                    IconButton(onClick = { viewModel.loadAll() }) {
                        Icon(
                            imageVector = Icons.Default.Refresh,
                            contentDescription = s.refresh,
                            tint = LuxuryGoldLight
                        )
                    }
                }
            )
        },
        containerColor = LuxuryAlabaster
    ) { paddingValues ->
        Column(
            modifier = Modifier
                .fillMaxSize()
                .padding(paddingValues)
        ) {
            // Charcoal + Gold Repertoire Header Banner (mirrors Web PageBanner)
            StudioHeaderBanner(
                uiState = uiState,
                activeTab = effectiveTab,
                onAddClick = {
                    viewModel.clearStatusMessage()
                    viewModel.clearUploadError()
                    viewModel.clearVideoUploadError()
                    if (effectiveTab == 0) {
                        editingRecipe = null
                        showRecipeModal = true
                    } else {
                        editingTip = null
                        showTipModal = true
                    }
                }
            )

            // Tabs: My Recipes | My Tips (Chef accounts only see Recipes)
            if (uiState.canManageTips) {
                TabRow(
                    selectedTabIndex = effectiveTab,
                    containerColor = LuxuryCardWhite,
                    contentColor = LuxuryCharcoal
                ) {
                    Tab(
                        selected = effectiveTab == 0,
                        onClick = { activeTab = 0 },
                        text = {
                            Text(
                                text = "${s.myRecipesTab} (${uiState.recipes.size})",
                                fontWeight = FontWeight.Bold,
                                color = if (effectiveTab == 0) LuxuryCharcoal else LuxuryInkSecondary
                            )
                        }
                    )
                    Tab(
                        selected = effectiveTab == 1,
                        onClick = { activeTab = 1 },
                        text = {
                            Text(
                                text = "${s.myTipsTab} (${uiState.tips.size})",
                                fontWeight = FontWeight.Bold,
                                color = if (effectiveTab == 1) LuxuryCharcoal else LuxuryInkSecondary
                            )
                        }
                    )
                }
            } else {
                Surface(
                    color = LuxuryGoldSoftBg,
                    modifier = Modifier.fillMaxWidth().padding(horizontal = 16.dp, vertical = 6.dp),
                    shape = RoundedCornerShape(6.dp),
                    border = BorderStroke(1.dp, LuxuryGold.copy(alpha = 0.5f))
                ) {
                    Text(
                        text = s.chefTipsNotice,
                        style = MaterialTheme.typography.bodySmall.copy(color = LuxuryInkPrimary),
                        modifier = Modifier.padding(10.dp)
                    )
                }
            }

            uiState.statusMessage?.let { msg ->
                Box(modifier = Modifier.padding(horizontal = 16.dp, vertical = 8.dp)) {
                    StudioInlineAlert(text = msg, isError = uiState.statusIsError)
                }
            }

            when {
                uiState.isLoading && uiState.recipes.isEmpty() && uiState.tips.isEmpty() -> {
                    Box(modifier = Modifier.fillMaxSize(), contentAlignment = Alignment.Center) {
                        CircularProgressIndicator(color = LuxuryGoldDark)
                    }
                }
                !uiState.error.isNullOrBlank() &&
                    (if (effectiveTab == 0) uiState.recipes.isEmpty() else uiState.tips.isEmpty()) -> {
                    StudioEmptyOrError(
                        icon = Icons.Default.CloudOff,
                        title = s.studioLoadError,
                        subtitle = uiState.error.orEmpty(),
                        actionLabel = s.retry,
                        onAction = { viewModel.loadAll() }
                    )
                }
                effectiveTab == 0 -> {
                    if (uiState.recipes.isEmpty()) {
                        StudioEmptyOrError(
                            icon = Icons.Default.RestaurantMenu,
                            title = s.emptyMyRecipesTitle,
                            subtitle = s.emptyMyRecipesSubtitle,
                            actionLabel = s.addNewRecipe,
                            onAction = {
                                editingRecipe = null
                                showRecipeModal = true
                            }
                        )
                    } else {
                        LazyColumn(
                            modifier = Modifier.fillMaxSize(),
                            contentPadding = PaddingValues(16.dp),
                            verticalArrangement = Arrangement.spacedBy(12.dp)
                        ) {
                            items(uiState.recipes, key = { it.recipeId }) { recipe ->
                                StudioRecipeCard(
                                    recipe = recipe,
                                    onView = { onOpenRecipeDetail(recipe.recipeId) },
                                    onEdit = {
                                        viewModel.clearStatusMessage()
                                        viewModel.clearUploadError()
                                        viewModel.clearVideoUploadError()
                                        editingRecipe = recipe
                                        showRecipeModal = true
                                    },
                                    onDelete = { recipePendingDelete = recipe }
                                )
                            }
                        }
                    }
                }
                else -> {
                    if (uiState.tips.isEmpty()) {
                        StudioEmptyOrError(
                            icon = Icons.Default.Lightbulb,
                            title = s.emptyMyTipsTitle,
                            subtitle = s.emptyMyTipsSubtitle,
                            actionLabel = s.addNewTip,
                            onAction = {
                                editingTip = null
                                showTipModal = true
                            }
                        )
                    } else {
                        LazyColumn(
                            modifier = Modifier.fillMaxSize(),
                            contentPadding = PaddingValues(16.dp),
                            verticalArrangement = Arrangement.spacedBy(12.dp)
                        ) {
                            items(uiState.tips, key = { it.tipId }) { tip ->
                                StudioTipCard(
                                    tip = tip,
                                    onOpen = { previewTip = tip },
                                    onEdit = {
                                        viewModel.clearStatusMessage()
                                        viewModel.clearUploadError()
                                        viewModel.clearVideoUploadError()
                                        editingTip = tip
                                        showTipModal = true
                                    },
                                    onDelete = { tipPendingDelete = tip }
                                )
                            }
                        }
                    }
                }
            }
        }
    }

    if (showRecipeModal) {
        RecipeEditorModal(
            editingRecipe = editingRecipe,
            categories = uiState.categories,
            isAdmin = uiState.isAdmin,
            isSubmitting = uiState.isSubmitting,
            isUploadingImage = uiState.isUploadingImage,
            uploadError = uiState.uploadError,
            isUploadingVideo = uiState.isUploadingVideo,
            videoUploadError = uiState.videoUploadError,
            serverError = if (uiState.statusIsError) uiState.statusMessage else null,
            onUploadImage = viewModel::uploadRecipeImage,
            onClearUploadError = viewModel::clearUploadError,
            onUploadVideo = viewModel::uploadStudioVideo,
            onClearVideoUploadError = viewModel::clearVideoUploadError,
            onDismiss = { showRecipeModal = false },
            onSubmit = { payload ->
                val target = editingRecipe
                if (target == null) {
                    viewModel.createRecipe(
                        CreateRecipeRequest(
                            categoryId = payload.categoryId,
                            title = payload.title,
                            ingredients = payload.ingredients,
                            cookingProcedure = payload.cookingProcedure,
                            imageUrl = payload.imageUrl,
                            thumbnailUrl = payload.thumbnailUrl,
                            videoUrl = payload.videoUrl,
                            contentType = payload.contentType,
                            isFree = payload.isFree
                        )
                    ) { showRecipeModal = false }
                } else {
                    viewModel.updateRecipe(
                        id = target.recipeId,
                        request = UpdateRecipeRequest(
                            categoryId = payload.categoryId,
                            title = payload.title,
                            ingredients = payload.ingredients,
                            cookingProcedure = payload.cookingProcedure,
                            imageUrl = payload.imageUrl,
                            thumbnailUrl = payload.thumbnailUrl,
                            videoUrl = payload.videoUrl,
                            contentType = payload.contentType,
                            isFree = payload.isFree
                        )
                    ) { showRecipeModal = false }
                }
            }
        )
    }

    if (showTipModal) {
        TipEditorModal(
            editingTip = editingTip,
            isAdmin = uiState.isAdmin,
            isSubmitting = uiState.isSubmitting,
            isUploadingImage = uiState.isUploadingImage,
            uploadError = uiState.uploadError,
            isUploadingVideo = uiState.isUploadingVideo,
            videoUploadError = uiState.videoUploadError,
            serverError = if (uiState.statusIsError) uiState.statusMessage else null,
            onUploadImage = viewModel::uploadRecipeImage,
            onClearUploadError = viewModel::clearUploadError,
            onUploadVideo = viewModel::uploadStudioVideo,
            onClearVideoUploadError = viewModel::clearVideoUploadError,
            onDismiss = { showTipModal = false },
            onSubmit = { payload ->
                val target = editingTip
                if (target == null) {
                    viewModel.createTip(
                        CreateTipRequest(
                            title = payload.title,
                            content = payload.content,
                            isFree = payload.isFree,
                            videoUrl = payload.videoUrl
                        )
                    ) { showTipModal = false }
                } else {
                    viewModel.updateTip(
                        id = target.tipId,
                        request = UpdateTipRequest(
                            title = payload.title,
                            content = payload.content,
                            isFree = payload.isFree,
                            videoUrl = payload.videoUrl
                        )
                    ) { showTipModal = false }
                }
            }
        )
    }

    previewTip?.let { tip ->
        TipDetailDialog(
            tip = tip,
            onDismiss = { previewTip = null }
        )
    }

    recipePendingDelete?.let { recipe ->
        ConfirmDeleteDialog(
            title = s.confirmDeleteTitle,
            message = s.confirmDeleteRecipeMessage,
            itemTitle = recipe.title,
            onDismiss = { recipePendingDelete = null },
            onConfirm = {
                recipePendingDelete = null
                viewModel.deleteRecipe(recipe.recipeId)
            }
        )
    }

    tipPendingDelete?.let { tip ->
        ConfirmDeleteDialog(
            title = s.confirmDeleteTitle,
            message = s.confirmDeleteTipMessage,
            itemTitle = tip.title,
            onDismiss = { tipPendingDelete = null },
            onConfirm = {
                tipPendingDelete = null
                viewModel.deleteTip(tip.tipId)
            }
        )
    }
}

@Composable
private fun StudioHeaderBanner(
    uiState: MyRecipesUiState,
    activeTab: Int,
    onAddClick: () -> Unit
) {
    val s = LocalAppStrings.current
    Surface(
        modifier = Modifier
            .fillMaxWidth()
            .padding(horizontal = 16.dp, vertical = 12.dp),
        shape = RoundedCornerShape(10.dp),
        color = LuxuryCharcoal,
        border = BorderStroke(1.dp, LuxuryGold.copy(alpha = 0.55f))
    ) {
        Column(
            modifier = Modifier.padding(16.dp),
            verticalArrangement = Arrangement.spacedBy(10.dp)
        ) {
            Row(
                modifier = Modifier.fillMaxWidth(),
                horizontalArrangement = Arrangement.SpaceBetween,
                verticalAlignment = Alignment.CenterVertically
            ) {
                Column(modifier = Modifier.weight(1f)) {
                    Text(
                        text = uiState.userProfile?.fullName?.ifBlank { s.vipMemberDefault }
                            ?: s.vipMemberDefault,
                        style = MaterialTheme.typography.titleMedium.copy(
                            fontFamily = FontFamily.Serif,
                            color = LuxuryGoldLight,
                            fontWeight = FontWeight.Bold
                        )
                    )
                    Text(
                        text = if (uiState.isAdmin) s.studioAdminSubtitle else s.studioSubtitle,
                        style = MaterialTheme.typography.bodySmall.copy(color = LuxuryTextMutedOnDark)
                    )
                }
                Spacer(modifier = Modifier.width(8.dp))
                LuxuryBadge(
                    text = uiState.userRole?.uppercase() ?: "MEMBER",
                    isVip = true
                )
            }

            Button(
                onClick = onAddClick,
                modifier = Modifier.fillMaxWidth().height(44.dp),
                shape = RoundedCornerShape(6.dp),
                colors = ButtonDefaults.buttonColors(
                    containerColor = LuxuryGoldLight,
                    contentColor = LuxuryCharcoal
                )
            ) {
                Icon(Icons.Default.Add, contentDescription = null, modifier = Modifier.size(18.dp))
                Spacer(modifier = Modifier.width(6.dp))
                Text(
                    text = if (activeTab == 0) s.addNewRecipe.removePrefix("+ ").trim()
                    else s.addNewTip.removePrefix("+ ").trim(),
                    fontWeight = FontWeight.Bold,
                    fontSize = 13.sp
                )
            }
        }
    }
}

@Composable
private fun StudioRecipeCard(
    recipe: RecipeDto,
    onView: () -> Unit,
    onEdit: () -> Unit,
    onDelete: () -> Unit
) {
    val s = LocalAppStrings.current
    val coverUrl = resolveMediaUrl(recipe.coverImageUrl)
    val postedDate = remember(recipe.createdAt) { formatShortDate(recipe.createdAt) }

    LuxuryCard(onClick = onView) {
        Column {
            if (coverUrl != null) {
                AsyncImage(
                    model = coverUrl,
                    contentDescription = recipe.title,
                    modifier = Modifier
                        .fillMaxWidth()
                        .height(150.dp)
                        .clip(RoundedCornerShape(topStart = 8.dp, topEnd = 8.dp)),
                    contentScale = ContentScale.Crop
                )
            }
            Column(
                modifier = Modifier.padding(14.dp),
                verticalArrangement = Arrangement.spacedBy(8.dp)
            ) {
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
                            letterSpacing = 0.8.sp
                        )
                    )
                    Row(
                        horizontalArrangement = Arrangement.spacedBy(6.dp),
                        verticalAlignment = Alignment.CenterVertically
                    ) {
                        if (recipe.hasVideoContent) {
                            Icon(
                                imageVector = Icons.Default.PlayCircleOutline,
                                contentDescription = "Video",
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

                Text(
                    text = recipe.title,
                    style = MaterialTheme.typography.titleMedium.copy(
                        fontFamily = FontFamily.Serif,
                        color = LuxuryInkPrimary,
                        fontWeight = FontWeight.Bold
                    ),
                    maxLines = 2,
                    overflow = TextOverflow.Ellipsis
                )

                val metaParts = buildList {
                    postedDate?.let { add(it) }
                    add("${recipe.feedbackCount} reviews")
                    add("${recipe.shareCount} shares")
                }
                Text(
                    text = metaParts.joinToString("  ·  "),
                    style = MaterialTheme.typography.labelSmall.copy(color = LuxuryInkSecondary)
                )

                HorizontalDivider(color = LuxuryBorderLight)

                Row(
                    modifier = Modifier.fillMaxWidth(),
                    horizontalArrangement = Arrangement.spacedBy(8.dp)
                ) {
                    OutlinedButton(
                        onClick = onView,
                        modifier = Modifier.weight(1f).height(38.dp),
                        shape = RoundedCornerShape(6.dp),
                        border = BorderStroke(1.dp, LuxuryBorderLight),
                        contentPadding = PaddingValues(horizontal = 8.dp)
                    ) {
                        Text(s.viewAction, fontSize = 12.sp, color = LuxuryInkPrimary, fontWeight = FontWeight.SemiBold)
                    }
                    OutlinedButton(
                        onClick = onEdit,
                        modifier = Modifier.weight(1f).height(38.dp),
                        shape = RoundedCornerShape(6.dp),
                        border = BorderStroke(1.dp, LuxuryCharcoal),
                        contentPadding = PaddingValues(horizontal = 8.dp)
                    ) {
                        Icon(Icons.Default.Edit, contentDescription = null, tint = LuxuryCharcoal, modifier = Modifier.size(14.dp))
                        Spacer(modifier = Modifier.width(4.dp))
                        Text(s.editAction, fontSize = 12.sp, color = LuxuryCharcoal, fontWeight = FontWeight.Bold)
                    }
                    OutlinedButton(
                        onClick = onDelete,
                        modifier = Modifier.weight(1f).height(38.dp),
                        shape = RoundedCornerShape(6.dp),
                        border = BorderStroke(1.dp, LuxuryError.copy(alpha = 0.7f)),
                        contentPadding = PaddingValues(horizontal = 8.dp)
                    ) {
                        Icon(Icons.Default.Delete, contentDescription = null, tint = LuxuryError, modifier = Modifier.size(14.dp))
                        Spacer(modifier = Modifier.width(4.dp))
                        Text(s.deleteAction, fontSize = 12.sp, color = LuxuryError, fontWeight = FontWeight.Bold)
                    }
                }
            }
        }
    }
}

@Composable
private fun StudioTipCard(
    tip: TipDto,
    onOpen: () -> Unit,
    onEdit: () -> Unit,
    onDelete: () -> Unit
) {
    val s = LocalAppStrings.current
    val postedDate = remember(tip.createdAt) { formatShortDate(tip.createdAt) }

    LuxuryCard(onClick = onOpen) {
        Column(
            modifier = Modifier.padding(14.dp),
            verticalArrangement = Arrangement.spacedBy(8.dp)
        ) {
            Row(
                modifier = Modifier.fillMaxWidth(),
                horizontalArrangement = Arrangement.SpaceBetween,
                verticalAlignment = Alignment.CenterVertically
            ) {
                Text(
                    text = postedDate ?: s.tipCategoryDefault.uppercase(),
                    style = MaterialTheme.typography.labelSmall.copy(color = LuxuryGoldDark, fontWeight = FontWeight.Bold)
                )
                Row(
                    horizontalArrangement = Arrangement.spacedBy(6.dp),
                    verticalAlignment = Alignment.CenterVertically
                ) {
                    if (!tip.videoUrl.isNullOrBlank()) {
                        Icon(
                            imageVector = Icons.Default.PlayCircleOutline,
                            contentDescription = "Video",
                            tint = LuxuryGoldDark,
                            modifier = Modifier.size(16.dp)
                        )
                    }
                    LuxuryBadge(
                        text = if (tip.isFree) s.freeLabel else s.vipMembersLabel,
                        isVip = !tip.isFree
                    )
                }
            }

            Text(
                text = tip.title,
                style = MaterialTheme.typography.titleMedium.copy(
                    fontFamily = FontFamily.Serif,
                    color = LuxuryInkPrimary,
                    fontWeight = FontWeight.Bold
                )
            )

            Text(
                text = tip.content,
                style = MaterialTheme.typography.bodySmall.copy(color = LuxuryInkSecondary),
                maxLines = 3,
                overflow = TextOverflow.Ellipsis
            )

            HorizontalDivider(color = LuxuryBorderLight)

            Row(
                modifier = Modifier.fillMaxWidth(),
                horizontalArrangement = Arrangement.spacedBy(8.dp)
            ) {
                OutlinedButton(
                    onClick = onEdit,
                    modifier = Modifier.weight(1f).height(38.dp),
                    shape = RoundedCornerShape(6.dp),
                    border = BorderStroke(1.dp, LuxuryCharcoal),
                    contentPadding = PaddingValues(horizontal = 8.dp)
                ) {
                    Icon(Icons.Default.Edit, contentDescription = null, tint = LuxuryCharcoal, modifier = Modifier.size(14.dp))
                    Spacer(modifier = Modifier.width(4.dp))
                    Text(s.editAction, fontSize = 12.sp, color = LuxuryCharcoal, fontWeight = FontWeight.Bold)
                }
                OutlinedButton(
                    onClick = onDelete,
                    modifier = Modifier.weight(1f).height(38.dp),
                    shape = RoundedCornerShape(6.dp),
                    border = BorderStroke(1.dp, LuxuryError.copy(alpha = 0.7f)),
                    contentPadding = PaddingValues(horizontal = 8.dp)
                ) {
                    Icon(Icons.Default.Delete, contentDescription = null, tint = LuxuryError, modifier = Modifier.size(14.dp))
                    Spacer(modifier = Modifier.width(4.dp))
                    Text(s.deleteAction, fontSize = 12.sp, color = LuxuryError, fontWeight = FontWeight.Bold)
                }
            }
        }
    }
}

@Composable
private fun StudioEmptyOrError(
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
        Icon(icon, contentDescription = null, tint = LuxuryGoldDark, modifier = Modifier.size(48.dp))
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
            modifier = Modifier.width(240.dp)
        )
    }
}
