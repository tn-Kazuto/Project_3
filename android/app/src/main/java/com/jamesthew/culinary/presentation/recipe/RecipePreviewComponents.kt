package com.jamesthew.culinary.presentation.recipe

import androidx.compose.foundation.background
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.ui.Modifier
import androidx.compose.ui.draw.alpha
import androidx.compose.ui.draw.blur
import androidx.compose.ui.draw.clip
import androidx.compose.ui.draw.clipToBounds
import androidx.compose.ui.graphics.Brush
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.layout.ContentScale
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import coil.compose.AsyncImage
import com.jamesthew.culinary.core.network.resolveMediaUrl
import com.jamesthew.culinary.core.theme.LuxuryCanvasSecondary
import com.jamesthew.culinary.core.theme.LuxuryGoldDark
import com.jamesthew.culinary.core.theme.LuxuryInkPrimary
import kotlin.math.ceil
import kotlin.math.max

data class RecipeContentPreview(
    val visibleItems: List<String>,
    val estimatedTotalCount: Int,
    val hiddenCount: Int,
    val isLocked: Boolean
)

/** Splits ingredients by newline/bullet, or by top-level comma when single-line (mirrors backend/web). */
fun parseRecipeIngredients(raw: String?): List<String> {
    val lines = raw.orEmpty()
        .split(Regex("\\r?\\n|•"))
        .map { it.trim().removePrefix("- ").removePrefix("* ").trim() }
        .filter { it.isNotEmpty() }

    if (lines.size == 1 && lines[0].contains(',')) {
        val commaParts = lines[0]
            .split(Regex(",(?![^(]*\\))"))
            .map { it.trim().removePrefix("- ").removePrefix("* ").trim() }
            .filter { it.isNotEmpty() }
        if (commaParts.size > 1) return commaParts
    }
    return lines
}

/** Splits cooking procedure into individual steps. */
fun parseRecipeSteps(raw: String?): List<String> {
    return raw.orEmpty()
        .split(Regex("\\r?\\n+|(?=\\b\\d+\\.\\s)"))
        .map { it.trim() }
        .filter { it.length > 3 }
}

/**
 * Enforces the 30% visible / 70% blurred preview split for VIP-locked recipes.
 * When the backend has already truncated to ~30% (`isContentTruncated`), keeps those items
 * and estimates the full step/ingredient count so the UI blurs the remaining 70%.
 */
fun buildContentPreview(
    items: List<String>,
    isLocked: Boolean,
    alreadyTruncatedByServer: Boolean
): RecipeContentPreview {
    if (!isLocked || items.isEmpty()) {
        return RecipeContentPreview(
            visibleItems = items,
            estimatedTotalCount = items.size,
            hiddenCount = 0,
            isLocked = false
        )
    }

    val visible = if (alreadyTruncatedByServer) {
        items
    } else if (items.size >= 2) {
        val visibleCount = max(1, ceil(items.size * 0.3).toInt())
        items.take(visibleCount)
    } else {
        val single = items[0]
        val cut = max(12, ceil(single.length * 0.3).toInt()).coerceAtMost(single.length)
        listOf("${single.take(cut).trimEnd()}...")
    }

    val estimatedTotal = if (alreadyTruncatedByServer) {
        max(visible.size + 2, ceil(visible.size / 0.3).toInt())
    } else {
        max(items.size, visible.size + 2)
    }

    return RecipeContentPreview(
        visibleItems = visible,
        estimatedTotalCount = estimatedTotal,
        hiddenCount = max(1, estimatedTotal - visible.size),
        isLocked = true
    )
}

/** Cover image rendered blurred when [isLocked] is true, with no login prompt or percentage text. */
@Composable
fun BlurredCoverImage(
    imageUrl: String?,
    contentDescription: String,
    isLocked: Boolean,
    modifier: Modifier = Modifier
) {
    val resolvedUrl = resolveMediaUrl(imageUrl) ?: return

    Box(modifier = modifier.clipToBounds()) {
        AsyncImage(
            model = resolvedUrl,
            contentDescription = contentDescription,
            modifier = Modifier
                .fillMaxSize()
                .then(if (isLocked) Modifier.blur(20.dp) else Modifier),
            contentScale = ContentScale.Crop
        )

        if (isLocked) {
            Box(
                modifier = Modifier
                    .fillMaxSize()
                    .background(Color.Black.copy(alpha = 0.18f))
            )
        }
    }
}

/** Purely blurred placeholder rows representing the hidden 70% of ingredients or steps. */
@Composable
fun BlurredHiddenContent(
    modifier: Modifier = Modifier,
    numbered: Boolean = true,
    startIndex: Int = 1,
    placeholderLines: List<String> = DEFAULT_BLURRED_STEPS
) {
    Box(
        modifier = modifier
            .fillMaxWidth()
            .clip(RoundedCornerShape(8.dp))
    ) {
        Column(
            modifier = Modifier
                .fillMaxWidth()
                .padding(vertical = 8.dp, horizontal = 4.dp)
                .blur(7.dp)
                .alpha(0.45f),
            verticalArrangement = Arrangement.spacedBy(10.dp)
        ) {
            placeholderLines.take(4).forEachIndexed { idx, line ->
                Row(
                    modifier = Modifier.fillMaxWidth(),
                    horizontalArrangement = Arrangement.spacedBy(8.dp)
                ) {
                    Text(
                        text = if (numbered) "${startIndex + idx}." else "•",
                        style = MaterialTheme.typography.bodyLarge.copy(
                            color = LuxuryGoldDark,
                            fontWeight = FontWeight.Bold
                        )
                    )
                    Text(
                        text = line,
                        style = MaterialTheme.typography.bodyLarge.copy(color = LuxuryInkPrimary)
                    )
                }
            }
        }

        Box(
            modifier = Modifier
                .matchParentSize()
                .background(
                    Brush.verticalGradient(
                        colors = listOf(
                            Color.Transparent,
                            LuxuryCanvasSecondary.copy(alpha = 0.65f)
                        )
                    )
                )
        )
    }
}

val DEFAULT_BLURRED_INGREDIENTS = listOf(
    "45g Cultured Normandy Butter & 2 sprigs fresh thyme",
    "120ml Aged Red Wine Jus & crushed black peppercorns",
    "30g Shaved Black Périgord Truffle & flaky sea salt",
    "180ml Double Cream infused with roasted shallots"
)

val DEFAULT_BLURRED_STEPS = listOf(
    "Reserve reduction with cold-mounted cultured butter and aromatic herbs to build glossy emulsion.",
    "Maintain precise core temperature resting intervals prior to plating on pre-warmed porcelain.",
    "Finish with micro-grated aged cheese, flaky Maldon sea salt, and chef's signature garnish.",
    "Plate immediately and serve alongside the recommended cellar pairing at optimal temperature."
)
