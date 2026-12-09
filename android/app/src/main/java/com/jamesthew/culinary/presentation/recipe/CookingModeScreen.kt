package com.jamesthew.culinary.presentation.recipe

import android.app.Activity
import android.content.Context
import android.os.Build
import android.os.VibrationEffect
import android.os.Vibrator
import android.os.VibratorManager
import android.view.WindowManager
import androidx.compose.foundation.BorderStroke
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.verticalScroll
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.automirrored.filled.ArrowBack
import androidx.compose.material.icons.automirrored.filled.ArrowForward
import androidx.compose.material.icons.filled.Close
import androidx.compose.material.icons.filled.Pause
import androidx.compose.material.icons.filled.PlayArrow
import androidx.compose.material.icons.filled.Refresh
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.draw.clip
import androidx.compose.ui.platform.LocalContext
import androidx.compose.ui.text.font.FontFamily
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.style.TextAlign
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.jamesthew.culinary.core.i18n.LocalAppStrings
import com.jamesthew.culinary.core.theme.*
import com.jamesthew.culinary.presentation.recipe.video.RecipeVideoSection
import kotlinx.coroutines.delay

@OptIn(ExperimentalMaterial3Api::class)
@Composable
fun CookingModeScreen(
    recipeId: Int,
    recipeTitle: String,
    viewModel: RecipeDetailViewModel,
    onClose: () -> Unit
) {
    val context = LocalContext.current
    val detailState by viewModel.uiState.collectAsState()
    val s = LocalAppStrings.current

    LaunchedEffect(recipeId) {
        viewModel.loadRecipe(recipeId)
    }

    // Keep screen awake while cooking
    DisposableEffect(Unit) {
        val window = (context as? Activity)?.window
        window?.addFlags(WindowManager.LayoutParams.FLAG_KEEP_SCREEN_ON)
        onDispose {
            window?.clearFlags(WindowManager.LayoutParams.FLAG_KEEP_SCREEN_ON)
        }
    }

    val recipe = detailState.recipe
    val isLocked = recipe?.isLocked == true

    // Parse real recipe cooking procedure & ingredients with 30%/70% VIP preview split
    val stepPreview = remember(recipe) {
        val parsed = parseRecipeSteps(recipe?.cookingProcedure)
        val effective = if (parsed.isNotEmpty()) parsed
        else listOf(
            "Prepare and measure all ingredients according to the recipe.",
            "Cook following Chef James Thew's temperature and timing sequence.",
            "Plate warm and serve immediately."
        )
        buildContentPreview(
            items = effective,
            isLocked = isLocked,
            alreadyTruncatedByServer = recipe?.isContentTruncated == true
        )
    }

    val ingredientPreview = remember(recipe) {
        buildContentPreview(
            items = parseRecipeIngredients(recipe?.ingredients),
            isLocked = isLocked,
            alreadyTruncatedByServer = recipe?.isContentTruncated == true
        )
    }

    val visibleSteps = stepPreview.visibleItems
    // When locked, append 1 extra navigable slot representing the remaining 70% hidden steps
    val navigableCount = if (isLocked) visibleSteps.size + 1 else visibleSteps.size

    var currentStepIndex by remember(visibleSteps, isLocked) { mutableStateOf(0) }
    var initialTimerSeconds by remember { mutableStateOf(300) }
    var remainingSeconds by remember { mutableStateOf(300) }
    var isTimerRunning by remember { mutableStateOf(false) }

    LaunchedEffect(isTimerRunning, remainingSeconds) {
        if (isTimerRunning && remainingSeconds > 0) {
            delay(1000L)
            remainingSeconds -= 1
        } else if (isTimerRunning && remainingSeconds == 0) {
            isTimerRunning = false
            triggerVibration(context)
        }
    }

    Scaffold(
        topBar = {
            TopAppBar(
                title = {
                    Text(
                        text = s.cookingModeTitle,
                        style = MaterialTheme.typography.titleMedium.copy(
                            letterSpacing = 1.6.sp,
                            fontWeight = FontWeight.Bold,
                            color = LuxuryGoldLight
                        )
                    )
                },
                navigationIcon = {
                    IconButton(onClick = onClose) {
                        Icon(Icons.Default.Close, contentDescription = "Close", tint = LuxuryTextOnDark)
                    }
                },
                colors = TopAppBarDefaults.topAppBarColors(containerColor = LuxuryCharcoal)
            )
        },
        containerColor = LuxuryAlabaster
    ) { paddingValues ->
        Column(
            modifier = Modifier
                .fillMaxSize()
                .padding(paddingValues)
                .padding(20.dp)
                .verticalScroll(rememberScrollState()),
            horizontalAlignment = Alignment.CenterHorizontally,
            verticalArrangement = Arrangement.SpaceBetween
        ) {
            Column(horizontalAlignment = Alignment.CenterHorizontally) {
                if (!recipe?.coverImageUrl.isNullOrBlank()) {
                    BlurredCoverImage(
                        imageUrl = recipe?.coverImageUrl,
                        contentDescription = recipe?.title ?: recipeTitle,
                        isLocked = isLocked,
                        modifier = Modifier
                            .fillMaxWidth()
                            .height(148.dp)
                            .clip(RoundedCornerShape(10.dp))
                    )
                    Spacer(modifier = Modifier.height(14.dp))
                }

                Text(
                    text = recipe?.title ?: recipeTitle,
                    style = MaterialTheme.typography.titleLarge.copy(
                        fontFamily = FontFamily.Serif,
                        color = LuxuryInkPrimary
                    ),
                    textAlign = TextAlign.Center
                )

                Spacer(modifier = Modifier.height(10.dp))

                val onLockedGate = isLocked && currentStepIndex >= visibleSteps.size
                val badgeText = if (onLockedGate) {
                    "STEPS ${visibleSteps.size + 1}–${stepPreview.estimatedTotalCount} OF ${stepPreview.estimatedTotalCount}"
                } else {
                    "STEP ${currentStepIndex + 1} OF ${stepPreview.estimatedTotalCount}"
                }

                Surface(
                    color = LuxuryCharcoal,
                    shape = RoundedCornerShape(16.dp)
                ) {
                    Text(
                        text = badgeText,
                        style = MaterialTheme.typography.labelSmall.copy(
                            fontWeight = FontWeight.Bold,
                            color = LuxuryGoldLight
                        ),
                        modifier = Modifier.padding(horizontal = 16.dp, vertical = 6.dp)
                    )
                }

                Spacer(modifier = Modifier.height(16.dp))

                if (detailState.isLoading) {
                    CircularProgressIndicator(color = LuxuryGoldDark, modifier = Modifier.padding(24.dp))
                } else {
                    Surface(
                        color = LuxuryCardWhite,
                        shape = RoundedCornerShape(8.dp),
                        border = BorderStroke(1.dp, LuxuryBorderLight),
                        shadowElevation = 2.dp,
                        modifier = Modifier.fillMaxWidth()
                    ) {
                        Column(modifier = Modifier.padding(20.dp)) {
                            if (onLockedGate) {
                                BlurredHiddenContent(
                                    numbered = true,
                                    startIndex = visibleSteps.size + 1,
                                    placeholderLines = DEFAULT_BLURRED_STEPS
                                )
                            } else {
                                Text(
                                    text = visibleSteps[currentStepIndex.coerceIn(0, visibleSteps.lastIndex)],
                                    style = MaterialTheme.typography.bodyLarge.copy(
                                        fontSize = 18.sp,
                                        lineHeight = 29.sp,
                                        color = LuxuryInkPrimary
                                    )
                                )
                                if (isLocked) {
                                    Spacer(modifier = Modifier.height(12.dp))
                                    HorizontalDivider(color = LuxuryBorderLight)
                                    Spacer(modifier = Modifier.height(6.dp))
                                    BlurredHiddenContent(
                                        numbered = true,
                                        startIndex = visibleSteps.size + 1,
                                        placeholderLines = DEFAULT_BLURRED_STEPS
                                    )
                                }
                            }
                        }
                    }

                    if (recipe != null) {
                        if (ingredientPreview.visibleItems.isNotEmpty()) {
                            Spacer(modifier = Modifier.height(16.dp))
                            Surface(
                                color = LuxuryCardWhite,
                                shape = RoundedCornerShape(8.dp),
                                border = BorderStroke(1.dp, LuxuryBorderLight),
                                modifier = Modifier.fillMaxWidth()
                            ) {
                                Column(modifier = Modifier.padding(14.dp)) {
                                    Text(
                                        text = s.ingredientsHeading,
                                        style = MaterialTheme.typography.labelSmall.copy(
                                            color = LuxuryGoldDark,
                                            fontWeight = FontWeight.Bold,
                                            letterSpacing = 1.sp
                                        )
                                    )
                                    Spacer(modifier = Modifier.height(6.dp))
                                    ingredientPreview.visibleItems.forEach { item ->
                                        Text(
                                            text = "• $item",
                                            style = MaterialTheme.typography.bodyMedium.copy(color = LuxuryInkPrimary)
                                        )
                                    }
                                    if (isLocked) {
                                        Spacer(modifier = Modifier.height(4.dp))
                                        BlurredHiddenContent(
                                            numbered = false,
                                            placeholderLines = DEFAULT_BLURRED_INGREDIENTS.take(2)
                                        )
                                    }
                                }
                            }
                        }

                        Spacer(modifier = Modifier.height(20.dp))
                        RecipeVideoSection(recipe = recipe)
                    }
                }
            }

            Spacer(modifier = Modifier.height(24.dp))

            // Kitchen Timer Card (High-contrast Charcoal + Gold, compact single-line controls)
            Surface(
                color = LuxuryCharcoal,
                shape = RoundedCornerShape(10.dp),
                border = BorderStroke(1.dp, LuxuryGold),
                modifier = Modifier.fillMaxWidth()
            ) {
                Column(
                    modifier = Modifier.padding(horizontal = 14.dp, vertical = 16.dp),
                    horizontalAlignment = Alignment.CenterHorizontally
                ) {
                    Text(
                        text = s.kitchenTimerHeading,
                        style = MaterialTheme.typography.labelSmall.copy(
                            letterSpacing = 1.6.sp,
                            color = LuxuryGoldLight,
                            fontWeight = FontWeight.Bold
                        )
                    )

                    Spacer(modifier = Modifier.height(6.dp))

                    val minutes = remainingSeconds / 60
                    val seconds = remainingSeconds % 60
                    Text(
                        text = String.format("%02d:%02d", minutes, seconds),
                        style = MaterialTheme.typography.displayLarge.copy(
                            fontSize = 42.sp,
                            fontWeight = FontWeight.Bold,
                            color = if (remainingSeconds == 0) LuxuryWarning else LuxuryTextOnDark
                        )
                    )

                    Spacer(modifier = Modifier.height(14.dp))

                    // Compact single-row timer controls (never wraps)
                    Row(
                        modifier = Modifier.fillMaxWidth(),
                        horizontalArrangement = Arrangement.spacedBy(8.dp, Alignment.CenterHorizontally),
                        verticalAlignment = Alignment.CenterVertically
                    ) {
                        Button(
                            onClick = { isTimerRunning = !isTimerRunning },
                            modifier = Modifier.height(38.dp),
                            shape = RoundedCornerShape(20.dp),
                            contentPadding = PaddingValues(horizontal = 14.dp, vertical = 0.dp),
                            colors = ButtonDefaults.buttonColors(
                                containerColor = if (isTimerRunning) LuxuryError else LuxuryGold,
                                contentColor = if (isTimerRunning) LuxuryCardWhite else LuxuryCharcoal
                            )
                        ) {
                            Icon(
                                imageVector = if (isTimerRunning) Icons.Default.Pause else Icons.Default.PlayArrow,
                                contentDescription = null,
                                modifier = Modifier.size(16.dp)
                            )
                            Spacer(modifier = Modifier.width(4.dp))
                            Text(
                                text = if (isTimerRunning) s.timerPause else s.timerStart,
                                fontSize = 12.sp,
                                fontWeight = FontWeight.Bold,
                                maxLines = 1,
                                softWrap = false
                            )
                        }

                        IconButton(
                            onClick = {
                                isTimerRunning = false
                                remainingSeconds = initialTimerSeconds
                            },
                            modifier = Modifier.size(38.dp)
                        ) {
                            Icon(
                                imageVector = Icons.Default.Refresh,
                                contentDescription = "Reset",
                                tint = LuxuryTextOnDark,
                                modifier = Modifier.size(20.dp)
                            )
                        }

                        listOf(3 to 180, 5 to 300, 10 to 600).forEach { (mins, secs) ->
                            val isSelected = initialTimerSeconds == secs
                            OutlinedButton(
                                onClick = {
                                    isTimerRunning = false
                                    initialTimerSeconds = secs
                                    remainingSeconds = secs
                                },
                                modifier = Modifier
                                    .height(38.dp)
                                    .defaultMinSize(minWidth = 48.dp),
                                shape = RoundedCornerShape(20.dp),
                                contentPadding = PaddingValues(horizontal = 10.dp, vertical = 0.dp),
                                border = BorderStroke(
                                    width = 1.dp,
                                    color = if (isSelected) LuxuryGoldLight else LuxuryGold.copy(alpha = 0.6f)
                                ),
                                colors = ButtonDefaults.outlinedButtonColors(
                                    containerColor = if (isSelected) LuxuryGold.copy(alpha = 0.18f) else LuxuryCharcoal
                                )
                            ) {
                                Text(
                                    text = "${mins}m",
                                    color = LuxuryGoldLight,
                                    fontSize = 12.sp,
                                    fontWeight = FontWeight.SemiBold,
                                    maxLines = 1,
                                    softWrap = false
                                )
                            }
                        }
                    }
                }
            }

            Spacer(modifier = Modifier.height(24.dp))

            Row(
                modifier = Modifier.fillMaxWidth(),
                horizontalArrangement = Arrangement.SpaceBetween
            ) {
                OutlinedButton(
                    onClick = { if (currentStepIndex > 0) currentStepIndex -= 1 },
                    enabled = currentStepIndex > 0,
                    border = BorderStroke(1.dp, LuxuryBorderLight),
                    colors = ButtonDefaults.outlinedButtonColors(contentColor = LuxuryInkPrimary)
                ) {
                    Icon(Icons.AutoMirrored.Filled.ArrowBack, contentDescription = null)
                    Spacer(modifier = Modifier.width(4.dp))
                    Text(s.stepPrevious)
                }

                Button(
                    onClick = {
                        if (currentStepIndex < navigableCount - 1) {
                            currentStepIndex += 1
                        } else {
                            onClose()
                        }
                    },
                    colors = ButtonDefaults.buttonColors(
                        containerColor = LuxuryCharcoal,
                        contentColor = LuxuryTextOnDark
                    )
                ) {
                    Text(if (currentStepIndex < navigableCount - 1) s.stepNext else s.stepFinish)
                    Spacer(modifier = Modifier.width(4.dp))
                    Icon(Icons.AutoMirrored.Filled.ArrowForward, contentDescription = null, tint = LuxuryGoldLight)
                }
            }
        }
    }
}

private fun triggerVibration(context: Context) {
    try {
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.S) {
            val vibratorManager = context.getSystemService(Context.VIBRATOR_MANAGER_SERVICE) as? VibratorManager
            vibratorManager?.defaultVibrator?.vibrate(
                VibrationEffect.createOneShot(1000, VibrationEffect.DEFAULT_AMPLITUDE)
            )
        } else {
            @Suppress("DEPRECATION")
            val vibrator = context.getSystemService(Context.VIBRATOR_SERVICE) as? Vibrator
            @Suppress("DEPRECATION")
            vibrator?.vibrate(1000)
        }
    } catch (_: Exception) {}
}
