package com.jamesthew.culinary.presentation.recipe

import android.content.Intent
import android.net.Uri
import androidx.compose.foundation.BorderStroke
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.verticalScroll
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.automirrored.filled.ArrowBack
import androidx.compose.material.icons.filled.PlayCircleOutline
import androidx.compose.material.icons.filled.Restaurant
import androidx.compose.material.icons.filled.Share
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.layout.ContentScale
import androidx.compose.ui.platform.LocalContext
import androidx.compose.ui.text.font.FontFamily
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import coil.compose.AsyncImage
import com.jamesthew.culinary.core.theme.*
import com.jamesthew.culinary.presentation.common.LuxuryBadge
import com.jamesthew.culinary.presentation.common.LuxuryCard
import com.jamesthew.culinary.presentation.common.LuxuryTopBar

@Composable
fun RecipeDetailScreen(
    recipeId: Int,
    viewModel: RecipeDetailViewModel,
    onBack: () -> Unit,
    onStartCookingMode: (recipeId: Int, title: String) -> Unit
) {
    val uiState by viewModel.uiState.collectAsState()
    val context = LocalContext.current

    var guestName by remember { mutableStateOf("") }
    var guestEmail by remember { mutableStateOf("") }
    var commentText by remember { mutableStateOf("") }

    LaunchedEffect(recipeId) {
        viewModel.loadRecipe(recipeId)
    }

    Scaffold(
        topBar = {
            LuxuryTopBar(
                title = "Recipe Details",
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
                Column(
                    modifier = Modifier
                        .fillMaxSize()
                        .padding(paddingValues)
                        .verticalScroll(rememberScrollState())
                ) {
                    if (!recipe.coverImageUrl.isNullOrBlank()) {
                        AsyncImage(
                            model = recipe.coverImageUrl,
                            contentDescription = recipe.title,
                            modifier = Modifier
                                .fillMaxWidth()
                                .height(230.dp),
                            contentScale = ContentScale.Crop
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
                                text = if (recipe.isFree) "Free" else "VIP Members",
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
                                text = "Start Cooking Mode",
                                color = LuxuryTextOnDark,
                                fontWeight = FontWeight.Bold
                            )
                        }

                        // Optional Video Stream button
                        if (!recipe.videoUrl.isNullOrBlank()) {
                            OutlinedButton(
                                onClick = {
                                    try {
                                        context.startActivity(Intent(Intent.ACTION_VIEW, Uri.parse(recipe.videoUrl)))
                                    } catch (_: Exception) {}
                                },
                                modifier = Modifier.fillMaxWidth().height(46.dp),
                                shape = RoundedCornerShape(6.dp),
                                border = BorderStroke(1.dp, LuxuryGoldDark),
                                colors = ButtonDefaults.outlinedButtonColors(contentColor = LuxuryCharcoal)
                            ) {
                                Icon(Icons.Default.PlayCircleOutline, contentDescription = null, tint = LuxuryGoldDark)
                                Spacer(modifier = Modifier.width(8.dp))
                                Text("Watch Video Masterclass", fontWeight = FontWeight.Bold)
                            }
                        }

                        // Ingredients Card
                        LuxuryCard {
                            Column(modifier = Modifier.padding(16.dp)) {
                                Text(
                                    text = "I · INGREDIENTS",
                                    style = MaterialTheme.typography.labelSmall,
                                    color = LuxuryGoldDark
                                )
                                HorizontalDivider(
                                    modifier = Modifier.padding(vertical = 10.dp),
                                    color = LuxuryBorderLight
                                )
                                Text(
                                    text = recipe.ingredients.ifBlank { "Ingredients will be updated soon." },
                                    style = MaterialTheme.typography.bodyLarge,
                                    color = LuxuryInkPrimary
                                )
                            }
                        }

                        // Procedure Card
                        LuxuryCard {
                            Column(modifier = Modifier.padding(16.dp)) {
                                Text(
                                    text = "II · COOKING PROCEDURE",
                                    style = MaterialTheme.typography.labelSmall,
                                    color = LuxuryGoldDark
                                )
                                HorizontalDivider(
                                    modifier = Modifier.padding(vertical = 10.dp),
                                    color = LuxuryBorderLight
                                )
                                Text(
                                    text = recipe.cookingProcedure.ifBlank { "Cooking procedure will be updated soon." },
                                    style = MaterialTheme.typography.bodyLarge,
                                    color = LuxuryInkPrimary
                                )
                            }
                        }

                        // Reviews & Feedback Section
                        LuxuryCard {
                            Column(
                                modifier = Modifier.padding(16.dp),
                                verticalArrangement = Arrangement.spacedBy(10.dp)
                            ) {
                                Text(
                                    text = "III · TASTING NOTES & REVIEWS (${uiState.feedbacks.size})",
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

                                OutlinedTextField(
                                    value = commentText,
                                    onValueChange = { commentText = it },
                                    label = { Text("Write a tasting note or review...") },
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
                                        viewModel.submitFeedback(recipe.recipeId, guestName, guestEmail, commentText)
                                        commentText = ""
                                    },
                                    enabled = !uiState.isSubmittingFeedback,
                                    shape = RoundedCornerShape(6.dp),
                                    colors = ButtonDefaults.buttonColors(
                                        containerColor = LuxuryCharcoal,
                                        contentColor = LuxuryTextOnDark
                                    )
                                ) {
                                    Text(
                                        text = if (uiState.isSubmittingFeedback) "Posting..." else "Post Review",
                                        fontWeight = FontWeight.Bold
                                    )
                                }

                                if (uiState.feedbacks.isEmpty()) {
                                    Text(
                                        text = "No reviews yet. Be the first to share your tasting notes!",
                                        style = MaterialTheme.typography.bodySmall,
                                        color = LuxuryInkSecondary
                                    )
                                } else {
                                    uiState.feedbacks.forEach { fb ->
                                        HorizontalDivider(color = LuxuryBorderLight)
                                        Column(verticalArrangement = Arrangement.spacedBy(2.dp)) {
                                            Text(
                                                text = fb.senderName?.ifBlank { "Member" } ?: "Member",
                                                style = MaterialTheme.typography.labelMedium.copy(
                                                    fontWeight = FontWeight.Bold,
                                                    color = LuxuryInkPrimary
                                                )
                                            )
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
