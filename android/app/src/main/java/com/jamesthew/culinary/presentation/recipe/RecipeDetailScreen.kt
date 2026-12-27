package com.jamesthew.culinary.presentation.recipe

import android.content.Intent
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.verticalScroll
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.automirrored.filled.ArrowBack
import androidx.compose.material.icons.filled.Restaurant
import androidx.compose.material.icons.filled.Share
import androidx.compose.material.icons.filled.Star
import androidx.compose.material.icons.outlined.StarOutline
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.platform.LocalContext
import androidx.compose.ui.text.font.FontFamily
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.jamesthew.culinary.core.i18n.LocalAppStrings
import com.jamesthew.culinary.core.theme.*
import com.jamesthew.culinary.presentation.common.LuxuryBadge
import com.jamesthew.culinary.presentation.common.LuxuryCard
import com.jamesthew.culinary.presentation.common.LuxuryTopBar
import com.jamesthew.culinary.presentation.recipe.video.RecipeVideoSection

@Composable
fun RecipeDetailScreen(
    recipeId: Int,
    viewModel: RecipeDetailViewModel,
    onBack: () -> Unit,
    onStartCookingMode: (recipeId: Int, title: String) -> Unit
) {
    val uiState by viewModel.uiState.collectAsState()
    val context = LocalContext.current
    val s = LocalAppStrings.current

    var guestName by remember { mutableStateOf("") }
    var guestEmail by remember { mutableStateOf("") }
    var commentText by remember { mutableStateOf("") }
    var selectedRating by remember { mutableStateOf<Int?>(null) }

    LaunchedEffect(recipeId) {
        viewModel.loadRecipe(recipeId)
    }

    Scaffold(
        topBar = {
            LuxuryTopBar(
                title = s.recipeDetailsTitle,
                subtitle = "JAMES THEW ATELIER",
                navigationIcon = {
                    IconButton(onClick = onBack) {
                        Icon(
                            Icons.AutoMirrored.Filled.ArrowBack,
                            contentDescription = "Back",
                            tint = LuxuryTextOnDark
                        )
                    }
                },
                actions = {
                    uiState.recipe?.let { recipe ->
                        IconButton(
                            onClick = {
                                viewModel.recordShare(recipe.recipeId)
                                val sendIntent = Intent(Intent.ACTION_SEND).apply {
                                    putExtra(
                                        Intent.EXTRA_TEXT,
                                        "Check out \"${recipe.title}\" by Chef ${recipe.authorName} on James Thew Culinary!"
                                    )
                                    type = "text/plain"
                                }
                                context.startActivity(Intent.createChooser(sendIntent, "Share Recipe"))
                            }
                        ) {
                            Icon(Icons.Default.Share, contentDescription = "Share", tint = LuxuryGoldLight)
                        }
                    }
                }
            )
        },
        containerColor = LuxuryAlabaster
    ) { paddingValues ->
        when {
            uiState.isLoading -> {
                Box(
                    modifier = Modifier.fillMaxSize().padding(paddingValues),
                    contentAlignment = Alignment.Center
                ) {
                    CircularProgressIndicator(color = LuxuryGoldDark)
                }
            }
            uiState.error != null -> {
                Box(
                    modifier = Modifier.fillMaxSize().padding(paddingValues).padding(24.dp),
                    contentAlignment = Alignment.Center
                ) {
                    LuxuryCard {
                        Column(modifier = Modifier.padding(20.dp), horizontalAlignment = Alignment.CenterHorizontally) {
                            Text(
                                text = uiState.error ?: "Unable to load recipe.",
                                color = LuxuryError,
                                style = MaterialTheme.typography.bodyLarge
                            )
                            Spacer(modifier = Modifier.height(12.dp))
                            Button(
                                onClick = { viewModel.loadRecipe(recipeId) },
                                colors = ButtonDefaults.buttonColors(containerColor = LuxuryCharcoal, contentColor = LuxuryTextOnDark)
                            ) {
                                Text("Retry")
                            }
                        }
                    }
                }
            }
            uiState.recipe != null -> {
                val recipe = uiState.recipe!!
                val ingredientPreview = remember(recipe.recipeId, recipe.ingredients, recipe.isLocked, recipe.isContentTruncated) {
                    buildContentPreview(
                        items = parseRecipeIngredients(recipe.ingredients),
                        isLocked = recipe.isLocked,
                        alreadyTruncatedByServer = recipe.isContentTruncated
                    )
                }
                val stepPreview = remember(recipe.recipeId, recipe.cookingProcedure, recipe.isLocked, recipe.isContentTruncated) {
                    buildContentPreview(
                        items = parseRecipeSteps(recipe.cookingProcedure),
                        isLocked = recipe.isLocked,
                        alreadyTruncatedByServer = recipe.isContentTruncated
                    )
                }

                Column(
                    modifier = Modifier
                        .fillMaxSize()
                        .padding(paddingValues)
                        .verticalScroll(rememberScrollState())
                ) {
                    if (!recipe.coverImageUrl.isNullOrBlank()) {
                        BlurredCoverImage(
                            imageUrl = recipe.coverImageUrl,
                            contentDescription = recipe.title,
                            isLocked = recipe.isLocked,
                            modifier = Modifier
                                .fillMaxWidth()
                                .height(230.dp)
                        )
                    }

                    Column(
                        modifier = Modifier.padding(16.dp),
                        verticalArrangement = Arrangement.spacedBy(16.dp)
                    ) {
                        Row(
                            modifier = Modifier.fillMaxWidth(),
                            horizontalArrangement = Arrangement.SpaceBetween,
                            verticalAlignment = Alignment.CenterVertically
                        ) {
                            Text(
                                text = "${recipe.categoryName.uppercase()} · ${recipe.contentType.uppercase()}",
                                style = MaterialTheme.typography.labelSmall,
                                color = LuxuryGoldDark
                            )
                            LuxuryBadge(
                                text = if (recipe.isFree) s.freeLabel else s.vipMembersLabel,
                                isVip = !recipe.isFree
                            )
                        }

                        Text(
                            text = recipe.title,
                            style = MaterialTheme.typography.displayLarge.copy(
                                fontFamily = FontFamily.Serif,
                                fontSize = 24.sp
                            ),
                            color = LuxuryInkPrimary
                        )

                        Text(
                            text = "Chef: ${recipe.authorName}  ·  ${recipe.shareCount} shares  ·  ${uiState.feedbacks.size} reviews",
                            style = MaterialTheme.typography.bodySmall,
                            color = LuxuryInkSecondary
                        )

                        // Primary CTA: Start Cooking Mode
                        Button(
                            onClick = { onStartCookingMode(recipe.recipeId, recipe.title) },
                            modifier = Modifier.fillMaxWidth().height(50.dp),
                            shape = RoundedCornerShape(6.dp),
                            colors = ButtonDefaults.buttonColors(
                                containerColor = LuxuryCharcoal,
                                contentColor = LuxuryTextOnDark
                            )
                        ) {
                            Icon(Icons.Default.Restaurant, contentDescription = null, tint = LuxuryGoldLight, modifier = Modifier.size(18.dp))
                            Spacer(modifier = Modifier.width(8.dp))
                            Text(
                                text = s.startCookingMode,
                                color = LuxuryTextOnDark,
                                fontWeight = FontWeight.Bold
                            )
                        }

                        if (recipe.hasVideoContent) {
                            RecipeVideoSection(recipe = recipe)
                        }

                        // Ingredients Card
                        LuxuryCard {
                            Column(modifier = Modifier.padding(16.dp)) {
                                Text(
                                    text = s.ingredientsHeading,
                                    style = MaterialTheme.typography.labelSmall,
                                    color = LuxuryGoldDark
                                )
                                HorizontalDivider(
                                    modifier = Modifier.padding(vertical = 10.dp),
                                    color = LuxuryBorderLight
                                )
                                if (ingredientPreview.visibleItems.isEmpty()) {
                                    Text(
                                        text = "Ingredients will be updated soon.",
                                        style = MaterialTheme.typography.bodyLarge,
                                        color = LuxuryInkPrimary
                                    )
                                } else {
                                    Column(verticalArrangement = Arrangement.spacedBy(8.dp)) {
                                        ingredientPreview.visibleItems.forEach { item ->
                                            Text(
                                                text = "• $item",
                                                style = MaterialTheme.typography.bodyLarge,
                                                color = LuxuryInkPrimary
                                            )
                                        }
                                    }
                                }
                                if (recipe.isLocked) {
                                    Spacer(modifier = Modifier.height(6.dp))
                                    BlurredHiddenContent(
                                        numbered = false,
                                        placeholderLines = DEFAULT_BLURRED_INGREDIENTS
                                    )
                                }
                            }
                        }

                        // Procedure Card
                        LuxuryCard {
                            Column(modifier = Modifier.padding(16.dp)) {
                                Text(
                                    text = s.cookingProcedureHeading,
                                    style = MaterialTheme.typography.labelSmall,
                                    color = LuxuryGoldDark
                                )
                                HorizontalDivider(
                                    modifier = Modifier.padding(vertical = 10.dp),
                                    color = LuxuryBorderLight
                                )
                                if (stepPreview.visibleItems.isEmpty()) {
                                    Text(
                                        text = "Cooking procedure will be updated soon.",
                                        style = MaterialTheme.typography.bodyLarge,
                                        color = LuxuryInkPrimary
                                    )
                                } else {
                                    Column(verticalArrangement = Arrangement.spacedBy(10.dp)) {
                                        stepPreview.visibleItems.forEach { step ->
                                            Text(
                                                text = step,
                                                style = MaterialTheme.typography.bodyLarge,
                                                color = LuxuryInkPrimary
                                            )
                                        }
                                    }
                                }
                                if (recipe.isLocked) {
                                    Spacer(modifier = Modifier.height(6.dp))
                                    BlurredHiddenContent(
                                        numbered = true,
                                        startIndex = stepPreview.visibleItems.size + 1,
                                        placeholderLines = DEFAULT_BLURRED_STEPS
                                    )
                                }
                            }
                        }

                        // Reviews & Feedback Section
                        LuxuryCard {
                            Column(
                                modifier = Modifier.padding(16.dp),
                                verticalArrangement = Arrangement.spacedBy(10.dp)
                            ) {
                                Text(
                                    text = "${s.reviewsHeading} (${uiState.feedbacks.size})",
                                    style = MaterialTheme.typography.labelSmall,
                                    color = LuxuryGoldDark
                                )
                                HorizontalDivider(color = LuxuryBorderLight)

                                if (!uiState.isAuthenticated) {
                                    OutlinedTextField(
                                        value = guestName,
                                        onValueChange = { guestName = it },
                                        label = { Text("Your Name *") },
                                        singleLine = true,
                                        modifier = Modifier.fillMaxWidth()
                                    )
                                    OutlinedTextField(
                                        value = guestEmail,
                                        onValueChange = { guestEmail = it },
                                        label = { Text("Your Email *") },
                                        singleLine = true,
                                        modifier = Modifier.fillMaxWidth()
                                    )
                                }

                                Column(verticalArrangement = Arrangement.spacedBy(4.dp)) {
                                    Text(
                                        text = s.ratingOptionalLabel,
                                        style = MaterialTheme.typography.labelSmall.copy(color = LuxuryInkSecondary)
                                    )
                                    Row(horizontalArrangement = Arrangement.spacedBy(2.dp)) {
                                        (1..5).forEach { star ->
                                            val active = (selectedRating ?: 0) >= star
                                            IconButton(
                                                onClick = {
                                                    selectedRating = if (selectedRating == star) null else star
                                                },
                                                modifier = Modifier.size(34.dp)
                                            ) {
                                                Icon(
                                                    imageVector = if (active) Icons.Filled.Star else Icons.Outlined.StarOutline,
                                                    contentDescription = "$star stars",
                                                    tint = if (active) LuxuryGoldDark else LuxuryTextMuted,
                                                    modifier = Modifier.size(22.dp)
                                                )
                                            }
                                        }
                                    }
                                }

                                OutlinedTextField(
                                    value = commentText,
                                    onValueChange = { commentText = it },
                                    label = { Text(s.commentPlaceholder) },
                                    minLines = 2,
                                    maxLines = 4,
                                    modifier = Modifier.fillMaxWidth()
                                )

                                uiState.feedbackStatusMessage?.let { msg ->
                                    Text(
                                        text = msg,
                                        style = MaterialTheme.typography.bodySmall,
                                        color = if (msg.startsWith("Thank")) LuxurySuccess else LuxuryError
                                    )
                                }

                                Button(
                                    onClick = {
                                        viewModel.submitFeedback(
                                            recipeId = recipe.recipeId,
                                            senderName = guestName,
                                            senderEmail = guestEmail,
                                            comment = commentText,
                                            rating = selectedRating,
                                            onSuccess = {
                                                commentText = ""
                                                selectedRating = null
                                            }
                                        )
                                    },
                                    enabled = !uiState.isSubmittingFeedback,
                                    shape = RoundedCornerShape(6.dp),
                                    colors = ButtonDefaults.buttonColors(
                                        containerColor = LuxuryCharcoal,
                                        contentColor = LuxuryTextOnDark
                                    )
                                ) {
                                    Text(
                                        text = if (uiState.isSubmittingFeedback) "..." else s.postReview,
                                        fontWeight = FontWeight.Bold
                                    )
                                }

                                if (uiState.feedbacks.isEmpty()) {
                                    Text(
                                        text = s.reviewsEmptyText,
                                        style = MaterialTheme.typography.bodySmall,
                                        color = LuxuryInkSecondary
                                    )
                                } else {
                                    uiState.feedbacks.forEach { fb ->
                                        HorizontalDivider(color = LuxuryBorderLight)
                                        Column(verticalArrangement = Arrangement.spacedBy(2.dp)) {
                                            Row(
                                                modifier = Modifier.fillMaxWidth(),
                                                horizontalArrangement = Arrangement.SpaceBetween,
                                                verticalAlignment = Alignment.CenterVertically
                                            ) {
                                                Text(
                                                    text = fb.senderName?.ifBlank { "Member" } ?: "Member",
                                                    style = MaterialTheme.typography.labelMedium.copy(
                                                        fontWeight = FontWeight.Bold,
                                                        color = LuxuryInkPrimary
                                                    )
                                                )
                                                fb.rating?.takeIf { it in 1..5 }?.let { r ->
                                                    Text(
                                                        text = "★".repeat(r) + "☆".repeat(5 - r),
                                                        style = MaterialTheme.typography.labelSmall.copy(
                                                            color = LuxuryGoldDark,
                                                            fontWeight = FontWeight.Bold
                                                        )
                                                    )
                                                }
                                            }
                                            Text(
                                                text = fb.comment,
                                                style = MaterialTheme.typography.bodyMedium.copy(color = LuxuryInkSecondary)
                                            )
                                        }
                                    }
                                }
                            }
                        }

                        Spacer(modifier = Modifier.height(16.dp))
                    }
                }
            }
        }
    }
}
