package com.jamesthew.culinary.presentation.recipe.video

import androidx.compose.foundation.background
import androidx.compose.foundation.clickable
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.shape.CircleShape
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.filled.Lock
import androidx.compose.material.icons.filled.PlayArrow
import androidx.compose.material.icons.filled.VideocamOff
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.draw.blur
import androidx.compose.ui.draw.clip
import androidx.compose.ui.draw.clipToBounds
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.layout.ContentScale
import androidx.compose.ui.semantics.Role
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.style.TextAlign
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import coil.compose.AsyncImage
import com.jamesthew.culinary.core.i18n.LocalAppStrings
import com.jamesthew.culinary.core.network.resolveMediaUrl
import com.jamesthew.culinary.core.theme.*
import com.jamesthew.culinary.data.remote.model.RecipeDto

private val CONTENT_TYPE_LABELS = mapOf(
    "LIVESHOW" to "LIVE STREAM ARCHIVE",
    "TALKSHOW" to "CULINARY TALKSHOW"
)

/** Recipe video block: blurred cover for VIP previews, tap-to-play player, or an empty state. */
@Composable
fun RecipeVideoSection(
    recipe: RecipeDto,
    modifier: Modifier = Modifier
) {
    val s = LocalAppStrings.current
    val source = remember(recipe.videoUrl) { parseRecipeVideo(recipe.videoUrl) }
    var isPlaying by remember(recipe.recipeId) { mutableStateOf(false) }
    val poster = resolveMediaUrl(recipe.thumbnailUrl?.takeIf { it.isNotBlank() } ?: recipe.coverImageUrl)

    Column(modifier = modifier.fillMaxWidth()) {
        Text(
            text = CONTENT_TYPE_LABELS[recipe.contentType.uppercase()] ?: s.videoMasterclassHeading,
            style = MaterialTheme.typography.labelSmall.copy(
                color = LuxuryGoldDark,
                fontWeight = FontWeight.Bold,
                letterSpacing = 1.4.sp
            )
        )
        Spacer(modifier = Modifier.height(8.dp))

        val frameModifier = Modifier
            .fillMaxWidth()
            .aspectRatio(16f / 9f)
            .clip(RoundedCornerShape(8.dp))
            .background(LuxuryCharcoal)

        when {
            recipe.isLocked && recipe.hasVideoContent -> LockedVideo(poster, frameModifier)
            source != null && isPlaying -> RecipeVideoPlayer(source = source, modifier = frameModifier)
            source != null -> VideoPoster(poster, recipe.title, frameModifier) { isPlaying = true }
            !recipe.videoUrl.isNullOrBlank() -> VideoMessage(
                message = "This video link is unavailable. Please contact the recipe author.",
                modifier = frameModifier
            )
            else -> VideoMessage(
                message = "Chef's video for this recipe is coming soon.",
                modifier = frameModifier
            )
        }
    }
}

@Composable
private fun VideoPoster(
    poster: String?,
    title: String,
    modifier: Modifier,
    onPlay: () -> Unit
) {
    Box(
        modifier = modifier.clickable(onClickLabel = "Play video", role = Role.Button, onClick = onPlay),
        contentAlignment = Alignment.Center
    ) {
        if (!poster.isNullOrBlank()) {
            AsyncImage(
                model = poster,
                contentDescription = null,
                contentScale = ContentScale.Crop,
                modifier = Modifier.fillMaxSize()
            )
        }
        Box(modifier = Modifier.fillMaxSize().background(Color.Black.copy(alpha = 0.35f)))
        Surface(shape = CircleShape, color = LuxuryGold, shadowElevation = 4.dp) {
            Icon(
                imageVector = Icons.Default.PlayArrow,
                contentDescription = "Play video: $title",
                tint = LuxuryCharcoal,
                modifier = Modifier.padding(14.dp).size(32.dp)
            )
        }
    }
}

@Composable
private fun LockedVideo(
    poster: String?,
    modifier: Modifier
) {
    Box(modifier = modifier.clipToBounds(), contentAlignment = Alignment.Center) {
        if (!poster.isNullOrBlank()) {
            AsyncImage(
                model = poster,
                contentDescription = null,
                contentScale = ContentScale.Crop,
                modifier = Modifier.fillMaxSize().blur(18.dp)
            )
        }
        Box(modifier = Modifier.fillMaxSize().background(Color.Black.copy(alpha = 0.25f)))
        Icon(
            imageVector = Icons.Default.Lock,
            contentDescription = "VIP Members video",
            tint = LuxuryGoldLight,
            modifier = Modifier.size(32.dp)
        )
    }
}

@Composable
private fun VideoMessage(message: String, modifier: Modifier) {
    Box(modifier = modifier, contentAlignment = Alignment.Center) {
        Column(horizontalAlignment = Alignment.CenterHorizontally, modifier = Modifier.padding(16.dp)) {
            Icon(Icons.Default.VideocamOff, contentDescription = null, tint = LuxuryGoldLight)
            Spacer(modifier = Modifier.height(6.dp))
            Text(
                text = message,
                style = MaterialTheme.typography.bodySmall.copy(color = LuxuryTextMutedOnDark),
                textAlign = TextAlign.Center
            )
        }
    }
}
