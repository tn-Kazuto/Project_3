package com.jamesthew.culinary.presentation.studio

import androidx.compose.foundation.BorderStroke
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.lazy.LazyColumn
import androidx.compose.foundation.lazy.LazyRow
import androidx.compose.foundation.lazy.items
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.verticalScroll
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.automirrored.filled.ArrowBack
import androidx.compose.material.icons.filled.Add
import androidx.compose.material.icons.filled.Delete
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.text.font.FontFamily
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.jamesthew.culinary.core.theme.*
import com.jamesthew.culinary.data.remote.model.CreateRecipeRequest
import com.jamesthew.culinary.data.remote.model.CreateTipRequest
import com.jamesthew.culinary.presentation.common.LuxuryBadge
import com.jamesthew.culinary.presentation.common.LuxuryCard
import com.jamesthew.culinary.presentation.common.LuxuryTopBar

@Composable
fun MyRecipesScreen(
    viewModel: MyRecipesViewModel,
    onBack: () -> Unit,
    onOpenRecipeDetail: (Int) -> Unit
) {
    val uiState by viewModel.uiState.collectAsState()
    var activeTab by remember { mutableStateOf(0) } // 0 = Recipes, 1 = Tips
    var showCreateDialog by remember { mutableStateOf(false) }

    Scaffold(
        topBar = {
            LuxuryTopBar(
                title = "My Culinary Studio",
                subtitle = "PUBLISH RECIPES & TIPS",
                navigationIcon = {
                    IconButton(onClick = onBack) {
                        Icon(Icons.AutoMirrored.Filled.ArrowBack, contentDescription = "Back", tint = LuxuryTextOnDark)
                    }
                }
            )
        },
        floatingActionButton = {
            ExtendedFloatingActionButton(
                onClick = { showCreateDialog = true },
                containerColor = LuxuryCharcoal,
                contentColor = LuxuryGoldLight,
                icon = { Icon(Icons.Default.Add, contentDescription = null) },
                text = { Text(if (activeTab == 0) "New Recipe" else "New Tip", fontWeight = FontWeight.Bold) }
            )
        },
        containerColor = LuxuryAlabaster
    ) { paddingValues ->
        Column(
            modifier = Modifier
                .fillMaxSize()
                .padding(paddingValues)
        ) {
            TabRow(
                selectedTabIndex = activeTab,
                containerColor = LuxuryCardWhite,
                contentColor = LuxuryCharcoal
            ) {
                Tab(
                    selected = activeTab == 0,
                    onClick = { activeTab = 0 },
                    text = { Text("My Recipes (${uiState.recipes.size})", fontWeight = FontWeight.Bold) }
                )
                Tab(
                    selected = activeTab == 1,
                    onClick = { activeTab = 1 },
                    text = { Text("My Tips (${uiState.tips.size})", fontWeight = FontWeight.Bold) }
                )
            }

            uiState.statusMessage?.let { msg ->
                Surface(
                    color = LuxuryGoldSoftBg,
                    modifier = Modifier.fillMaxWidth().padding(horizontal = 16.dp, vertical = 8.dp),
                    shape = RoundedCornerShape(6.dp),
                    border = BorderStroke(1.dp, LuxuryGold)
                ) {
                    Text(
                        text = msg,
                        color = LuxuryInkPrimary,
                        style = MaterialTheme.typography.bodySmall,
                        modifier = Modifier.padding(10.dp)
                    )
                }
            }

            if (uiState.isLoading) {
                Box(modifier = Modifier.fillMaxSize(), contentAlignment = Alignment.Center) {
                    CircularProgressIndicator(color = LuxuryGoldDark)
                }
            } else if (activeTab == 0) {
                if (uiState.recipes.isEmpty()) {
                    Box(modifier = Modifier.fillMaxSize().padding(32.dp), contentAlignment = Alignment.Center) {
                        Text(
                            text = "You haven't published any recipes yet. Tap '+ New Recipe' to share your creation.",
                            color = LuxuryInkSecondary
                        )
                    }
                } else {
                    LazyColumn(
                        contentPadding = PaddingValues(16.dp),
                        verticalArrangement = Arrangement.spacedBy(12.dp)
                    ) {
                        items(uiState.recipes, key = { it.recipeId }) { recipe ->
                            LuxuryCard(onClick = { onOpenRecipeDetail(recipe.recipeId) }) {
                                Row(
                                    modifier = Modifier.fillMaxWidth().padding(14.dp),
                                    verticalAlignment = Alignment.CenterVertically
                                ) {
                                    Column(modifier = Modifier.weight(1f)) {
                                        Row(horizontalArrangement = Arrangement.spacedBy(8.dp), verticalAlignment = Alignment.CenterVertically) {
                                            Text(
                                                text = recipe.categoryName.uppercase(),
                                                style = MaterialTheme.typography.labelSmall,
                                                color = LuxuryGoldDark
                                            )
                                            LuxuryBadge(text = if (recipe.isFree) "Free" else "VIP", isVip = !recipe.isFree)
                                        }
                                        Spacer(modifier = Modifier.height(4.dp))
                                        Text(
                                            text = recipe.title,
                                            style = MaterialTheme.typography.titleMedium.copy(
                                                fontFamily = FontFamily.Serif,
                                                color = LuxuryInkPrimary,
                                                fontWeight = FontWeight.Bold
                                            )
                                        )
                                    }
                                    IconButton(onClick = { viewModel.deleteRecipe(recipe.recipeId) }) {
                                        Icon(Icons.Default.Delete, contentDescription = "Delete", tint = LuxuryError)
                                    }
                                }
                            }
                        }
                    }
                }
            } else {
                if (uiState.tips.isEmpty()) {
                    Box(modifier = Modifier.fillMaxSize().padding(32.dp), contentAlignment = Alignment.Center) {
                        Text(
                            text = "You haven't published any tips yet. Tap '+ New Tip' to share a kitchen secret.",
                            color = LuxuryInkSecondary
                        )
                    }
                } else {
                    LazyColumn(
                        contentPadding = PaddingValues(16.dp),
                        verticalArrangement = Arrangement.spacedBy(12.dp)
                    ) {
                        items(uiState.tips, key = { it.tipId }) { tip ->
                            LuxuryCard {
                                Row(
                                    modifier = Modifier.fillMaxWidth().padding(14.dp),
                                    verticalAlignment = Alignment.CenterVertically
                                ) {
                                    Column(modifier = Modifier.weight(1f)) {
                                        LuxuryBadge(text = if (tip.isFree) "Free" else "VIP", isVip = !tip.isFree)
                                        Spacer(modifier = Modifier.height(6.dp))
                                        Text(
                                            text = tip.title,
                                            style = MaterialTheme.typography.titleMedium.copy(
                                                fontFamily = FontFamily.Serif,
                                                color = LuxuryInkPrimary,
                                                fontWeight = FontWeight.Bold
                                            )
                                        )
                                        Spacer(modifier = Modifier.height(4.dp))
                                        Text(
                                            text = tip.content,
                                            style = MaterialTheme.typography.bodySmall,
                                            color = LuxuryInkSecondary,
                                            maxLines = 2
                                        )
                                    }
                                    IconButton(onClick = { viewModel.deleteTip(tip.tipId) }) {
                                        Icon(Icons.Default.Delete, contentDescription = "Delete", tint = LuxuryError)
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
    }

    if (showCreateDialog) {
        if (activeTab == 0) {
            CreateRecipeDialog(
                categories = uiState.categories,
                isSubmitting = uiState.isSubmitting,
                onDismiss = { showCreateDialog = false },
                onSubmit = { req ->
                    viewModel.createRecipe(req) { showCreateDialog = false }
                }
            )
        } else {
            CreateTipDialog(
                isSubmitting = uiState.isSubmitting,
                onDismiss = { showCreateDialog = false },
                onSubmit = { req ->
                    viewModel.createTip(req) { showCreateDialog = false }
                }
            )
        }
    }
}

@Composable
private fun CreateRecipeDialog(
    categories: List<com.jamesthew.culinary.data.remote.model.CategoryDto>,
    isSubmitting: Boolean,
    onDismiss: () -> Unit,
    onSubmit: (CreateRecipeRequest) -> Unit
) {
    var title by remember { mutableStateOf("") }
    var selectedCategoryId by remember(categories) { mutableStateOf(categories.firstOrNull()?.categoryId ?: 1) }
    var ingredients by remember { mutableStateOf("") }
    var procedure by remember { mutableStateOf("") }
    var coverUrl by remember { mutableStateOf("") }
    var isMembersOnly by remember { mutableStateOf(true) }

    AlertDialog(
        onDismissRequest = onDismiss,
        containerColor = LuxuryCardWhite,
        title = {
            Text("Publish New Recipe", fontFamily = FontFamily.Serif, color = LuxuryInkPrimary)
        },
        text = {
            Column(
                modifier = Modifier.verticalScroll(rememberScrollState()),
                verticalArrangement = Arrangement.spacedBy(10.dp)
            ) {
                OutlinedTextField(
                    value = title,
                    onValueChange = { title = it },
                    label = { Text("Recipe Title *") },
                    singleLine = true,
                    modifier = Modifier.fillMaxWidth()
                )
                if (categories.isNotEmpty()) {
                    Text("Category", style = MaterialTheme.typography.labelSmall, color = LuxuryGoldDark)
                    LazyRow(horizontalArrangement = Arrangement.spacedBy(6.dp)) {
                        items(categories, key = { it.categoryId }) { cat ->
                            FilterChip(
                                selected = selectedCategoryId == cat.categoryId,
                                onClick = { selectedCategoryId = cat.categoryId },
                                label = { Text(cat.categoryName, fontSize = 11.sp) }
                            )
                        }
                    }
                }
                OutlinedTextField(
                    value = ingredients,
                    onValueChange = { ingredients = it },
                    label = { Text("Ingredients *") },
                    minLines = 2,
                    modifier = Modifier.fillMaxWidth()
                )
                OutlinedTextField(
                    value = procedure,
                    onValueChange = { procedure = it },
                    label = { Text("Cooking Procedure *") },
                    minLines = 3,
                    modifier = Modifier.fillMaxWidth()
                )
                OutlinedTextField(
                    value = coverUrl,
                    onValueChange = { coverUrl = it },
                    label = { Text("Cover Image URL (Optional)") },
                    singleLine = true,
                    modifier = Modifier.fillMaxWidth()
                )
                Row(
                    modifier = Modifier.fillMaxWidth(),
                    horizontalArrangement = Arrangement.SpaceBetween,
                    verticalAlignment = Alignment.CenterVertically
                ) {
                    Text("Members Only (VIP)", style = MaterialTheme.typography.bodyMedium, color = LuxuryInkPrimary)
                    Switch(checked = isMembersOnly, onCheckedChange = { isMembersOnly = it })
                }
            }
        },
        confirmButton = {
            Button(
                enabled = !isSubmitting && title.isNotBlank() && ingredients.isNotBlank() && procedure.isNotBlank(),
                onClick = {
                    val img = coverUrl.trim().ifBlank { null }
                    onSubmit(
                        CreateRecipeRequest(
                            categoryId = selectedCategoryId,
                            title = title.trim(),
                            ingredients = ingredients.trim(),
                            cookingProcedure = procedure.trim(),
                            imageUrl = img,
                            thumbnailUrl = img,
                            isFree = !isMembersOnly
                        )
                    )
                },
                colors = ButtonDefaults.buttonColors(containerColor = LuxuryCharcoal, contentColor = LuxuryTextOnDark)
            ) {
                Text(if (isSubmitting) "Publishing..." else "Publish")
            }
        },
        dismissButton = {
            TextButton(onClick = onDismiss) { Text("Cancel", color = LuxuryInkSecondary) }
        }
    )
}

@Composable
private fun CreateTipDialog(
    isSubmitting: Boolean,
    onDismiss: () -> Unit,
    onSubmit: (CreateTipRequest) -> Unit
) {
    var title by remember { mutableStateOf("") }
    var content by remember { mutableStateOf("") }
    var isMembersOnly by remember { mutableStateOf(false) }

    AlertDialog(
        onDismissRequest = onDismiss,
        containerColor = LuxuryCardWhite,
        title = {
            Text("Publish Culinary Tip", fontFamily = FontFamily.Serif, color = LuxuryInkPrimary)
        },
        text = {
            Column(verticalArrangement = Arrangement.spacedBy(10.dp)) {
                OutlinedTextField(
                    value = title,
                    onValueChange = { title = it },
                    label = { Text("Tip Title *") },
                    singleLine = true,
                    modifier = Modifier.fillMaxWidth()
                )
                OutlinedTextField(
                    value = content,
                    onValueChange = { content = it },
                    label = { Text("Tip Content *") },
                    minLines = 3,
                    modifier = Modifier.fillMaxWidth()
                )
                Row(
                    modifier = Modifier.fillMaxWidth(),
                    horizontalArrangement = Arrangement.SpaceBetween,
                    verticalAlignment = Alignment.CenterVertically
                ) {
                    Text("Members Only (VIP)", style = MaterialTheme.typography.bodyMedium, color = LuxuryInkPrimary)
                    Switch(checked = isMembersOnly, onCheckedChange = { isMembersOnly = it })
                }
            }
        },
        confirmButton = {
            Button(
                enabled = !isSubmitting && title.isNotBlank() && content.isNotBlank(),
                onClick = {
                    onSubmit(
                        CreateTipRequest(
                            title = title.trim(),
                            content = content.trim(),
                            isFree = !isMembersOnly
                        )
                    )
                },
                colors = ButtonDefaults.buttonColors(containerColor = LuxuryCharcoal, contentColor = LuxuryTextOnDark)
            ) {
                Text(if (isSubmitting) "Publishing..." else "Publish")
            }
        },
        dismissButton = {
            TextButton(onClick = onDismiss) { Text("Cancel", color = LuxuryInkSecondary) }
        }
    )
}
